namespace BookCatalog.Application.Exceptions;

public enum ErrorKind
{
    Validation,
    Conflict
}

public abstract class AppException(string message, ErrorKind kind, string? field = null) : Exception(message)
{
    public ErrorKind Kind{get;} = kind;

    ///<summary>
    /// Request field the error belongs to
    ///</summary>
    public string? Field {get;} = field;
}