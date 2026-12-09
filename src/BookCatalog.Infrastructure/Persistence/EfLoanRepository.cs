using BookCatalog.Application.Abstractions;
using BookCatalog.Application.Exceptions;
using BookCatalog.Domain.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace BookCatalog.Infrastructure.Persistence;

internal sealed class EfLoanRepository(BookCatalogDbContext db): ILoanRepository
{
    public async Task<Loan> CreateAsync(Loan loan, CancellationToken cancellationToken = default)
    {
        db.Loans.Add(loan);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when(ex.InnerException is SqlException {Number:2601 or 2627 })
        {
            throw new CopyAlreadyBorrowedException(loan.CopyId);
        }
        return loan;
    }

    public async Task<Loan?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await db.Loans.FirstOrDefaultAsync(l => l.Id == id, cancellationToken);
    }
}