using System.ComponentModel.DataAnnotations;

namespace BookHaven.Api.Dtos;

public sealed class UpdateBookRequest : BookDetailsRequest
{
    [Required]
    [Range(1, 1_000_000_000)]
    public int? Version { get; set; }
}
