using BookCatalog.Application.ReadModels;
using BookCatalog.Domain.Entities;

namespace BookCatalog.Application.Abstractions;
public interface ICopyRepository
{
    Task<Copy> CreateAsync(Copy copy, CancellationToken cancellationToken=default);
    Task<List<CopyStatus>> ListByBookAsync(int bookId, CancellationToken cancellationToken=default);
    
    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken=default);
}