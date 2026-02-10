using System.ComponentModel.DataAnnotations;

namespace HerbiWorld.Dtos;

/// <summary>
/// DTO for creating a new living being.
/// </summary>
public sealed record CreateEtreVivantRequest
{
    /// <summary>
    /// The type of living being: Mammouth, Koala, or Bambou.
    /// </summary>
    [Required]
    public required string Type { get; init; }

    [Required]
    [MinLength(1)]
    public required string Nom { get; init; }

    [Required]
    public required DateOnly DateDeNaissance { get; init; }
}
