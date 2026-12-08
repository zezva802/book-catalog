namespace BookCatalog.Application.Exceptions;

public sealed class UnknownAuthorsException(IReadOnlyList<int> missingIds)
    : Exception($"Unknown author ids: {string.Join(", ", missingIds)}")
{
    public IReadOnlyList<int> MissingIds { get; } = missingIds;
}