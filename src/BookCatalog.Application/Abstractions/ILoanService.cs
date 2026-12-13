using BookCatalog.Domain.Entities;

namespace BookCatalog.Application.Abstractions;

public interface ILoanService
{
    Task<Loan> BorrowAsync(int copyId, int userId, CancellationToken cancellationToken=default);

    Task<Loan?> GetByIdAsync(int id, CancellationToken cancellationToken=default);

    Task<Loan?> ReturnAsync(int id, CancellationToken cancellationToken=default);

    Task<List<Loan>?> ListByUserAsync(int userId, CancellationToken cancellationToken=default);

    Task<List<Loan>?> ListByCopyAsync(int copyId, CancellationToken cancellationToken=default); 
}