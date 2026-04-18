using TTC;

namespace TTC_Test
{
    [TestClass]
    public sealed class UnitTest
    {
        [TestMethod]
        public void MapGenerator_ValidCity3x3_ShouldCreateCity()
        {
            string[] map =
            {
                "1C1;1C1;1C1",
                "1C1;1C1;1C1",
                "1C1;1C1;1C1"
            };

            string path = Path.GetTempFileName();
            File.WriteAllLines(path, map);

            var gameEngine = new GameEngine(path);

            Assert.AreEqual(1, gameEngine.GameMap.Cities.Count);
            Assert.AreEqual(9, gameEngine.GameMap.Cities[0].Tiles.Count);
        }

        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void MapGenerator_InvalidCity_ShouldThrow()
        {
            string[] map =
            {
                "1C1;1M;1C1",
                "1M;1C1;1M",
                "1C1;1M;1C1"
            };

            string path = Path.GetTempFileName();
            File.WriteAllLines(path, map);

            var gameEngine = new GameEngine(path);
        }

        [TestMethod]
        public void MapGenerator_ValidFactory2x2_ShouldCreateFactory()
        {
            string[] map =
            {
                "1F1;1F1",
                "1F1;1F1"
            };

            string path = Path.GetTempFileName();
            File.WriteAllLines(path, map);

            var gameEngine = new GameEngine(path);

            Assert.AreEqual(1, gameEngine.GameMap.Industries.Count);
            Assert.AreEqual(4, gameEngine.GameMap.Industries[0].Tiles.Count);
        }

        [TestMethod]
        public void MapGenerator_FieldShouldReferenceStructure()
        {
            string[] map =
            {
                "1C1;1C1;1C1",
                "1C1;1C1;1C1",
                "1C1;1C1;1C1"
            };

            string path = Path.GetTempFileName();
            File.WriteAllLines(path, map);

            var gameEngine = new GameEngine(path);

            var city = gameEngine.GameMap.Cities[0];

            foreach (var tile in city.Tiles)
            {
                Assert.AreEqual(city, tile.Structure);
            }
        }

        [TestMethod]
        public void MapGenerator_MultipleStructures_ShouldSeparateCorrectly()
        {
            string[] map =
            {
                "1C1;1C1;1C1;1F2;1F2",
                "1C1;1C1;1C1;1F2;1F2",
                "1C1;1C1;1C1;1M;1M"
            };

            string path = Path.GetTempFileName();
            File.WriteAllLines(path, map);

            var gameEngine = new GameEngine(path);

            Assert.AreEqual(1, gameEngine.GameMap.Cities.Count);
            Assert.AreEqual(1, gameEngine.GameMap.Industries.Count);
        }

        [TestMethod]
        public void City_ShouldHaveValidType()
        {
            var city = new City();

            Assert.IsTrue(Enum.IsDefined(typeof(CityField), city.CityFieldType));
        }
    }
}
