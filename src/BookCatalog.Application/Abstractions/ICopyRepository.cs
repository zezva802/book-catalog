using BookCatalog.Application.ReadModels;
using BookCatalog.Domain.Entities;

namespace BookCatalog.Application.Abstractions;
public interface ICopyRepository
{
    Task<Copy> CreateAsync(Copy copy, CancellationToken cancellationToken=default);
    Task<List<CopyStatus>> ListByBookAsync(int BookId, CancellationToken cancellationToken=default);
    
}