using System.ComponentModel.DataAnnotations;
namespace BookCatalog.Api.Dtos;
public record UserRequest
{
    [Required]
    [EmailAddress]
    [StringLength(200)]
    public required string Email{get; init;}

    [Required]
    [StringLength(200, MinimumLength =2)]
    public required string Name{get; init;}
}