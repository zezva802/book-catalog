namespace BookCatalog.Application.Exceptions;

public sealed class LoanAlreadyReturnedException(int loanId):AppException($"Loan '{loanId}' is already returned", ErrorKind.Conflict)
{
    public int LoanId {get;} = loanId;
}