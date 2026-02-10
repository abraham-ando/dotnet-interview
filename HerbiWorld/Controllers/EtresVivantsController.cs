using HerbiWorld.Dtos;
using HerbiWorld.Models;
using HerbiWorld.Stores;
using Microsoft.AspNetCore.Mvc;

namespace HerbiWorld.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EtresVivantsController : ControllerBase
{
    /// <summary>
    /// Returns all living beings.
    /// </summary>
    [HttpGet]
    public ActionResult<IReadOnlyList<EtreVivant>> GetAll()
    {
        return Ok(EtreVivantStore.GetAll());
    }

    /// <summary>
    /// Creates a new living being.
    /// </summary>
    [HttpPost]
    public ActionResult<EtreVivant> Create([FromBody] CreateEtreVivantRequest request)
    {
        EtreVivant etreVivant = request.Type.ToLowerInvariant() switch
        {
            "mammouth" => new Mammouth { Nom = request.Nom, DateDeNaissance = request.DateDeNaissance },
            "koala" => new Koala { Nom = request.Nom, DateDeNaissance = request.DateDeNaissance },
            "bambou" => new Bambou { Nom = request.Nom, DateDeNaissance = request.DateDeNaissance },
            _ => throw new InvalidOperationException() // handled below
        };

        EtreVivantStore.Add(etreVivant);

        return CreatedAtAction(nameof(GetAll), new { id = etreVivant.Id }, etreVivant);
    }

    /// <summary>
    /// Living being <paramref name="id"/> eats living being <paramref name="request"/>.CibleId.
    /// Only herbivores can eat, and they can only eat plants.
    /// The eaten plant is removed from the store.
    /// </summary>
    [HttpPost("{id:guid}/manger")]
    public ActionResult Manger(Guid id, [FromBody] MangerRequest request)
    {
        var mangeur = EtreVivantStore.GetById(id);
        if (mangeur is null)
        {
            return NotFound($"Être vivant {id} introuvable.");
        }

        var cible = EtreVivantStore.GetById(request.CibleId);
        if (cible is null)
        {
            return NotFound($"Être vivant {request.CibleId} introuvable.");
        }

        if (mangeur is not Herbivore)
        {
            return BadRequest($"{mangeur.Nom} n'est pas un herbivore et ne peut pas manger.");
        }

        if (cible is not Plante)
        {
            return BadRequest($"{cible.Nom} n'est pas une plante et ne peut pas être mangé par un herbivore.");
        }

        EtreVivantStore.Remove(cible.Id);

        return Ok($"{mangeur.Nom} a mangé {cible.Nom}.");
    }
}
