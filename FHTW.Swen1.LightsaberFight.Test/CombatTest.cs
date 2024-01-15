using NSubstitute;
using NUnit.Framework;
using LightsaberFight.Fighter;

namespace LightsaberFight.Test
{
    // https://github.com/Moq/moq4/wiki/Quickstart
    public class CombatTest
    {
        [Test]
        public void TestMove_Attack2Attack()
        {
            // arrange
            var mockedA = Substitute.For<IFighter>(); // mock
            var mockedB = Substitute.For<IFighter>(); // mock
            var combat = new Combat(mockedA, mockedB); // no mock

            // act
            combat.GameMechanics(Aim.Attack, Aim.Attack);    // the game-mechs for one round is applied

            // assert
            mockedA.Received(1).ChangeVitality(-1);
            mockedB.Received(1).ChangeVitality(-1);
        }

        [Test]
        public void TestMove_Attack2Defense()
        {
            // Arrange
            var fighterA = Substitute.For<IFighter>();
            var fighterB = Substitute.For<IFighter>();
            Combat combat = new Combat(fighterA, fighterB);

            // Act
            combat.GameMechanics(Aim.Attack, Aim.Defense);

            // Assert
            fighterA.Received(1).ChangeVitality(-2);
            fighterB.Received(0).ChangeVitality(-2);
        }

        [Test]
        public void TestMove_Attack2Rest()
        {
            // arrange
            var mockedA = Substitute.For<IFighter>();
            var mockedB = Substitute.For<IFighter>();
            var combat = Substitute.For<Combat>(mockedA, mockedB);

            // act
            combat.GameMechanics(Aim.Attack, Aim.Rest);

            // assert
            mockedA.Received(0).ChangeVitality(0);
            mockedB.Received(1).ChangeVitality(-2);
        }

        [Test]
        public void TestGetWinner_one2one()
        {
            // arrange
            var mockedA = Substitute.For<IFighter>();
            var mockedB = Substitute.For<IFighter>();
            mockedA.Vitality.Returns(1);
            mockedB.Vitality.Returns(1);
            var combat = Substitute.For<Combat>(mockedA, mockedB);

            // act
            IFighter result = combat.GetWinner();

            // assert
            Assert.That(result, Is.Null, "There should not be a winner!");
        }


        [Test]
        public void TestGetWinner_Draw()
        {
            // Arrange
            var fighterA = Substitute.For<IFighter>();
            var fighterB = Substitute.For<IFighter>();
            fighterA.Vitality.Returns(1);
            fighterB.Vitality.Returns(1);
            var combat = new Combat(fighterA, fighterB);

            // Act
            var result = combat.GetWinner();

            // Assert
            Assert.That(result, Is.Null, "There should not be a winner!");
        }
    }
}
