using System.ComponentModel.DataAnnotations;

namespace HerbiWorld.Dtos;

/// <summary>
/// DTO for the "eat" action: the eater eats the target.
/// </summary>
public sealed record MangerRequest
{
    /// <summary>
    /// Id of the living being that is eaten.
    /// </summary>
    [Required]
    public required Guid CibleId { get; init; }
}
