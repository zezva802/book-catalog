namespace BookCatalog.Api.Dtos;
public record LoanResponse(int Id, int CopyId, int UserId, DateTimeOffset BorrowedAt, DateTimeOffset? ReturnedAt);