using BookCatalog.Api.Dtos;
using BookCatalog.Domain.Entities;

namespace BookCatalog.Api.Dtos;
public static class LoanMappings
{
    public static LoanResponse ToResponse(this Loan loan) => 
    new(loan.Id,loan.CopyId,loan.UserId,loan.BorrowedAt,loan.ReturnedAt);
}