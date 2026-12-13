using BookCatalog.Api.Dtos;
using BookCatalog.Application.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace BookCatalog.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LoansController: ControllerBase
{
    private readonly ILoanService _loanService;
    public LoansController(ILoanService loanService)
    {
        _loanService = loanService;
    }
    
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<LoanResponse>> Get(int id, CancellationToken cancellationToken)
    {
        var loan = await _loanService.GetByIdAsync(id, cancellationToken);
        if(loan is null)
        {
            return NotFound();
        }
        return Ok(loan.ToResponse());
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<LoanResponse>> Create([FromBody] LoanRequest request, CancellationToken cancellationToken)
    {
        var loan = await _loanService.BorrowAsync(request.CopyId, request.UserId, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = loan.Id }, loan.ToResponse());
    }

    [HttpPost("{id:int}/return")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<LoanResponse>> Return(int id, CancellationToken cancellationToken)
    {
        var loan = await _loanService.ReturnAsync(id, cancellationToken);
        if(loan is null)
        {
            return NotFound();
        }
        return Ok(loan.ToResponse());
    }

    [HttpGet("/api/users/{userId:int}/loans")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<LoanResponse>>> ListByUser(int userId, CancellationToken cancellationToken)
    {
        var loans = await _loanService.ListByUserAsync(userId,cancellationToken);
        if(loans is null)
        {
            return NotFound();
        }
        return Ok(loans.Select(l => l.ToResponse()).ToList());
    }

    [HttpGet("/api/copies/{copyId:int}/loans")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<LoanResponse>>> ListByCopy(int copyId, CancellationToken cancellationToken)
    {
        var loans = await _loanService.ListByCopyAsync(copyId, cancellationToken);
        if(loans is null)
        {
            return NotFound();
        }
        return Ok(loans.Select(l => l.ToResponse()).ToList());
    }

}