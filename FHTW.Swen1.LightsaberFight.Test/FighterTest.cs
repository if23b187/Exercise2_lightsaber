using LightsaberFight.Fighter;
using LightsaberFight.Test.Fighter;
using NUnit.Framework;

namespace LightsaberFight.Test
{
    public class FighterTest
    {
        [Test]
        public void TestYodaHasBlueLightsaber()
        {
            // Arrange
            IFighter fighter = new Yoda();

            // Act
            var actual = fighter.Lightsaber.Color;

            // Assert
            Assert.AreEqual(LightsaberColor.Blue, actual);
        }

        [Test]
        public void TestLukeHasGreenLightsaber()
        {
            // Arrange
            IFighter fighter = new Luke();

            // Act
            var actual = fighter.Lightsaber.Color;

            // Assert
            Assert.AreEqual(LightsaberColor.Green, actual);
        }

        [Test]
        public void TestDarthVaderHasRedLightsaber()
        {
            // Arrange
            IFighter fighter = new DarthVader();

            // Act
            var actual = fighter.Lightsaber.Color;

            // Assert
            Assert.AreEqual(LightsaberColor.Red, actual);
        }

        [Test]
        public void TestUnknownHasUnknownLightsaber()
        {
            // Arrange
            IFighter fighter = new UnknownFighter();

            // Act
            var actual = fighter.Lightsaber.Color;

            // Assert
            Assert.AreEqual(LightsaberColor.Unknown, actual);
        }

        [Test]
        public void TestLukeAims()
        {
            // Arrange
            IFighter luke = new Luke();

            // Act & Assert
            Assert.AreEqual(Aim.Attack, luke.NextAim(), "1st Aim should be Attack");
            Assert.AreEqual(Aim.Attack, luke.NextAim(), "2nd Aim should be Attack");
            Assert.AreEqual(Aim.Defense, luke.NextAim(), "3rd Aim should be Defense");
            Assert.AreEqual(Aim.Attack, luke.NextAim(), "4th Aim should be Attack");
            Assert.AreEqual(Aim.Attack, luke.NextAim(), "5th Aim should be Attack");
            Assert.AreEqual(Aim.Defense, luke.NextAim(), "6th Aim should be Defense");
        }

    }

}