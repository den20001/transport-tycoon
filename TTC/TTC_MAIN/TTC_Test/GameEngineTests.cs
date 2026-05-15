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


        [TestMethod]
        public void BuildRoadAt_EmptyField_ShouldCost100_AndCreateRoad()
        {
            string[] map = { "1M;1M;1M" };
            string path = Path.GetTempFileName();
            File.WriteAllLines(path, map);
            var engine = new GameEngine(path);
            double initialBalance = engine.Economy.Balance;

            engine.BuildRoadAt(1, 0);

            var field = engine.GameMap.GetField(1, 0)?.Content;
            Assert.IsNotNull(field);
            Assert.IsInstanceOfType(field, typeof(Road));
            Assert.AreEqual(initialBalance - 100, engine.Economy.Balance); // Az üres mezőre építés pontosan 100-ba kerül
        }

        [TestMethod]
        public void BuildRoadAt_OnForest_ShouldCost150()
        {
            string[] map = { "1M;1T;1M" }; // 1T = Forest
            string path = Path.GetTempFileName();
            File.WriteAllLines(path, map);
            var engine = new GameEngine(path);
            double initialBalance = engine.Economy.Balance;

            engine.BuildRoadAt(1, 0); // Építés az erdőre

            var field = engine.GameMap.GetField(1, 0)?.Content;
            Assert.IsNotNull(field);
            Assert.IsInstanceOfType(field, typeof(Road));
            Assert.AreEqual(initialBalance - 150, engine.Economy.Balance); // Erdő irtása + útépítés 150-be kerül
        }

        [TestMethod]
        public void BuildRoadAt_InsufficientFunds_ShouldNotBuild()
        {
            string[] map = { "1M;1M;1M" };
            string path = Path.GetTempFileName();
            File.WriteAllLines(path, map);
            var engine = new GameEngine(path);

            // Kassza nullázás
            engine.Economy.DeductCost(engine.Economy.Balance);

            engine.BuildRoadAt(1, 0);

            var field = engine.GameMap.GetField(1, 0)?.Content;
            Assert.IsNull(field); // Nem épült meg az út
        }

        [TestMethod]
        public void BuildStopAt_NextToCity_StraightRoad_ShouldCreateStop()
        {
            // Egy érvényes 3x3-as város (1C1) és alatta egy egyenes út
            string[] map = {
                "1C1;1C1;1C1;1M",
                "1C1;1C1;1C1;1M",
                "1C1;1C1;1C1;1M",
                "1M;1R;1R;1R"
            };
            string path = Path.GetTempFileName();
            File.WriteAllLines(path, map);
            var engine = new GameEngine(path);

            // A (2,3) koordinátán lévő út egyenes, és pont a (2,2) városmező alatt van
            engine.BuildStopAt(2, 3);

            var road = engine.GameMap.GetField(2, 3)?.Content as Road;
            Assert.IsNotNull(road);
            Assert.IsTrue(road.IsStop); // Sikeresen megállóvá alakult
        }

        [TestMethod]
        public void BuildStopAt_CurveRoad_ShouldNotCreateStop()
        {
            // Egy érvényes 3x3-as város, alatta kanyarodó út (Jobbra és Le)
            string[] map = {
                "1C1;1C1;1C1;1M",
                "1C1;1C1;1C1;1M",
                "1C1;1C1;1C1;1M",
                "1M;1R;1R;1M",
                "1M;1R;1M;1M"
            };
            string path = Path.GetTempFileName();
            File.WriteAllLines(path, map);
            var engine = new GameEngine(path);

            // Az (1,3) út kanyar, hiába van a város (1,2) mellett
            engine.BuildStopAt(1, 3);

            var road = engine.GameMap.GetField(1, 3)?.Content as Road;
            Assert.IsNotNull(road);
            Assert.IsFalse(road.IsStop); // Nem lehet megálló
        }

        [TestMethod]
        public void DeleteRoadAt_WithTrafficLight_ShouldOnlyRemoveLightFirst()
        {
            // Kereszteződés
            string[] map = {
                "1M;1R;1M",
                "1R;1R;1R",
                "1M;1R;1M"
            };
            string path = Path.GetTempFileName();
            File.WriteAllLines(path, map);
            var engine = new GameEngine(path);

            // Lámpa lerakása a kereszteződésbe
            engine.TrafficLightAt(1, 1);
            var road = engine.GameMap.GetField(1, 1)?.Content as Road;
            Assert.IsTrue(road!.HasTrafficLight);

            // Első törlés
            engine.DeleteRoadAt(1, 1);

            // A lámpa eltűnt, de az út még megvan
            Assert.IsFalse(road.HasTrafficLight);
            Assert.IsNotNull(engine.GameMap.GetField(1, 1)?.Content);

            // Második törlés
            engine.DeleteRoadAt(1, 1);

            // Most már maga az út is törlődött
            Assert.IsNull(engine.GameMap.GetField(1, 1)?.Content);
        }

        [TestMethod]
        public void SetSpeed_ShouldChangeCurrentSpeed()
        {
            string[] map = { "1M;1M" };
            string path = Path.GetTempFileName();
            File.WriteAllLines(path, map);
            var engine = new GameEngine(path);

            engine.SetSpeed(2); // GameSpeed.Fast

            Assert.AreEqual(GameSpeed.Fast, engine.CurrentSpeed);
        }
        [TestMethod]
        public void SellVehicleTest()
        {
            string[] map = { "1M;1M;1M" };
            string path = Path.GetTempFileName();
            File.WriteAllLines(path, map);
            var engine = new GameEngine(path);
            engine.PlayerVehicles.AddLoadedVehicle(VehicleModel.Truck_Res1);
            engine.PlayerVehicles.AddLoadedVehicle(VehicleModel.Truck_Res2);
            engine.PlayerVehicles.AddLoadedVehicle(VehicleModel.Truck_Prod1);
            engine.PlayerVehicles.AddLoadedVehicle(VehicleModel.Truck_Prod2);
            engine.PlayerVehicles.AddLoadedVehicle(VehicleModel.Bus1);
            engine.PlayerVehicles.AddLoadedVehicle(VehicleModel.Bus2);
            var init = engine.Economy.Balance;
            engine.SellVehicle(engine.PlayerVehicles.OwnedVehicles[0]);
            Assert.AreEqual(init + ((Garage.GetPriceForModel(VehicleModel.Truck_Res1) / 2)), engine.Economy.Balance);
            init = engine.Economy.Balance;
            engine.SellVehicle(engine.PlayerVehicles.OwnedVehicles[0]);
            Assert.AreEqual(init + ((Garage.GetPriceForModel(VehicleModel.Truck_Res2) / 2)), engine.Economy.Balance);
            init = engine.Economy.Balance;
            engine.SellVehicle(engine.PlayerVehicles.OwnedVehicles[0]);
            Assert.AreEqual(init + ((Garage.GetPriceForModel(VehicleModel.Truck_Prod1) / 2)), engine.Economy.Balance);
            init = engine.Economy.Balance;
            engine.SellVehicle(engine.PlayerVehicles.OwnedVehicles[0]);
            Assert.AreEqual(init + ((Garage.GetPriceForModel(VehicleModel.Truck_Prod2) / 2)), engine.Economy.Balance);
            init = engine.Economy.Balance;
            engine.SellVehicle(engine.PlayerVehicles.OwnedVehicles[0]);
            Assert.AreEqual(init + ((Garage.GetPriceForModel(VehicleModel.Bus1) / 2)), engine.Economy.Balance);
            init = engine.Economy.Balance;
            engine.SellVehicle(engine.PlayerVehicles.OwnedVehicles[0]);
            Assert.AreEqual(init + ((Garage.GetPriceForModel(VehicleModel.Bus2) / 2)), engine.Economy.Balance);
        }
        [TestMethod]
        public void VehicleCargoUnload_Paid_Test()
        {
            string[] map = { "1M;1M;1M" };
            string path = Path.GetTempFileName();
            File.WriteAllLines(path, map);
            var engine = new GameEngine(path);
            var init = engine.Economy.Balance;
            engine.Vehicle_CargoUnload(null, new CargoUnloadEventArgs(1, "wood"));
            Assert.AreEqual(init + 2, engine.Economy.Balance);

            init = engine.Economy.Balance;
            engine.Vehicle_CargoUnload(null, new CargoUnloadEventArgs(1, "ores"));
            Assert.AreEqual(init + 3, engine.Economy.Balance);
            init = engine.Economy.Balance;
            engine.Vehicle_CargoUnload(null, new CargoUnloadEventArgs(1, "people"));
            Assert.AreEqual(init + 8, engine.Economy.Balance);
            init = engine.Economy.Balance;
            engine.Vehicle_CargoUnload(null, new CargoUnloadEventArgs(1, "iron"));
            Assert.AreEqual(init + 5, engine.Economy.Balance);
            init = engine.Economy.Balance;
            engine.Vehicle_CargoUnload(null, new CargoUnloadEventArgs(1, "steel"));
            Assert.AreEqual(init + 80, engine.Economy.Balance);
            init = engine.Economy.Balance;
            engine.Vehicle_CargoUnload(null, new CargoUnloadEventArgs(1, "paper"));
            Assert.AreEqual(init + 30, engine.Economy.Balance);
            init = engine.Economy.Balance;
            engine.Vehicle_CargoUnload(null, new CargoUnloadEventArgs(1, "a"));
            Assert.AreEqual(init, engine.Economy.Balance);
        }
    }
}
