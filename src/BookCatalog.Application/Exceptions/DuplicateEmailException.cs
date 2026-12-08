namespace BookCatalog.Application.Exceptions;

public sealed class DuplicateEmailException(string email)
    : Exception($"Email '{email}' is already in use")
{
    public string Email { get; } = email;
}