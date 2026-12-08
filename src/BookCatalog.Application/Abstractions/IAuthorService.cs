using BookCatalog.Domain.Entities;

namespace BookCatalog.Application.Abstractions;
public interface IAuthorService
{
    Task<Author?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Author> CreateAsync(Author author, CancellationToken cancellationToken = default);
}