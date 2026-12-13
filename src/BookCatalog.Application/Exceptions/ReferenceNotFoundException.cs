namespace BookCatalog.Application.Exceptions;

public sealed class ReferenceNotFoundException(string field, int id)
    : AppException($"'{field}' '{id}' does not exist", ErrorKind.Validation, field)
{
    public int Id { get; } = id;
}