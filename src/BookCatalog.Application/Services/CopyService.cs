using BookCatalog.Application.Abstractions;
using BookCatalog.Application.ReadModels;
using BookCatalog.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace BookCatalog.Application.Services;

public class CopyService: ICopyService
{
    private readonly ICopyRepository _repository;
    private readonly IBookRepository _bookrepository;

    private readonly ILogger<CopyService> _logger;
    public CopyService(ICopyRepository repository, IBookRepository bookRepository ,ILogger<CopyService> logger)
    {
        _repository = repository;
        _bookrepository = bookRepository;
        _logger = logger;
    }

    public async Task<Copy?> CreateAsync(int bookId, CancellationToken cancellationToken = default)
    {
        if(!await _bookrepository.ExistsAsync(bookId, cancellationToken))
        {
            _logger.LogInformation("Book {BookId} not found", bookId);
            return null;
        }

        var copy = await _repository.CreateAsync(new Copy { BookId = bookId }, cancellationToken);
        _logger.LogInformation("Created copy {CopyId} of book {BookId}", copy.Id, bookId);
        return copy;
    }

    public async Task<List<CopyStatus>?> ListByBookAsync(int bookId, CancellationToken cancellationToken = default)
    {
        if(!await _bookrepository.ExistsAsync(bookId, cancellationToken))
        {
            _logger.LogInformation("Book {bookId} does not exist", bookId);
            return null;
        }

        return await _repository.ListByBookAsync(bookId);
    }
}