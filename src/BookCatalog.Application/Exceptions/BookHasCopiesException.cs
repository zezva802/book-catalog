namespace BookCatalog.Application.Exceptions;

public sealed class BookHasCopiesException(int bookId):AppException($"Book '{bookId}' has copies and cannot be deleted", ErrorKind.Conflict)
{
    public int BookId {get;} = bookId;
}