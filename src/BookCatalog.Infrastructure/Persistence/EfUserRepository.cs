using BookCatalog.Application.Abstractions;
using BookCatalog.Application.Exceptions;
using BookCatalog.Domain.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace BookCatalog.Infrastructure.Persistence;

internal sealed class EfUserRepository(BookCatalogDbContext db): IUserRepository
{
    public async Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }

    public async Task<User> CreateAsync(User user, CancellationToken cancellationToken = default)
    {
        db.Users.Add(user);
        try
        {
            await db.SaveChangesAsync(cancellationToken);   
        }
        catch (DbUpdateException ex) when(ex.InnerException is SqlException {Number:2601 or 2627})
        {
            throw new DuplicateEmailException(user.Email);
        }
        return user;
    }

    public async Task<bool> ExistsAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await db.Users.AnyAsync(u => u.Id == userId, cancellationToken);
    }
}