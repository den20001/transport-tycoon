using TTC;

namespace TTC_Test
{
    [TestClass]
    public class GameEngineTests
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

            //kis terraformálás mindig lehet
            engine.TerraformingUpAt(0, 1);

            var left = engine.GameMap.GetField(0, 1)?.Content as Road ?? null;
            var right = engine.GameMap.GetField(1, 1)?.Content as Road ?? null;

            Assert.IsNotNull(left);
            Assert.IsNotNull(right);

            //Kapcsolódnak még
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

            //2-szer emelünk, már remove-ol
            engine.TerraformingUpAt(0, 1);
            engine.TerraformingUpAt(0, 1);

            var left = engine.GameMap.GetField(0, 1)?.Content ?? null;
            var right = engine.GameMap.GetField(1, 1)?.Content ?? null;

            Assert.IsNotNull(left); //leszedi az utat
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

            engine.TerraformingUpAt(1, 1);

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

        [TestMethod]
        public void TrafficLight_ShouldNotBePlaced_OnStraightRoad()
        {
            string[] map =
            {
                "1M;1M;1M",
                "1R;1R;1R",
                "1M;1M;1M"
            };

            string path = Path.GetTempFileName();
            File.WriteAllLines(path, map);

            var engine = new GameEngine(path);

            engine.TrafficLightAt(1, 1);

            var road = engine.GameMap.GetField(1, 1)?.Content as Road;

            Assert.IsNotNull(road);
            Assert.IsNull(road!.TrafficLight);
        }

        [TestMethod]
        public void TrafficLight_ShouldBeRemoved_WhenRoadBecomesInvalid()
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

            engine.DeleteRoadAt(1, 0);
            engine.DeleteRoadAt(0, 1);

            var road = engine.GameMap.GetField(1, 1)?.Content as Road;

            Assert.IsNotNull(road);
            Assert.IsNull(road!.TrafficLight);
        }

        [TestMethod]
        public void TrafficLight_ShouldBeRemoved_WhenSlopeBecomesInvalid()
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

            engine.TerraformingUpAt(1, 1);
            engine.TerraformingUpAt(1, 1);

            var road = engine.GameMap.GetField(1, 1)?.Content as Road;

            if (road != null)
            {
                Assert.IsNull(road.TrafficLight);
            }
        }
    }
}
