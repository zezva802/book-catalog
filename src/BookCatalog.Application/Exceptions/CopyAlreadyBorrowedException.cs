namespace BookCatalog.Application.Exceptions;

public sealed class CopyAlreadyBorrowedException(int copyId):Exception($"Copy '{copyId}' is already borrowed"){
    public int CopyId {get;} = copyId;
}