using System.ComponentModel.DataAnnotations;

namespace BookCatalog.Api.Dtos;

public record LoanRequest
{
    [Range(1,int.MaxValue)]
    [Required]
    public required int CopyId {get; init;}

    [Required]
    [Range(1,int.MaxValue)]
    public required int UserId {get; init;}
}