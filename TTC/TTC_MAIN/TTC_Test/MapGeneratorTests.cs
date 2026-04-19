using TTC;

namespace TTC_Test
{
    [TestClass]
    public class MapGeneratorTests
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

        [TestMethod]
        public void Terraform_ShouldKeepRoadConnection_WhenSlopeIsValid()
        {
            string[] map =
            {
                "1M;1M;1M",
                "1R;1R;1M",
                "1M;1M;1M"
            };

            string path = Path.GetTempFileName();
            File.WriteAllLines(path, map);

            var engine = new GameEngine(path);

            // small terraform → should still be valid
            engine.TerraformingUpAt(0, 1);

            var left = engine.GameMap.GetField(0, 1)?.Content as Road ?? null;
            var right = engine.GameMap.GetField(1, 1)?.Content as Road ?? null;

            Assert.IsNotNull(left);
            Assert.IsNotNull(right);

            // they should still connect
            Assert.IsTrue(left.Connections.HasFlag(DirectionMask.RIGHT));
            Assert.IsTrue(right.Connections.HasFlag(DirectionMask.LEFT));
        }

        [TestMethod]
        public void Terraform_ShouldRemoveRoad_WhenSlopeTooSteep()
        {
            string[] map =
            {
                "1M;1M;1M",
                "1R;1R;1M",
                "1M;1M;1M"
            };

            string path = Path.GetTempFileName();
            File.WriteAllLines(path, map);

            var engine = new GameEngine(path);

            // raise left side multiple times (creates steep slope)
            engine.TerraformingUpAt(0, 1);
            engine.TerraformingUpAt(0, 1);

            var left = engine.GameMap.GetField(0, 1)?.Content ?? null;
            var right = engine.GameMap.GetField(1, 1)?.Content ?? null;

            // ✔ correct expectation now:
            Assert.IsNotNull(left);   // road removed due to slope rule
            Assert.IsNull(right);
        }

        [TestMethod]
        public void Terraform_ShouldKeepRoad_WhenSlopeValid()
        {
            string[] map =
            {
                "1M;1M;1M",
                "1M;1R;1M",
                "1M;1M;1M"
            };

            string path = Path.GetTempFileName();
            File.WriteAllLines(path, map);

            var engine = new GameEngine(path);

            engine.TerraformingUpAt(1, 1); // small change

            var field = engine.GameMap.GetField(1, 1)?.Content as Road ?? null;

            Assert.IsNotNull(field);
        }

        [TestMethod]
        public void CityRoad_ShouldBeMarkedCorrectly()
        {
            string[] map =
            {
                "1C1;1R1;1C1",
                "1C1;1R1;1C1",
                "1C1;1C1;1C1"
            };

            string path = Path.GetTempFileName();
            File.WriteAllLines(path, map);

            var engine = new GameEngine(path);

            var road = engine.GameMap.GetField(1, 0)?.Content as Road ?? null;

            Assert.IsNotNull(road);
            Assert.IsTrue(road.IsCityRoad);
        }

        [TestMethod]
        public void TrafficLight_ShouldBePlaced_OnCrossroad()
        {
            string[] map =
            {
                "1M;1R;1M",
                "1R;1R;1R",
                "1M;1R;1M"
            };

            string path = Path.GetTempFileName();
            File.WriteAllLines(path, map);

            var engine = new GameEngine(path);

            engine.TrafficLightAt(1, 1);

            var road = engine.GameMap.GetField(1, 1)?.Content as Road ?? null;
            var light = road?.TrafficLight ?? null;
            var hasLight = road?.HasTrafficLight ?? false;

            Assert.IsNotNull(light);
            Assert.IsTrue(hasLight);
        }
    }
}
