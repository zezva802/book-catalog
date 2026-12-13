namespace BookCatalog.Application.Exceptions;

public sealed class DuplicateEmailException(string email)
    : AppException($"Email '{email}' is already in use", ErrorKind.Conflict)
{
    public string Email { get; } = email;
}