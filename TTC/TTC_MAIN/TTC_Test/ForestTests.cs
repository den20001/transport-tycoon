using Microsoft.VisualStudio.TestTools.UnitTesting;
using TTC;
namespace TTC_Test;

[TestClass]
public class ForestTests
{
    [TestMethod]
    public void Forest_Constructor_ShouldSetInitialTreeCount()
    {
        var forest = new Forest(2);
        Assert.AreEqual(2, forest.TreeCount);
    }

    [TestMethod]
    public void IsPassable_ShouldAlwaysReturnFalse()
    {
        var forest = new Forest(1);
        // Az erdõn nem lehet áthajtani
        Assert.IsFalse(forest.IsPassable(Directions.UP));
        Assert.IsFalse(forest.IsPassable(Directions.LEFT));
    }

    [TestMethod]
    public void Grow_ShouldNeverExceedMaxTreeCount()
    {
        var forest = new Forest(4);

        for (int i = 0; i < 100; i++)
        {
            forest.Grow(out bool wantsToSpread);
        }

        // Mivel a logika "TreeCount < 4" esetén enged nõni, 4 fölé sosem mehet
        Assert.AreEqual(4, forest.TreeCount);
    }
}
