using BookCatalog.Domain.Entities;

namespace BookCatalog.Application.Abstractions;
public interface IAuthorRepository
{
    Task<Author?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Author> CreateAsync(Author author, CancellationToken cancellationToken = default);

    Task<List<int>> GetExistingIdsAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken = default);
}