using HerbiWorld.Models;
using HerbiWorld.Stores;

namespace HerbiWorld.Tests.Stores;

public class EtreVivantStoreTests
{
    [Fact]
    public void GetAllReturnsPreSeededEntities()
    {
        var all = EtreVivantStore.GetAll();

        Assert.NotEmpty(all);
    }

    [Fact]
    public void GetByIdReturnsNullWhenIdDoesNotExist()
    {
        var result = EtreVivantStore.GetById(Guid.NewGuid());

        Assert.Null(result);
    }

    [Fact]
    public void GetByIdReturnsEntityWhenIdExists()
    {
        var existing = EtreVivantStore.GetAll()[0];

        var result = EtreVivantStore.GetById(existing.Id);

        Assert.NotNull(result);
        Assert.Equal(existing.Id, result.Id);
    }

    [Fact]
    public void AddIncreasesCount()
    {
        var countBefore = EtreVivantStore.GetAll().Count;
        var newEntity = new Bambou { Nom = "TestBambou", DateDeNaissance = new DateOnly(2024, 1, 1) };

        EtreVivantStore.Add(newEntity);

        Assert.Equal(countBefore + 1, EtreVivantStore.GetAll().Count);
        Assert.NotNull(EtreVivantStore.GetById(newEntity.Id));

        // Cleanup to avoid polluting other tests
        EtreVivantStore.Remove(newEntity.Id);
    }

    [Fact]
    public void RemoveReturnsTrueAndRemovesEntity()
    {
        var entity = new Koala { Nom = "ToRemove", DateDeNaissance = new DateOnly(2024, 1, 1) };
        EtreVivantStore.Add(entity);

        var result = EtreVivantStore.Remove(entity.Id);

        Assert.True(result);
        Assert.Null(EtreVivantStore.GetById(entity.Id));
    }

    [Fact]
    public void RemoveReturnsFalseWhenIdDoesNotExist()
    {
        var result = EtreVivantStore.Remove(Guid.NewGuid());

        Assert.False(result);
    }
}
