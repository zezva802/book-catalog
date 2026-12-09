using BookCatalog.Domain.Entities;

namespace BookCatalog.Application.Abstractions;
public interface ILoanRepository
{
    Task<Loan> CreateAsync(Loan loan, CancellationToken cancellationToken=default);
    Task<Loan?> GetByIdAsync(int id, CancellationToken cancellationToken=default);
}