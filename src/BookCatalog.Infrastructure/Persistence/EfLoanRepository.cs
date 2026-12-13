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
        return await db.Loans.AsNoTracking().FirstOrDefaultAsync(l => l.Id == id, cancellationToken);
    }

    public async Task<bool> ReturnAsync(int id, DateTimeOffset returnedAt, CancellationToken cancellationToken = default)
    {
        var rows = await db.Loans.Where(l => l.Id == id && l.ReturnedAt == null)
                    .ExecuteUpdateAsync(s => s.SetProperty(l => l.ReturnedAt, returnedAt), cancellationToken);
        return rows > 0;
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        return await db.Loans.AnyAsync(l => l.Id == id, cancellationToken);
    }

    public async Task<List<Loan>> ListByUserAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await db.Loans.Where(l => l.UserId == userId).OrderByDescending(l => l.BorrowedAt).ThenByDescending(l => l.Id).AsNoTracking().ToListAsync(cancellationToken);
    }

    public async Task<List<Loan>> ListByCopyAsync(int copyId, CancellationToken cancellationToken = default)
    {
        return await db.Loans.Where(l => l.CopyId == copyId).OrderByDescending(l => l.BorrowedAt).ThenByDescending(l => l.Id).AsNoTracking().ToListAsync(cancellationToken);
    }
}