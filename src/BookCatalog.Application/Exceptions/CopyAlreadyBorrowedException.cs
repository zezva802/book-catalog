namespace BookCatalog.Application.Exceptions;

public sealed class CopyAlreadyBorrowedException(int copyId):AppException($"Copy '{copyId}' is already borrowed", ErrorKind.Conflict){
    public int CopyId {get;} = copyId;
}