using Microsoft.VisualStudio.TestTools.UnitTesting;
using TTC;
namespace TTC_Test;

[TestClass]
public class MapTests
{
    [TestMethod]
    public void GetField_OutOfBounds_ShouldReturnNull()
    {
        var map = new Map();
        map.GenerateMap(10, 10); // 10x10-es pálya

        Assert.IsNull(map.GetField(-1, 5));

        Assert.IsNull(map.GetField(10, 5));
    }

    [TestMethod]
    public void GetNeighbours_CornerField_ShouldReturnOnlyTwoNeighbours()
    {
        var map = new Map();
        map.GenerateMap(10, 10);

        // egy sarok a (0,0)-n
        for (int x = 0; x < 10; x++)
            for (int y = 0; y < 10; y++)
                map.Fields[x, y] = new Field(x, y);

        var cornerField = map.GetField(0, 0);
        var neighbours = map.GetNeighbours(cornerField!);

        // A (0,0)-nak csak Jobbra (1,0) és Lefelé (0,1) van szomszédja
        Assert.AreEqual(2, neighbours.Count);
    }

    [TestMethod]
    public void FindRoute_ValidPathExists_ShouldReturnRouteList()
    {
        var map = new Map();
        map.GenerateMap(3, 1);

        // 3 mezõ, rajtuk utakkal (összekötve balra-jobbra)
        for (int x = 0; x < 3; x++)
        {
            map.Fields[x, 0] = new Field(x, 0);
            map.Fields[x, 0].Content = new Road(DirectionMask.LEFT | DirectionMask.RIGHT);
        }

        var start = map.GetField(0, 0);
        var end = map.GetField(2, 0);

        // Útvonalkeresés balról jobbra indulva
        var route = map.FindRoute(start!, end!, Directions.RIGHT);

        Assert.IsNotNull(route);
        Assert.AreEqual(3, route.Count); // Start, Közép, Cél mezõk a listában
        Assert.AreEqual(end, route[route.Count - 1]); // Az utolsó elem a cél kell legyen
    }

    [TestMethod]
    public void FindRoute_NoPath_ShouldReturnNull()
    {
        var map = new Map();
        map.GenerateMap(3, 1);

        map.Fields[0, 0] = new Field(0, 0) { Content = new Road(DirectionMask.RIGHT) };
        map.Fields[1, 0] = new Field(1, 0); // Üres mezõ (fû)
        map.Fields[2, 0] = new Field(2, 0) { Content = new Road(DirectionMask.LEFT) };

        var start = map.GetField(0, 0);
        var end = map.GetField(2, 0);

        var route = map.FindRoute(start!, end!, Directions.RIGHT);

        Assert.IsNull(route, "Nem találhat utat, mert a középsõ mezõn nincs út!");
    }
}
