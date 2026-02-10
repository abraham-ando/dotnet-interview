using HerbiWorld.Models;

namespace HerbiWorld.Stores;

/// <summary>
/// In-memory static store for living beings.
/// </summary>
public static class EtreVivantStore
{
    private static readonly List<EtreVivant> _etresVivants =
    [
        new Mammouth { Nom = "Manny", DateDeNaissance = new DateOnly(2000, 1, 1) },
        new Koala { Nom = "Koko", DateDeNaissance = new DateOnly(2015, 6, 15) },
        new Bambou { Nom = "Bambi", DateDeNaissance = new DateOnly(2020, 3, 20) }
    ];

    /// <summary>
    /// Returns all living beings.
    /// </summary>
    public static IReadOnlyList<EtreVivant> GetAll() => _etresVivants.AsReadOnly();

    /// <summary>
    /// Finds a living being by its identifier.
    /// </summary>
    public static EtreVivant? GetById(Guid id) => _etresVivants.Find(e => e.Id == id);

    /// <summary>
    /// Adds a new living being to the store.
    /// </summary>
    public static void Add(EtreVivant etreVivant) => _etresVivants.Add(etreVivant);

    /// <summary>
    /// Removes a living being from the store.
    /// </summary>
    public static bool Remove(Guid id)
    {
        var entity = GetById(id);
        return entity is not null && _etresVivants.Remove(entity);
    }
}
