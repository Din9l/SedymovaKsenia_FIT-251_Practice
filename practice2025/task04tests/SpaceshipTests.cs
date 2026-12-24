using task04;
using Xunit;

namespace task04tests;

public class SpaceshipTests
{
    [Fact]
    public void CruiserStats_MatchExpectedValues()
    {
        ISpaceship ship = new Cruiser();
        Assert.Equal(50, ship.Speed);
        Assert.Equal(100, ship.FirePower);
    }
    [Fact]
    public void FighterStats_MatchExpectedValues()
    {
        ISpaceship ship = new Fighter();
        Assert.Equal(100, ship.Speed);
        Assert.Equal(40, ship.FirePower);
    }

    [Fact]
    public void Fighter_MovesFasterThanCruiser()
    {
        var fastShip = new Fighter();
        var heavyShip = new Cruiser();
        Assert.True(fastShip.Speed > heavyShip.Speed);
    }
    [Fact]
    public void Actions_ExecuteWithoutErrors()
    {
        ISpaceship[] fleet = { new Cruiser(), new Fighter() };
        foreach (var unit in fleet)
        {
            var ex = Record.Exception(() =>
            {
                unit.MoveForward();
                unit.Rotate(90);
                unit.Fire();
            });
            Assert.Null(ex);
        }
    }
}

