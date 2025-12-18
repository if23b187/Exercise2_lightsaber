using LightsaberFight.Fighter;

namespace FHTW.Swen1.LightsaberFight.Test;

public class FighterTests
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public void TestYodaVitality_when120_thenOk()
    {
        // Arrange
        AbstractFighter yoda = new Yoda();

        // Act
        int istVitality = yoda.Vitality;

        // Assert
        int sollVitality = 120;
        Assert.That(istVitality, Is.EqualTo(sollVitality));
    }

    [Test]
    public void TestYodaVitality_whenNot120_thenFail()
    {
        // Arrange
        AbstractFighter yoda = new DarthVader();

        // Act
        int istVitality = yoda.Vitality;

        // Assert
        int sollVitality = 120;
        Assert.That(istVitality, Is.EqualTo(sollVitality));    
    }

}