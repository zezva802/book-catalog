using BookCatalog.Application.Abstractions;
using BookCatalog.Application.ReadModels;
using BookCatalog.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookCatalog.Infrastructure.Persistence;

internal sealed class EfCopyRepository(BookCatalogDbContext db): ICopyRepository
{
    public async Task<Copy> CreateAsync(Copy copy, CancellationToken cancellationToken = default)
    {
        db.Copies.Add(copy);
        await db.SaveChangesAsync(cancellationToken);
        return copy;
    }

    public async Task<List<CopyStatus>> ListByBookAsync(int bookId, CancellationToken cancellationToken = default)
    {
        return await db.Copies
                .Where(c => c.BookId == bookId)
                .OrderBy(c => c.Id)
                .Select(c => new CopyStatus(
                    c.Id,
                    c.BookId,
                    !db.Loans.Any(l => l.CopyId == c.Id && l.ReturnedAt == null)
                )).ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsAsync(int copyId, CancellationToken cancellationToken = default)
    {
        return await db.Copies.AnyAsync(c => c.Id == copyId, cancellationToken);
    }
}