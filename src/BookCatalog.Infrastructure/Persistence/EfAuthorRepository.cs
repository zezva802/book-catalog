using BookCatalog.Application.Abstractions;
using BookCatalog.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookCatalog.Infrastructure.Persistence;

internal sealed class EfAuthorRepository(BookCatalogDbContext db): IAuthorRepository
{
    public async Task<Author?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await db.Authors.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
    }

    public async Task<Author> CreateAsync(Author author, CancellationToken cancellationToken = default)
    {
        db.Authors.Add(author);
        await db.SaveChangesAsync(cancellationToken);
        return author;
    }

    public async Task<List<int>> GetExistingIdsAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken = default)
    {
        return await db.Authors
            .Where(a => ids.Contains(a.Id))
            .Select(a => a.Id)
            .ToListAsync(cancellationToken);
    }
}