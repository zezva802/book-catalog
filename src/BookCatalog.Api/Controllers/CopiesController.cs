using BookCatalog.Api.Dtos;
using BookCatalog.Application.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace BookCatalog.Api.Controllers;

[ApiController]
[Route("/api/books/{bookId:int}/copies")]
public class CopiesController: ControllerBase
{
    private readonly ICopyService _copyService;

    public CopiesController(ICopyService copyService)
    {
        _copyService=copyService;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<CopyResponse>>> List(int bookId, CancellationToken cancellationToken)
    {
        var copies = await _copyService.ListByBookAsync(bookId,cancellationToken);
        if(copies is null)
        {
            return NotFound();
        }
        return Ok(copies.Select(c => c.ToResponse()).ToList());
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<CopyResponse>> Create(int bookId, CancellationToken cancellationToken)
    {
        var copy = await _copyService.CreateAsync(bookId, cancellationToken);
        if(copy is null)
        {
            return NotFound();
        }
        return CreatedAtAction(nameof(List), new {bookId}, copy.ToResponse());
    }
}