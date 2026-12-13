using BookCatalog.Application.Abstractions;
using BookCatalog.Application.Common;
using BookCatalog.Application.Exceptions;
using BookCatalog.Application.Queries;
using BookCatalog.Domain.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;


namespace BookCatalog.Infrastructure.Persistence;

internal sealed class EfBookRepository(BookCatalogDbContext db): IBookRepository
{
    public async Task<Book?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await BooksWithAuthors.FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
    } 

    public async Task<PagedResult<Book>> ListAsync(BookListQuery query, CancellationToken cancellationToken = default){
        IQueryable<Book> books = ApplyFilters(BooksWithAuthors, query);

        var totalCount = await books.CountAsync(cancellationToken);

        var items = await books
            .OrderBy(b => b.Title).ThenBy(b => b.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);
        
        return new PagedResult<Book>(items, totalCount, query.Page, query.PageSize);
    }

    public async Task<Book> CreateAsync(Book book, CancellationToken cancellationToken = default)
    {
        db.Books.Add(book);
        await db.SaveChangesAsync(cancellationToken);
        return (await GetByIdAsync(book.Id, cancellationToken))!;
    }

    public async Task<bool> UpdateAsync(Book book, CancellationToken cancellationToken = default)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var rows = await db.Books.Where(b => b.Id == book.Id)
            .ExecuteUpdateAsync(s => s
                .SetProperty(b => b.Title, book.Title)
                .SetProperty(b => b.Year, book.Year),
                cancellationToken);
        if (rows == 0)
        {
            return false;
        }

        await db.Set<BookAuthor>().Where(ba => ba.BookId == book.Id).ExecuteDeleteAsync(cancellationToken);

        foreach (var link in book.BookAuthors)
        {
            link.BookId = book.Id;
        }
        db.Set<BookAuthor>().AddRange(book.BookAuthors);
        await db.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken= default)
    {
        try
        {
            return await db.Books.Where(b => b.Id == id).ExecuteDeleteAsync(cancellationToken) > 0;
        }
        catch(SqlException ex) when (ex.Number == 547)
        {
            throw new BookHasCopiesException(id);
        }
    }

    public async Task<bool> ExistsAsync(int bookId, CancellationToken cancellationToken = default)
    {
        return await db.Books.AnyAsync(b => b.Id == bookId, cancellationToken);
    }

    private static IQueryable<Book> ApplyFilters(IQueryable<Book> books, BookListQuery query)
    {
        if (query.Title is not null)
        {
            books = books.Where(b => b.Title.Contains(query.Title));
        }

        if (query.Author is not null)
        {
            books = books.Where(b => b.BookAuthors.Any(ba => ba.Author.Name.Contains(query.Author)));
        }

        if (query.YearFrom is not null)
        {
            books = books.Where(b => b.Year >= query.YearFrom);
        }

        if (query.YearTo is not null)
        {
            books = books.Where(b => b.Year <= query.YearTo);
        }

        return books;
    }

    private IQueryable<Book> BooksWithAuthors =>
        db.Books.Include(b => b.BookAuthors).ThenInclude(ba => ba.Author).AsNoTracking();
}