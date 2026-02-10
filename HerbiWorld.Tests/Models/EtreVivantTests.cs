using HerbiWorld.Models;

namespace HerbiWorld.Tests.Models;

public class EtreVivantTests
{
    [Fact]
    public void MammouthIsHerbivore()
    {
        var mammouth = new Mammouth { Nom = "M", DateDeNaissance = new DateOnly(2024, 1, 1) };

        Assert.IsAssignableFrom<Herbivore>(mammouth);
        Assert.IsAssignableFrom<EtreVivant>(mammouth);
    }

    [Fact]
    public void KoalaIsHerbivore()
    {
        var koala = new Koala { Nom = "K", DateDeNaissance = new DateOnly(2024, 1, 1) };

        Assert.IsAssignableFrom<Herbivore>(koala);
        Assert.IsAssignableFrom<EtreVivant>(koala);
    }

    [Fact]
    public void BambouIsPlante()
    {
        var bambou = new Bambou { Nom = "B", DateDeNaissance = new DateOnly(2024, 1, 1) };

        Assert.IsAssignableFrom<Plante>(bambou);
        Assert.IsAssignableFrom<EtreVivant>(bambou);
    }

    [Fact]
    public void BambouIsNotHerbivore()
    {
        var bambou = new Bambou { Nom = "B", DateDeNaissance = new DateOnly(2024, 1, 1) };

        Assert.IsNotType<Herbivore>(bambou);
    }

    [Fact]
    public void MammouthIsNotPlante()
    {
        var mammouth = new Mammouth { Nom = "M", DateDeNaissance = new DateOnly(2024, 1, 1) };

        Assert.IsNotType<Plante>(mammouth);
    }

    [Fact]
    public void IdIsGeneratedAutomatically()
    {
        var mammouth = new Mammouth { Nom = "M", DateDeNaissance = new DateOnly(2024, 1, 1) };

        Assert.NotEqual(Guid.Empty, mammouth.Id);
    }

    [Fact]
    public void TwoEntitiesHaveDifferentIds()
    {
        var a = new Mammouth { Nom = "A", DateDeNaissance = new DateOnly(2024, 1, 1) };
        var b = new Mammouth { Nom = "B", DateDeNaissance = new DateOnly(2024, 1, 1) };

        Assert.NotEqual(a.Id, b.Id);
    }

    [Fact]
    public void PropertiesAreAssignedCorrectly()
    {
        var date = new DateOnly(2023, 7, 14);
        var koala = new Koala { Nom = "TestKoala", DateDeNaissance = date };

        Assert.Equal("TestKoala", koala.Nom);
        Assert.Equal(date, koala.DateDeNaissance);
    }
}
