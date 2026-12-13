namespace BookCatalog.Application.Exceptions;

public sealed class LoanAlreadyReturnedException(int loanId):Exception($"Loan '{loanId}' is already returned")
{
    public int LoanId {get;} = loanId;
}