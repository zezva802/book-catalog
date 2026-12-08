using BookCatalog.Api.Dtos;
using BookCatalog.Application.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace BookCatalog.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthorsController : ControllerBase
{
    private readonly IAuthorService _authorService;

    public AuthorsController(IAuthorService authorService)
    {
        _authorService = authorService;
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<AuthorResponse>> Get(int id, CancellationToken cancellationToken)
    {
        var author = await _authorService.GetByIdAsync(id, cancellationToken);
        if(author is null)
        {
            return NotFound();
        }
        return Ok(author.ToResponse());
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<AuthorResponse>> Create([FromBody] AuthorRequest request, CancellationToken cancellationToken)
    {
        var author = await _authorService.CreateAsync(request.ToEntity(), cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = author.Id }, author.ToResponse());
    }
}