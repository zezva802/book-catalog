namespace BookCatalog.Application.Exceptions;

public sealed class UnknownAuthorsException(IReadOnlyList<int> missingIds)
    : AppException($"Unknown author ids: {string.Join(", ", missingIds)}", ErrorKind.Validation, "AuthorIds")
{
    public IReadOnlyList<int> MissingIds { get; } = missingIds;
}