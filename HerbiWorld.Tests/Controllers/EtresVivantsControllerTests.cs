using HerbiWorld.Controllers;
using HerbiWorld.Dtos;
using HerbiWorld.Models;
using HerbiWorld.Stores;
using Microsoft.AspNetCore.Mvc;

namespace HerbiWorld.Tests.Controllers;

public class EtresVivantsControllerTests
{
    private readonly EtresVivantsController _controller = new();

    [Fact]
    public void GetAllReturnsOkWithEntities()
    {
        var result = _controller.GetAll();

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var items = Assert.IsAssignableFrom<IReadOnlyList<EtreVivant>>(okResult.Value);
        Assert.NotEmpty(items);
    }

    [Theory]
    [InlineData("mammouth")]
    [InlineData("koala")]
    [InlineData("bambou")]
    public void CreateReturnsCreatedForValidType(string type)
    {
        var request = new CreateEtreVivantRequest
        {
            Type = type,
            Nom = $"Test_{type}",
            DateDeNaissance = new DateOnly(2024, 5, 1)
        };

        var result = _controller.Create(request);

        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        var entity = Assert.IsAssignableFrom<EtreVivant>(createdResult.Value);
        Assert.Equal(request.Nom, entity.Nom);
        Assert.Equal(request.DateDeNaissance, entity.DateDeNaissance);

        // Cleanup
        EtreVivantStore.Remove(entity.Id);
    }

    [Fact]
    public void CreateThrowsForUnknownType()
    {
        var request = new CreateEtreVivantRequest
        {
            Type = "dragon",
            Nom = "Feu",
            DateDeNaissance = new DateOnly(2024, 1, 1)
        };

        Assert.Throws<InvalidOperationException>(() => _controller.Create(request));
    }

    [Theory]
    [InlineData("Mammouth")]
    [InlineData("KOALA")]
    [InlineData("BaMbOu")]
    public void CreateHandlesCaseInsensitiveType(string type)
    {
        var request = new CreateEtreVivantRequest
        {
            Type = type,
            Nom = $"CaseTest_{type}",
            DateDeNaissance = new DateOnly(2024, 1, 1)
        };

        var result = _controller.Create(request);

        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        var entity = Assert.IsAssignableFrom<EtreVivant>(createdResult.Value);
        Assert.Equal(request.Nom, entity.Nom);

        // Cleanup
        EtreVivantStore.Remove(entity.Id);
    }

    [Fact]
    public void MangerReturnsNotFoundWhenEaterDoesNotExist()
    {
        var plante = new Bambou { Nom = "B", DateDeNaissance = new DateOnly(2024, 1, 1) };
        EtreVivantStore.Add(plante);

        var request = new MangerRequest { CibleId = plante.Id };
        var result = _controller.Manger(Guid.NewGuid(), request);

        Assert.IsType<NotFoundObjectResult>(result);

        // Cleanup
        EtreVivantStore.Remove(plante.Id);
    }

    [Fact]
    public void MangerReturnsNotFoundWhenTargetDoesNotExist()
    {
        var herbivore = new Mammouth { Nom = "M", DateDeNaissance = new DateOnly(2024, 1, 1) };
        EtreVivantStore.Add(herbivore);

        var request = new MangerRequest { CibleId = Guid.NewGuid() };
        var result = _controller.Manger(herbivore.Id, request);

        Assert.IsType<NotFoundObjectResult>(result);

        // Cleanup
        EtreVivantStore.Remove(herbivore.Id);
    }

    [Fact]
    public void MangerReturnsBadRequestWhenEaterIsNotHerbivore()
    {
        var plante = new Bambou { Nom = "Bambou1", DateDeNaissance = new DateOnly(2024, 1, 1) };
        var autrePlante = new Bambou { Nom = "Bambou2", DateDeNaissance = new DateOnly(2024, 1, 1) };
        EtreVivantStore.Add(plante);
        EtreVivantStore.Add(autrePlante);

        var request = new MangerRequest { CibleId = autrePlante.Id };
        var result = _controller.Manger(plante.Id, request);

        Assert.IsType<BadRequestObjectResult>(result);

        // Cleanup
        EtreVivantStore.Remove(plante.Id);
        EtreVivantStore.Remove(autrePlante.Id);
    }

    [Fact]
    public void MangerReturnsBadRequestWhenTargetIsNotPlante()
    {
        var herbivore = new Mammouth { Nom = "Manny", DateDeNaissance = new DateOnly(2024, 1, 1) };
        var autreHerbivore = new Koala { Nom = "Koko", DateDeNaissance = new DateOnly(2024, 1, 1) };
        EtreVivantStore.Add(herbivore);
        EtreVivantStore.Add(autreHerbivore);

        var request = new MangerRequest { CibleId = autreHerbivore.Id };
        var result = _controller.Manger(herbivore.Id, request);

        Assert.IsType<BadRequestObjectResult>(result);

        // Cleanup
        EtreVivantStore.Remove(herbivore.Id);
        EtreVivantStore.Remove(autreHerbivore.Id);
    }

    [Fact]
    public void MangerReturnsOkAndRemovesPlante()
    {
        var herbivore = new Mammouth { Nom = "MannyEat", DateDeNaissance = new DateOnly(2024, 1, 1) };
        var plante = new Bambou { Nom = "BambouEat", DateDeNaissance = new DateOnly(2024, 1, 1) };
        EtreVivantStore.Add(herbivore);
        EtreVivantStore.Add(plante);

        var request = new MangerRequest { CibleId = plante.Id };
        var result = _controller.Manger(herbivore.Id, request);

        Assert.IsType<OkObjectResult>(result);
        Assert.Null(EtreVivantStore.GetById(plante.Id));

        // Cleanup
        EtreVivantStore.Remove(herbivore.Id);
    }
}
