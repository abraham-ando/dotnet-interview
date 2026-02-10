using System.Text.Json.Serialization;

namespace HerbiWorld.Models;

/// <summary>
/// Base class for all living beings in HerbiWorld.
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(Mammouth), "Mammouth")]
[JsonDerivedType(typeof(Koala), "Koala")]
[JsonDerivedType(typeof(Bambou), "Bambou")]
public abstract class EtreVivant
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Nom { get; init; }
    public required DateOnly DateDeNaissance { get; init; }
}
