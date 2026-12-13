using BookCatalog.Application.Abstractions;
using BookCatalog.Application.Exceptions;
using BookCatalog.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace BookCatalog.Application.Services;
public class LoanService : ILoanService
{
    private readonly ILoanRepository _repository;
    private readonly IUserRepository _userRepository;
    private readonly ICopyRepository _copyRepository;

    private readonly TimeProvider _timeProvider;


    private readonly ILogger<LoanService> _logger;

    public LoanService(ILoanRepository repository, IUserRepository userRepository, ICopyRepository copyRepository, ILogger<LoanService> logger, TimeProvider timeProvider)
    {
        _repository = repository;
        _userRepository = userRepository;
        _copyRepository = copyRepository;
        _timeProvider = timeProvider;
        _logger = logger;
    }

    public async Task<Loan> BorrowAsync(int copyId, int userId, CancellationToken cancellationToken=default)
    {
        if(!await _copyRepository.ExistsAsync(copyId, cancellationToken)) throw new ReferenceNotFoundException("CopyId", copyId);
        if(!await _userRepository.ExistsAsync(userId, cancellationToken)) throw new ReferenceNotFoundException("UserId", userId);

        var loan = new Loan {CopyId = copyId, UserId = userId, BorrowedAt = _timeProvider.GetUtcNow()};
        var created = await _repository.CreateAsync(loan, cancellationToken);
        _logger.LogInformation("User {UserId} borrowed copy {CopyId} (loan {LoanId})", userId, copyId, created.Id);
        return created;
    }

    public async Task<Loan?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var loan = await _repository.GetByIdAsync(id, cancellationToken);
        if(loan is null)
        {
            _logger.LogInformation("Loan {LoanId} not found", id);
            return null;
        }
        return loan;
    }

    public async Task<Loan?> ReturnAsync(int id, CancellationToken cancellationToken = default)
    {
        if(await _repository.ReturnAsync(id, _timeProvider.GetUtcNow(), cancellationToken))
        {
            _logger.LogInformation("Loan {LoanId} returned", id);
            return await _repository.GetByIdAsync(id,cancellationToken);
        }

        if(!await _repository.ExistsAsync(id, cancellationToken))
        {
            _logger.LogInformation("Loan {LoanId} not found", id);
            return null;
        }

        throw new LoanAlreadyReturnedException(id);
    }

    public async Task<List<Loan>?> ListByUserAsync(int userId, CancellationToken cancellationToken = default)
    {
        if(!await _userRepository.ExistsAsync(userId, cancellationToken))
        {
            _logger.LogInformation("User {UserId} does not exist", userId);
            return null;
        }

        return await _repository.ListByUserAsync(userId,cancellationToken);
    }

    public async Task<List<Loan>?> ListByCopyAsync(int copyId, CancellationToken cancellationToken = default)
    {
        if(!await _copyRepository.ExistsAsync(copyId, cancellationToken))
        {
            _logger.LogInformation("Copy {CopyId} does not exist", copyId);
            return null;
        }

        return await _repository.ListByCopyAsync(copyId, cancellationToken);
    }
}