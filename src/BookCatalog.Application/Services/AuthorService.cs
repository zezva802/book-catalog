using BookCatalog.Application.Abstractions;
using BookCatalog.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace BookCatalog.Application.Services;

public class AuthorService : IAuthorService
{
    private readonly IAuthorRepository _authorRepository;
    private readonly ILogger<AuthorService> _logger;

    public AuthorService(IAuthorRepository authorRepository, ILogger<AuthorService> logger)
    {
        _authorRepository = authorRepository;

        _logger = logger;

    }

    public async Task<Author?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var author = await _authorRepository.GetByIdAsync(id, cancellationToken);
        if(author is null)
        {
            _logger.LogInformation("Author {AuthorId} not found", id);
            return null;
        }
        return author;
    }

    public async Task<Author> CreateAsync(Author author, CancellationToken cancellationToken = default)
    {
        var newAuthor = await _authorRepository.CreateAsync(author, cancellationToken);
        _logger.LogInformation("Created author {AuthorId}", newAuthor.Id);
        return newAuthor;
    }


}