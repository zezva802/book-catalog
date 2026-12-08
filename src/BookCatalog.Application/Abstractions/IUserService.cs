using BookCatalog.Domain.Entities;

namespace BookCatalog.Application.Abstractions;
public interface IUserService
{
    Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken=default);

    Task<User> CreateAsync(User user, CancellationToken cancellationToken=default);
}