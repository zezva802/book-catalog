using BookCatalog.Domain.Entities;

namespace BookCatalog.Api.Dtos;

public static class AuthorMappings
{
    public static Author ToEntity(this AuthorRequest request) => new Author
    {
        Name = request.Name
    };

    public static AuthorResponse ToResponse(this Author author) =>
        new(author.Id, author.Name);
}