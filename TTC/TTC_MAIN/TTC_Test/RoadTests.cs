using Microsoft.VisualStudio.TestTools.UnitTesting;
using TTC;
namespace TTC_Test;

[TestClass]
public class RoadTests
{
    [TestMethod]
    public void Road_AddConnection_ShouldCorrectlyUpdateMask()
    {
        var road = new Road();
        road.AddConnection(DirectionMask.UP);
        road.AddConnection(DirectionMask.RIGHT);

        var dirs = road.GetAvailableDirections();

        Assert.AreEqual(2, dirs.Count);
        Assert.IsTrue(dirs.Contains(Directions.UP));
        Assert.IsTrue(dirs.Contains(Directions.RIGHT));
        Assert.IsFalse(dirs.Contains(Directions.DOWN));
    }

    [TestMethod]
    public void IsStop_SetTrueOnStraightRoad_ShouldSucceed()
    {
        // Egyenes út: FEL és LE
        var road = new Road(DirectionMask.UP | DirectionMask.DOWN);

        road.IsStop = true;

        Assert.IsTrue(road.IsStop);
    }

    [TestMethod]
    public void IsStop_SetTrueOnCurveOrJunction_ShouldFail()
    {
        // Kanyar: FEL és JOBBRA
        var curveRoad = new Road(DirectionMask.UP | DirectionMask.RIGHT);
        curveRoad.IsStop = true;

        // Keresztezõdés
        var junction = new Road(DirectionMask.UP | DirectionMask.DOWN | DirectionMask.LEFT | DirectionMask.RIGHT);
        junction.IsStop = true;

        Assert.IsFalse(curveRoad.IsStop, "A kanyar nem lehet megálló!");
        Assert.IsFalse(junction.IsStop, "A keresztezõdés nem lehet megálló!");
    }

    [TestMethod]
    public void IsPassable_TwoWayRoad_ShouldHandleLanesSeparately()
    {
        // Kétirányú egyenes út
        var road = new Road(DirectionMask.UP | DirectionMask.DOWN);

        road.SetPassable(Directions.UP, false);

        // Felfelé foglalt, lefelé szabadnak kell lennie
        Assert.IsFalse(road.IsPassable(Directions.UP));
        Assert.IsTrue(road.IsPassable(Directions.DOWN));
    }

    [TestMethod]
    public void IsPassable_Junction_ShouldHandleAsSingleBlock()
    {
        // Keresztezõdés (3 vagy több irány)
        var junction = new Road(DirectionMask.UP | DirectionMask.DOWN | DirectionMask.LEFT | DirectionMask.RIGHT);

        // A SetPassable(bool) lezárja az egész keresztezõdést
        junction.SetPassable(false);

        // Bármilyen irányból kérdezzük, foglaltnak kell lennie
        Assert.IsFalse(junction.IsPassable(Directions.UP));
        Assert.IsFalse(junction.IsPassable(Directions.LEFT));
    }
}
