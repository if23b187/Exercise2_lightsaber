using Moq;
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
            var mockedA = new Mock<IFighter>(); // mock
            var mockedB = new Mock<IFighter>(); // mock
            var combat = new Combat(mockedA.Object, mockedB.Object); // no mock

            // act
            combat.GameMechanics(Aim.Attack, Aim.Attack);    // the game-mechs for one round is applied

            // assert
            mockedA.Verify(mock => mock.ChangeVitality(-1), Times.Exactly(1));
            mockedB.Verify(mock => mock.ChangeVitality(-1), Times.Exactly(1));
        }

        [Test]
        public void TestMove_Attack2Defense()
        {
            // Arrange
            var fighterA = new Mock<IFighter>();
            var fighterB = new Mock<IFighter>();
            Combat combat = new Combat(fighterA.Object, fighterB.Object);

            // Act
            combat.GameMechanics(Aim.Attack, Aim.Defense);

            // Assert
            fighterA.Verify(mock => mock.ChangeVitality(-2), Times.Exactly(1));
            fighterB.Verify(mock => mock.ChangeVitality(-2), Times.Exactly(0));
        }

        [Test]
        public void TestMove_Attack2Rest()
        {
            // arrange
            var mockedA = new Mock<IFighter>();
            var mockedB = new Mock<IFighter>();
            var combat = new Mock<Combat>(mockedA.Object, mockedB.Object);

            // act
            combat.Object.GameMechanics(Aim.Attack, Aim.Rest);

            // assert
            mockedA.Verify(mock => mock.ChangeVitality(0), Times.Exactly(0));
            mockedB.Verify(mock => mock.ChangeVitality(-2), Times.AtLeastOnce);
        }

        [Test]
        public void TestGetWinner_one2one()
        {
            // arrange
            var mockedA = new Mock<IFighter>();
            var mockedB = new Mock<IFighter>();
            mockedA.Setup(mock => mock.Vitality).Returns(1);
            mockedB.Setup(mock => mock.Vitality).Returns(1);
            var combat = new Mock<Combat>(mockedA.Object, mockedB.Object);

            // act
            IFighter result = combat.Object.GetWinner();

            // assert
            Assert.IsNull(result, "There should not be a winner!");
        }


        [Test]
        public void TestGetWinner_Draw()
        {
            // Arrange
            var fighterA = new Mock<IFighter>();
            var fighterB = new Mock<IFighter>();
            fighterA.Setup(mock => mock.Vitality).Returns(1);
            fighterB.Setup(mock => mock.Vitality).Returns(1);
            var combat = new Combat(fighterA.Object, fighterB.Object);

            // Act
            var result = combat.GetWinner();

            // Assert
            Assert.IsNull(result, "There should not be a winner!");
        }
    }
}
