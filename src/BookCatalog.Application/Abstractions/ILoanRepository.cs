using BookCatalog.Domain.Entities;

namespace BookCatalog.Application.Abstractions;
public interface ILoanRepository
{
    Task<Loan> CreateAsync(Loan loan, CancellationToken cancellationToken=default);
    Task<Loan?> GetByIdAsync(int id, CancellationToken cancellationToken=default);

    Task<bool> ReturnAsync(int id, DateTimeOffset returnedAt, CancellationToken cancellationToken=default);

    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken=default);

    Task<List<Loan>> ListByUserAsync(int userId, CancellationToken cancellationToken=default);

    Task<List<Loan>> ListByCopyAsync(int copyId, CancellationToken cancellationToken=default);
}