using System.ComponentModel.DataAnnotations;

namespace BookHaven.Api.Dtos;

public sealed class CreateBookRequest : BookDetailsRequest
{
    [Required]
    [Range(0, 1_000_000)]
    public int? QuantityOnHand { get; set; }
}
