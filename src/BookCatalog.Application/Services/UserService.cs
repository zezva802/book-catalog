using BookCatalog.Application.Abstractions;
using BookCatalog.Domain.Entities;
using Microsoft.Extensions.Logging;
namespace BookCatalog.Application.Services;
public class UserService: IUserService
{
    private readonly IUserRepository _repository;
    private readonly ILogger<UserService> _logger;
    public UserService(IUserRepository repository, ILogger<UserService> logger)
    {
        _repository = repository;
        _logger=logger;
    }

    public async Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var user = await _repository.GetByIdAsync(id, cancellationToken);
        if (user is null)
        {
            _logger.LogInformation("User {UserId} not found", id);
            return null;
        }
        return user;
    }

    public async Task<User> CreateAsync(User user, CancellationToken cancellationToken = default)
    {
        var newUser = await _repository.CreateAsync(user,cancellationToken);
        _logger.LogInformation("Created user {UserId}", newUser.Id);
        return newUser;
    }
}