using System.ComponentModel.DataAnnotations;

namespace BookCatalog.Api.Dtos;

public record AuthorRequest : IValidatableObject
{
    [Required]
    [StringLength(200, MinimumLength = 2)]
    public required string Name { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            yield return new ValidationResult("Author name cannot be only spaces", [nameof(Name)]);
        }
    }
}