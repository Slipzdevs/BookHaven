using System.ComponentModel.DataAnnotations;

namespace BookHaven.Api.Dtos;

public sealed class CreateBookRequest : IValidatableObject
{
    [Required]
    [RegularExpression(@"^[0-9Xx-]{10,17}$",
        ErrorMessage = "ISBN must be 10 to 17 characters: digits, hyphens, and an optional X.")]
    public string Isbn { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string Author { get; set; } = string.Empty;

    [Required]
    public decimal? Price { get; set; }

    [Required]
    [Range(0, 1_000_000)]
    public int? QuantityOnHand { get; set; }

    [Required]
    [Range(0, 1_000_000)]
    public int? ReorderLevel { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Price is { } price)
        {
            if (price < 0 || price > 99_999_999.99m)
            {
                yield return new ValidationResult(
                    "Price must be between 0 and 99,999,999.99.", [nameof(Price)]);
            }
            else if (decimal.Round(price, 2) != price)
            {
                yield return new ValidationResult(
                    "Price can have at most 2 decimal places.", [nameof(Price)]);
            }
        }
    }
}
