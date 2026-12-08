namespace BookCatalog.Api.Dtos;

public record BookResponse(int Id, string Title, IReadOnlyList<AuthorResponse> Authors, int? Year);