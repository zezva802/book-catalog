using BookCatalog.Application.ReadModels;
using BookCatalog.Domain.Entities;

namespace BookCatalog.Application.Abstractions;

public interface ICopyService
{
    Task<Copy?> CreateAsync(int bookId, CancellationToken cancellationToken=default);

    Task<List<CopyStatus>?> ListByBookAsync(int bookId, CancellationToken cancellationToken=default);
}