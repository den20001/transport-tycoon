using Avalonia.Interactivity;
using Avalonia.Metadata;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TTC;

namespace TTC_Test
{
    [TestClass]
    public class VehicleLoadTests
    {
        [TestMethod]
        public void Bus1_LoadTest_City() //városokban felveszi a busz1 az utasokat
        {
            Field stop = new Field(0, 0);
            List<Field> route = new List<Field>();
            List<Field> stops = new List<Field>();
            route.Add(stop);
            stops.Add(stop);
            stops.Add(stop);
            stop.Content = new Road(DirectionMask.UP | DirectionMask.DOWN);
            var a = stop.Content as Road;
            a.IsStop = true;

            CityStructure city = new CityStructure();
            stop.NeighbouringStructure = city;
            city.SetCities();
            city.PassengerCount = 1;
            city.Population = 100000000;
            


            Vehicle vehicle = new Bus1();
            vehicle.Route = route;
            vehicle.Stops = stops;
            vehicle.currField = 0;
            city.PassengerCount = 0;
            vehicle.LoadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
            Assert.AreEqual("", vehicle.CargoType);
            city.PassengerCount = 1;

            vehicle.LoadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());

            city.PassengerCount = 1;
            vehicle.LoadCargo();
            Assert.AreEqual(2, vehicle.GetFillLevel());

            city.PassengerCount = 10000000;
            vehicle.LoadCargo();
            Assert.AreEqual(vehicle.Capacity, vehicle.GetFillLevel());
        }
        [TestMethod]
        public void Bus1_LoadTest_Factory() //bármilyen tipusú gyárhoz megy a busz1, nem vehet fel terméket
        {
            Field stop = new Field(0, 0);
            List<Field> route = new List<Field>();
            List<Field> stops = new List<Field>();
            route.Add(stop);
            stops.Add(stop);
            stops.Add(stop);
            stop.Content = new Road(DirectionMask.UP | DirectionMask.DOWN);
            var a = stop.Content as Road;
            a.IsStop = true;

            FactoryStructure factory = new FactoryStructure();
            stop.NeighbouringStructure = factory;
            factory.Output = 100000;

            Vehicle vehicle = new Bus1();
            vehicle.Route = route;
            vehicle.Stops = stops;
            vehicle.currField = 0;

            factory.ID = 0;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
            Assert.AreEqual(100000, factory.Output);
            factory.ID = 1;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
            Assert.AreEqual(100000, factory.Output);
            factory.ID = 2;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
            Assert.AreEqual(100000, factory.Output);
            factory.ID = 3;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
            Assert.AreEqual(100000, factory.Output);
            factory.ID = 4;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
            Assert.AreEqual(100000, factory.Output);
        }
        [TestMethod]
        public void Bus2_LoadTest_City() //városokban felveszi a busz2 az utasokat
        {
            Field stop = new Field(0, 0);
            List<Field> route = new List<Field>();
            List<Field> stops = new List<Field>();
            route.Add(stop);
            stops.Add(stop);
            stops.Add(stop);
            stop.Content = new Road(DirectionMask.UP | DirectionMask.DOWN);
            var a = stop.Content as Road;
            a.IsStop = true;

            CityStructure city = new CityStructure();
            stop.NeighbouringStructure = city;
            city.SetCities();
            city.PassengerCount = 1;
            city.Population = 100000000;


            Vehicle vehicle = new Bus2();
            vehicle.Route = route;
            vehicle.Stops = stops;
            vehicle.currField = 0;
            city.PassengerCount = 0;
            vehicle.LoadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
            Assert.AreEqual("", vehicle.CargoType);
            city.PassengerCount = 1;

            vehicle.LoadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());

            city.PassengerCount = 1;
            vehicle.LoadCargo();
            Assert.AreEqual(2, vehicle.GetFillLevel());

            city.PassengerCount = 10000000;
            vehicle.LoadCargo();
            Assert.AreEqual(vehicle.Capacity, vehicle.GetFillLevel());
        }
        [TestMethod]
        public void Bus2_LoadTest_Factory() //bármilyen tipusú gyárhoz megy a busz2, nem vehet fel terméket
        {
            Field stop = new Field(0, 0);
            List<Field> route = new List<Field>();
            List<Field> stops = new List<Field>();
            route.Add(stop);
            stops.Add(stop);
            stops.Add(stop);
            stop.Content = new Road(DirectionMask.UP | DirectionMask.DOWN);
            var a = stop.Content as Road;
            a.IsStop = true;

            FactoryStructure factory = new FactoryStructure();
            stop.NeighbouringStructure = factory;
            factory.Output = 100000;

            Vehicle vehicle = new Bus2();
            vehicle.Route = route;
            vehicle.Stops = stops;
            vehicle.currField = 0;
            

            factory.ID = 0;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
            Assert.AreEqual(100000, factory.Output);
            factory.ID = 1;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
            Assert.AreEqual(100000, factory.Output);
            factory.ID = 2;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
            Assert.AreEqual(100000, factory.Output);
            factory.ID = 3;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
            Assert.AreEqual(100000, factory.Output);
            factory.ID = 4;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
            Assert.AreEqual(100000, factory.Output);
        }
        [TestMethod]
        public void Truck_Prod1_LoadTest_City() //városokban nem veszi fel az utasokat a kamion
        {
            Field stop = new Field(0, 0);
            List<Field> route = new List<Field>();
            List<Field> stops = new List<Field>();
            route.Add(stop);
            stops.Add(stop);
            stops.Add(stop);
            stop.Content = new Road(DirectionMask.UP | DirectionMask.DOWN);
            var a = stop.Content as Road;
            a.IsStop = true;

            CityStructure city = new CityStructure();
            stop.NeighbouringStructure = city;
            city.SetCities();
            city.PassengerCount = 1000;
            city.Population = 100000000;


            Vehicle vehicle = new Truck_Prod1();
            vehicle.Route = route;
            vehicle.Stops = stops;
            vehicle.currField = 0;

            vehicle.LoadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
        }
        [TestMethod]
        public void Truck_Prod2_LoadTest_City() //városokban nem veszi fel az utasokat a kamion
        {
            Field stop = new Field(0, 0);
            List<Field> route = new List<Field>();
            List<Field> stops = new List<Field>();
            route.Add(stop);
            stops.Add(stop);
            stops.Add(stop);
            stop.Content = new Road(DirectionMask.UP | DirectionMask.DOWN);
            var a = stop.Content as Road;
            a.IsStop = true;

            CityStructure city = new CityStructure();
            stop.NeighbouringStructure = city;
            city.SetCities();
            city.PassengerCount = 1000;
            city.Population = 100000000;


            Vehicle vehicle = new Truck_Prod2();
            vehicle.Route = route;
            vehicle.Stops = stops;
            vehicle.currField = 0;

            vehicle.LoadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
        }
        [TestMethod]
        public void Truck_Res1_LoadTest_City() //városokban nem veszi fel az utasokat a kamion
        {
            Field stop = new Field(0, 0);
            List<Field> route = new List<Field>();
            List<Field> stops = new List<Field>();
            route.Add(stop);
            stops.Add(stop);
            stops.Add(stop);
            stop.Content = new Road(DirectionMask.UP | DirectionMask.DOWN);
            var a = stop.Content as Road;
            a.IsStop = true;

            CityStructure city = new CityStructure();
            stop.NeighbouringStructure = city;
            city.SetCities();
            city.PassengerCount = 1000;
            city.Population = 100000000;


            Vehicle vehicle = new Truck_Res1();
            vehicle.Route = route;
            vehicle.Stops = stops;
            vehicle.currField = 0;

            vehicle.LoadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
        }
        [TestMethod]
        public void Truck_Res2_LoadTest_City() //városokban nem veszi fel az utasokat a kamion
        {
            Field stop = new Field(0, 0);
            List<Field> route = new List<Field>();
            List<Field> stops = new List<Field>();
            route.Add(stop);
            stops.Add(stop);
            stops.Add(stop);
            stop.Content = new Road(DirectionMask.UP | DirectionMask.DOWN);
            var a = stop.Content as Road;
            a.IsStop = true;

            CityStructure city = new CityStructure();
            stop.NeighbouringStructure = city;
            city.SetCities();
            city.PassengerCount = 1000;
            city.Population = 100000000;


            Vehicle vehicle = new Truck_Res2();
            vehicle.Route = route;
            vehicle.Stops = stops;
            vehicle.currField = 0;

            vehicle.LoadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
        }
        [TestMethod]
        public void Truck_Res1_LoadTest_Factory_Forestry()
        {
            Field stop = new Field(0, 0);
            List<Field> route = new List<Field>();
            List<Field> stops = new List<Field>();
            route.Add(stop);
            stops.Add(stop);
            stops.Add(stop);
            stop.Content = new Road(DirectionMask.UP | DirectionMask.DOWN);
            var a = stop.Content as Road;
            a.IsStop = true;

            FactoryStructure factory = new FactoryStructure();
            stop.NeighbouringStructure = factory;
            factory.Output = 1;

            Vehicle vehicle = new Truck_Res1();
            vehicle.Route = route;
            vehicle.Stops = stops;
            vehicle.currField = 0;

            factory.ID = 2;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
            factory.ID = 3;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
            factory.ID = 4;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
            Assert.AreEqual("", vehicle.CargoType);

            factory.ID = 0;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual("wood", vehicle.CargoType);
            factory.Output = 2;

            factory.ID = 1;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual("wood", vehicle.CargoType);
            factory.Output = 100000;

            factory.ID = 0;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(vehicle.Capacity, vehicle.GetFillLevel());
            Assert.AreEqual("wood", vehicle.CargoType);

        }
        [TestMethod]
        public void Truck_Res1_LoadTest_Mine()
        {
            Field stop = new Field(0, 0);
            List<Field> route = new List<Field>();
            List<Field> stops = new List<Field>();
            route.Add(stop);
            stops.Add(stop);
            stops.Add(stop);
            stop.Content = new Road(DirectionMask.UP | DirectionMask.DOWN);
            var a = stop.Content as Road;
            a.IsStop = true;

            FactoryStructure factory = new FactoryStructure();
            stop.NeighbouringStructure = factory;
            factory.Output = 1;

            Vehicle vehicle = new Truck_Res1();
            vehicle.Route = route;
            vehicle.Stops = stops;
            vehicle.currField = 0;

            factory.ID = 1;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual("ores", vehicle.CargoType);
            factory.Output = 2;

            factory.ID = 0;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual("ores", vehicle.CargoType);
            factory.Output = 100000;

            factory.ID = 1;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(vehicle.Capacity, vehicle.GetFillLevel());
            Assert.AreEqual("ores", vehicle.CargoType);

        }
        [TestMethod]
        public void Truck_Res2_LoadTest_Factory_Forestry()
        {
            Field stop = new Field(0, 0);
            List<Field> route = new List<Field>();
            List<Field> stops = new List<Field>();
            route.Add(stop);
            stops.Add(stop);
            stops.Add(stop);
            stop.Content = new Road(DirectionMask.UP | DirectionMask.DOWN);
            var a = stop.Content as Road;
            a.IsStop = true;

            FactoryStructure factory = new FactoryStructure();
            stop.NeighbouringStructure = factory;
            factory.Output = 1;

            Vehicle vehicle = new Truck_Res2();
            vehicle.Route = route;
            vehicle.Stops = stops;
            vehicle.currField = 0;

            factory.ID = 2;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
            factory.ID = 3;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
            factory.ID = 4;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
            Assert.AreEqual("", vehicle.CargoType);

            factory.ID = 0;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual("wood", vehicle.CargoType);
            factory.Output = 2;

            factory.ID = 1;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual("wood", vehicle.CargoType);
            factory.Output = 100000;

            factory.ID = 0;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(vehicle.Capacity, vehicle.GetFillLevel());
            Assert.AreEqual("wood", vehicle.CargoType);

        }
        [TestMethod]
        public void Truck_Res2_LoadTest_Mine()
        {
            Field stop = new Field(0, 0);
            List<Field> route = new List<Field>();
            List<Field> stops = new List<Field>();
            route.Add(stop);
            stops.Add(stop);
            stops.Add(stop);
            stop.Content = new Road(DirectionMask.UP | DirectionMask.DOWN);
            var a = stop.Content as Road;
            a.IsStop = true;

            FactoryStructure factory = new FactoryStructure();
            stop.NeighbouringStructure = factory;
            factory.Output = 1;

            Vehicle vehicle = new Truck_Res2();
            vehicle.Route = route;
            vehicle.Stops = stops;
            vehicle.currField = 0;

            factory.ID = 1;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual("ores", vehicle.CargoType);
            factory.Output = 2;

            factory.ID = 0;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual("ores", vehicle.CargoType);
            factory.Output = 100000;

            factory.ID = 1;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(vehicle.Capacity, vehicle.GetFillLevel());
            Assert.AreEqual("ores", vehicle.CargoType);

        }
        [TestMethod]
        public void Truck_Prod1_LoadTest_Iron()
        {
            Field stop = new Field(0, 0);
            List<Field> route = new List<Field>();
            List<Field> stops = new List<Field>();
            route.Add(stop);
            stops.Add(stop);
            stops.Add(stop);
            stop.Content = new Road(DirectionMask.UP | DirectionMask.DOWN);
            var a = stop.Content as Road;
            a.IsStop = true;

            FactoryStructure factory = new FactoryStructure();
            stop.NeighbouringStructure = factory;
            factory.Output = 1;

            Vehicle vehicle = new Truck_Prod1();
            vehicle.Route = route;
            vehicle.Stops = stops;
            vehicle.currField = 0;

            factory.ID = 1;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
            Assert.AreEqual("", vehicle.CargoType);
            factory.Output = 2;

            factory.ID = 0;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
            Assert.AreEqual("", vehicle.CargoType);
            factory.Output = 1;

            factory.ID = 2;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual("iron", vehicle.CargoType);
            factory.Output = 1;
            factory.ID = 3;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual("iron", vehicle.CargoType);
            factory.Output = 1;
            factory.ID = 4;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual("iron", vehicle.CargoType);
            factory.Output = 1;
            factory.ID = 0;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual("iron", vehicle.CargoType);
            factory.Output = 1;
            factory.ID = 1;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual("iron", vehicle.CargoType);
            factory.Output = 1;
            factory.ID = 2;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(2, vehicle.GetFillLevel());
            Assert.AreEqual("iron", vehicle.CargoType);
            factory.Output = 100000;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(vehicle.Capacity, vehicle.GetFillLevel());
            Assert.AreEqual("iron", vehicle.CargoType);
        }
        [TestMethod]
        public void Truck_Prod1_LoadTest_Steel()
        {
            Field stop = new Field(0, 0);
            List<Field> route = new List<Field>();
            List<Field> stops = new List<Field>();
            route.Add(stop);
            stops.Add(stop);
            stops.Add(stop);
            stop.Content = new Road(DirectionMask.UP | DirectionMask.DOWN);
            var a = stop.Content as Road;
            a.IsStop = true;

            FactoryStructure factory = new FactoryStructure();
            stop.NeighbouringStructure = factory;
            factory.Output = 1;

            Vehicle vehicle = new Truck_Prod1();
            vehicle.Route = route;
            vehicle.Stops = stops;
            vehicle.currField = 0;

            factory.ID = 1;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
            Assert.AreEqual("", vehicle.CargoType);
            factory.Output = 2;

            factory.ID = 0;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
            Assert.AreEqual("", vehicle.CargoType);
            factory.Output = 1;

            factory.ID = 4;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual("steel", vehicle.CargoType);
            factory.Output = 1;
            factory.ID = 2;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual("steel", vehicle.CargoType);
            factory.Output = 1;
            factory.ID = 3;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual("steel", vehicle.CargoType);
            factory.Output = 1;
            factory.ID = 0;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual("steel", vehicle.CargoType);
            factory.Output = 1;
            factory.ID = 1;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual("steel", vehicle.CargoType);
            factory.Output = 1;
            factory.ID = 4;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(2, vehicle.GetFillLevel());
            Assert.AreEqual("steel", vehicle.CargoType);
            factory.Output = 100000;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(vehicle.Capacity, vehicle.GetFillLevel());
            Assert.AreEqual("steel", vehicle.CargoType);
        }
        [TestMethod]
        public void Truck_Prod1_LoadTest_Paper()
        {
            Field stop = new Field(0, 0);
            List<Field> route = new List<Field>();
            List<Field> stops = new List<Field>();
            route.Add(stop);
            stops.Add(stop);
            stops.Add(stop);
            stop.Content = new Road(DirectionMask.UP | DirectionMask.DOWN);
            var a = stop.Content as Road;
            a.IsStop = true;

            FactoryStructure factory = new FactoryStructure();
            stop.NeighbouringStructure = factory;
            factory.Output = 1;

            Vehicle vehicle = new Truck_Prod1();
            vehicle.Route = route;
            vehicle.Stops = stops;
            vehicle.currField = 0;

            factory.ID = 1;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
            Assert.AreEqual("", vehicle.CargoType);
            factory.Output = 2;

            factory.ID = 0;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
            Assert.AreEqual("", vehicle.CargoType);
            factory.Output = 1;

            factory.ID = 3;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual("paper", vehicle.CargoType);
            factory.Output = 1;
            factory.ID = 2;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual("paper", vehicle.CargoType);
            factory.Output = 1;
            factory.ID = 4;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual("paper", vehicle.CargoType);
            factory.Output = 1;
            factory.ID = 0;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual("paper", vehicle.CargoType);
            factory.Output = 1;
            factory.ID = 1;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual("paper", vehicle.CargoType);
            factory.Output = 1;
            factory.ID = 3;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(2, vehicle.GetFillLevel());
            Assert.AreEqual("paper", vehicle.CargoType);
            factory.Output = 100000;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(vehicle.Capacity, vehicle.GetFillLevel());
            Assert.AreEqual("paper", vehicle.CargoType);
        }
        [TestMethod]
        public void Truck_Prod2_LoadTest_Iron()
        {
            Field stop = new Field(0, 0);
            List<Field> route = new List<Field>();
            List<Field> stops = new List<Field>();
            route.Add(stop);
            stops.Add(stop);
            stops.Add(stop);
            stop.Content = new Road(DirectionMask.UP | DirectionMask.DOWN);
            var a = stop.Content as Road;
            a.IsStop = true;

            FactoryStructure factory = new FactoryStructure();
            stop.NeighbouringStructure = factory;
            factory.Output = 1;

            Vehicle vehicle = new Truck_Prod2();
            vehicle.Route = route;
            vehicle.Stops = stops;
            vehicle.currField = 0;

            factory.ID = 1;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
            Assert.AreEqual("", vehicle.CargoType);
            factory.Output = 2;

            factory.ID = 0;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
            Assert.AreEqual("", vehicle.CargoType);
            factory.Output = 1;

            factory.ID = 2;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual("iron", vehicle.CargoType);
            factory.Output = 1;
            factory.ID = 3;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual("iron", vehicle.CargoType);
            factory.Output = 1;
            factory.ID = 4;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual("iron", vehicle.CargoType);
            factory.Output = 1;
            factory.ID = 0;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual("iron", vehicle.CargoType);
            factory.Output = 1;
            factory.ID = 1;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual("iron", vehicle.CargoType);
            factory.Output = 1;
            factory.ID = 2;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(2, vehicle.GetFillLevel());
            Assert.AreEqual("iron", vehicle.CargoType);
            factory.Output = 100000;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(vehicle.Capacity, vehicle.GetFillLevel());
            Assert.AreEqual("iron", vehicle.CargoType);
        }
        [TestMethod]
        public void Truck_Prod2_LoadTest_Steel()
        {
            Field stop = new Field(0, 0);
            List<Field> route = new List<Field>();
            List<Field> stops = new List<Field>();
            route.Add(stop);
            stops.Add(stop);
            stops.Add(stop);
            stop.Content = new Road(DirectionMask.UP | DirectionMask.DOWN);
            var a = stop.Content as Road;
            a.IsStop = true;

            FactoryStructure factory = new FactoryStructure();
            stop.NeighbouringStructure = factory;
            factory.Output = 1;

            Vehicle vehicle = new Truck_Prod2();
            vehicle.Route = route;
            vehicle.Stops = stops;
            vehicle.currField = 0;

            factory.ID = 1;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
            Assert.AreEqual("", vehicle.CargoType);
            factory.Output = 2;

            factory.ID = 0;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
            Assert.AreEqual("", vehicle.CargoType);
            factory.Output = 1;

            factory.ID = 4;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual("steel", vehicle.CargoType);
            factory.Output = 1;
            factory.ID = 2;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual("steel", vehicle.CargoType);
            factory.Output = 1;
            factory.ID = 3;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual("steel", vehicle.CargoType);
            factory.Output = 1;
            factory.ID = 0;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual("steel", vehicle.CargoType);
            factory.Output = 1;
            factory.ID = 1;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual("steel", vehicle.CargoType);
            factory.Output = 1;
            factory.ID = 4;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(2, vehicle.GetFillLevel());
            Assert.AreEqual("steel", vehicle.CargoType);
            factory.Output = 100000;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(vehicle.Capacity, vehicle.GetFillLevel());
            Assert.AreEqual("steel", vehicle.CargoType);
        }
        [TestMethod]
        public void Truck_Prod2_LoadTest_Paper()
        {
            Field stop = new Field(0, 0);
            List<Field> route = new List<Field>();
            List<Field> stops = new List<Field>();
            route.Add(stop);
            stops.Add(stop);
            stops.Add(stop);
            stop.Content = new Road(DirectionMask.UP | DirectionMask.DOWN);
            var a = stop.Content as Road;
            a.IsStop = true;

            FactoryStructure factory = new FactoryStructure();
            stop.NeighbouringStructure = factory;
            factory.Output = 1;

            Vehicle vehicle = new Truck_Prod2();
            vehicle.Route = route;
            vehicle.Stops = stops;
            vehicle.currField = 0;

            factory.ID = 1;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
            Assert.AreEqual("", vehicle.CargoType);
            factory.Output = 2;

            factory.ID = 0;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
            Assert.AreEqual("", vehicle.CargoType);
            factory.Output = 1;

            factory.ID = 3;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual("paper", vehicle.CargoType);
            factory.Output = 1;
            factory.ID = 2;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual("paper", vehicle.CargoType);
            factory.Output = 1;
            factory.ID = 4;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual("paper", vehicle.CargoType);
            factory.Output = 1;
            factory.ID = 0;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual("paper", vehicle.CargoType);
            factory.Output = 1;
            factory.ID = 1;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual("paper", vehicle.CargoType);
            factory.Output = 1;
            factory.ID = 3;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(2, vehicle.GetFillLevel());
            Assert.AreEqual("paper", vehicle.CargoType);
            factory.Output = 100000;
            factory.SetType();
            vehicle.LoadCargo();
            Assert.AreEqual(vehicle.Capacity, vehicle.GetFillLevel());
            Assert.AreEqual("paper", vehicle.CargoType);
        }

        [TestMethod]
        public void Bus1_UnloadTest()
        {
            Field stop = new Field(0, 0);
            List<Field> route = new List<Field>();
            List<Field> stops = new List<Field>();
            route.Add(stop);
            stops.Add(stop);
            stops.Add(stop);
            stop.Content = new Road(DirectionMask.UP | DirectionMask.DOWN);
            var a = stop.Content as Road;
            a.IsStop = true;

            CityStructure load_city = new CityStructure();
            stop.NeighbouringStructure = load_city;
            load_city.Population = 1;
            load_city.PassengerCount = 1;

            Vehicle vehicle = new Bus1();
            vehicle.Route = route;
            vehicle.Stops = stops;
            vehicle.currField = 0;

            vehicle.LoadCargo();

            FactoryStructure unloadFactoryStructure = new FactoryStructure();
            CityStructure unloadCityStructure = new CityStructure();
            stop.NeighbouringStructure = unloadFactoryStructure;

            unloadFactoryStructure.ID = 0;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            unloadFactoryStructure.ID = 1;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            unloadFactoryStructure.ID = 2;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            unloadFactoryStructure.ID = 3;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            unloadFactoryStructure.ID = 4;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());


            stop.NeighbouringStructure = unloadCityStructure;
            vehicle.UnloadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
            Assert.AreEqual(1, unloadCityStructure.Population);


        }
        [TestMethod]
        public void Bus2_UnloadTest()
        {
            Field stop = new Field(0, 0);
            List<Field> route = new List<Field>();
            List<Field> stops = new List<Field>();
            route.Add(stop);
            stops.Add(stop);
            stops.Add(stop);
            stop.Content = new Road(DirectionMask.UP | DirectionMask.DOWN);
            var a = stop.Content as Road;
            a.IsStop = true;

            CityStructure load_city = new CityStructure();
            stop.NeighbouringStructure = load_city;
            load_city.Population = 1;
            load_city.PassengerCount = 1;

            Vehicle vehicle = new Bus2();
            vehicle.Route = route;
            vehicle.Stops = stops;
            vehicle.currField = 0;

            vehicle.LoadCargo();

            FactoryStructure unloadFactoryStructure = new FactoryStructure();
            CityStructure unloadCityStructure = new CityStructure();
            stop.NeighbouringStructure = unloadFactoryStructure;

            unloadFactoryStructure.ID = 0;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            unloadFactoryStructure.ID = 1;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            unloadFactoryStructure.ID = 2;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            unloadFactoryStructure.ID = 3;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            unloadFactoryStructure.ID = 4;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());


            stop.NeighbouringStructure = unloadCityStructure;
            vehicle.UnloadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
            Assert.AreEqual(1, unloadCityStructure.Population);


        }
        [TestMethod]
        public void Truck_Res1_UnloadTest_wood()
        {
            Field stop = new Field(0, 0);
            List<Field> route = new List<Field>();
            List<Field> stops = new List<Field>();
            route.Add(stop);
            stops.Add(stop);
            stops.Add(stop);
            stop.Content = new Road(DirectionMask.UP | DirectionMask.DOWN);
            var a = stop.Content as Road;
            a.IsStop = true;

            FactoryStructure loadingbay = new FactoryStructure();
            loadingbay.ID = 0;
            loadingbay.SetType();
            stop.NeighbouringStructure = loadingbay;
            loadingbay.Output = 1;

            Vehicle vehicle = new Truck_Res1();
            vehicle.Route = route;
            vehicle.Stops = stops;
            vehicle.currField = 0;
            vehicle.LoadCargo();
            FactoryStructure unloadFactoryStructure = new FactoryStructure();
            CityStructure unloadCityStructure = new CityStructure();
            stop.NeighbouringStructure = unloadCityStructure;
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());

            stop.NeighbouringStructure = unloadFactoryStructure;
            unloadFactoryStructure.ID = 0;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            unloadFactoryStructure.ID = 1;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            unloadFactoryStructure.ID = 2;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            unloadFactoryStructure.ID = 4;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual(0, unloadFactoryStructure.Resources);
            unloadFactoryStructure.ID = 3;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
            Assert.AreEqual(1, unloadFactoryStructure.Resources);
        }
        [TestMethod]
        public void Truck_Res1_UnloadTest_ores()
        {
            Field stop = new Field(0, 0);
            List<Field> route = new List<Field>();
            List<Field> stops = new List<Field>();
            route.Add(stop);
            stops.Add(stop);
            stops.Add(stop);
            stop.Content = new Road(DirectionMask.UP | DirectionMask.DOWN);
            var a = stop.Content as Road;
            a.IsStop = true;

            FactoryStructure loadingbay = new FactoryStructure();
            loadingbay.ID = 1;
            loadingbay.SetType();
            stop.NeighbouringStructure = loadingbay;
            loadingbay.Output = 1;
            
            Vehicle vehicle = new Truck_Res1();
            vehicle.Route = route;
            vehicle.Stops = stops;
            vehicle.currField = 0;
            vehicle.LoadCargo();
            Assert.AreEqual("ores", vehicle.CargoType);
            FactoryStructure unloadFactoryStructure = new FactoryStructure();
            CityStructure unloadCityStructure = new CityStructure();
            stop.NeighbouringStructure = unloadCityStructure;
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());

            stop.NeighbouringStructure = unloadFactoryStructure;
            unloadFactoryStructure.ID = 0;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            unloadFactoryStructure.ID = 1;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            unloadFactoryStructure.ID = 3;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            unloadFactoryStructure.ID = 4;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual(0, unloadFactoryStructure.Resources);
            unloadFactoryStructure.ID = 2;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
            Assert.AreEqual(1, unloadFactoryStructure.Resources);
        }
        [TestMethod]
        public void Truck_Res2_UnloadTest_wood()
        {
            Field stop = new Field(0, 0);
            List<Field> route = new List<Field>();
            List<Field> stops = new List<Field>();
            route.Add(stop);
            stops.Add(stop);
            stops.Add(stop);
            stop.Content = new Road(DirectionMask.UP | DirectionMask.DOWN);
            var a = stop.Content as Road;
            a.IsStop = true;

            FactoryStructure loadingbay = new FactoryStructure();
            loadingbay.ID = 0;
            loadingbay.SetType();
            stop.NeighbouringStructure = loadingbay;
            loadingbay.Output = 1;

            Vehicle vehicle = new Truck_Res2();
            vehicle.Route = route;
            vehicle.Stops = stops;
            vehicle.currField = 0;
            vehicle.LoadCargo();
            FactoryStructure unloadFactoryStructure = new FactoryStructure();
            CityStructure unloadCityStructure = new CityStructure();
            stop.NeighbouringStructure = unloadCityStructure;
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());

            stop.NeighbouringStructure = unloadFactoryStructure;
            unloadFactoryStructure.ID = 0;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            unloadFactoryStructure.ID = 1;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            unloadFactoryStructure.ID = 2;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            unloadFactoryStructure.ID = 4;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual(0, unloadFactoryStructure.Resources);
            unloadFactoryStructure.ID = 3;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
            Assert.AreEqual(1, unloadFactoryStructure.Resources);
        }
        [TestMethod]
        public void Truck_Res2_UnloadTest_ores()
        {
            Field stop = new Field(0, 0);
            List<Field> route = new List<Field>();
            List<Field> stops = new List<Field>();
            route.Add(stop);
            stops.Add(stop);
            stops.Add(stop);
            stop.Content = new Road(DirectionMask.UP | DirectionMask.DOWN);
            var a = stop.Content as Road;
            a.IsStop = true;

            FactoryStructure loadingbay = new FactoryStructure();
            loadingbay.ID = 1;
            loadingbay.SetType();
            stop.NeighbouringStructure = loadingbay;
            loadingbay.Output = 1;

            Vehicle vehicle = new Truck_Res2();
            vehicle.Route = route;
            vehicle.Stops = stops;
            vehicle.currField = 0;
            vehicle.LoadCargo();
            Assert.AreEqual("ores", vehicle.CargoType);
            FactoryStructure unloadFactoryStructure = new FactoryStructure();
            CityStructure unloadCityStructure = new CityStructure();
            stop.NeighbouringStructure = unloadCityStructure;
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());

            stop.NeighbouringStructure = unloadFactoryStructure;
            unloadFactoryStructure.ID = 0;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            unloadFactoryStructure.ID = 1;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            unloadFactoryStructure.ID = 3;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            unloadFactoryStructure.ID = 4;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual(0, unloadFactoryStructure.Resources);
            unloadFactoryStructure.ID = 2;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
            Assert.AreEqual(1, unloadFactoryStructure.Resources);
        }
        [TestMethod]
        public void Truck_Prod1_UnloadTest_iron()
        {
            Field stop = new Field(0, 0);
            List<Field> route = new List<Field>();
            List<Field> stops = new List<Field>();
            route.Add(stop);
            stops.Add(stop);
            stops.Add(stop);
            stop.Content = new Road(DirectionMask.UP | DirectionMask.DOWN);
            var a = stop.Content as Road;
            a.IsStop = true;

            FactoryStructure loadingbay = new FactoryStructure();
            loadingbay.ID = 2;
            loadingbay.SetType();
            stop.NeighbouringStructure = loadingbay;
            loadingbay.Output = 1;

            Vehicle vehicle = new Truck_Prod1();
            vehicle.Route = route;
            vehicle.Stops = stops;
            vehicle.currField = 0;
            vehicle.LoadCargo();
            FactoryStructure unloadFactoryStructure = new FactoryStructure();
            CityStructure unloadCityStructure = new CityStructure();
            stop.NeighbouringStructure = unloadCityStructure;
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());

            stop.NeighbouringStructure = unloadFactoryStructure;
            unloadFactoryStructure.ID = 0;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            unloadFactoryStructure.ID = 1;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            unloadFactoryStructure.ID = 2;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            unloadFactoryStructure.ID = 3;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual(0, unloadFactoryStructure.Resources);
            unloadFactoryStructure.ID = 4;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
            Assert.AreEqual(1, unloadFactoryStructure.Resources);
        }
        [TestMethod]
        public void Truck_Prod2_UnloadTest_iron()
        {
            Field stop = new Field(0, 0);
            List<Field> route = new List<Field>();
            List<Field> stops = new List<Field>();
            route.Add(stop);
            stops.Add(stop);
            stops.Add(stop);
            stop.Content = new Road(DirectionMask.UP | DirectionMask.DOWN);
            var a = stop.Content as Road;
            a.IsStop = true;

            FactoryStructure loadingbay = new FactoryStructure();
            loadingbay.ID = 2;
            loadingbay.SetType();
            stop.NeighbouringStructure = loadingbay;
            loadingbay.Output = 1;

            Vehicle vehicle = new Truck_Prod2();
            vehicle.Route = route;
            vehicle.Stops = stops;
            vehicle.currField = 0;
            vehicle.LoadCargo();
            FactoryStructure unloadFactoryStructure = new FactoryStructure();
            CityStructure unloadCityStructure = new CityStructure();
            stop.NeighbouringStructure = unloadCityStructure;
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());

            stop.NeighbouringStructure = unloadFactoryStructure;
            unloadFactoryStructure.ID = 0;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            unloadFactoryStructure.ID = 1;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            unloadFactoryStructure.ID = 2;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            unloadFactoryStructure.ID = 3;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual(0, unloadFactoryStructure.Resources);
            unloadFactoryStructure.ID = 4;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
            Assert.AreEqual(1, unloadFactoryStructure.Resources);
        }
        [TestMethod]
        public void Truck_Prod1_UnloadTest_paper()
        {
            Field stop = new Field(0, 0);
            List<Field> route = new List<Field>();
            List<Field> stops = new List<Field>();
            route.Add(stop);
            stops.Add(stop);
            stops.Add(stop);
            stop.Content = new Road(DirectionMask.UP | DirectionMask.DOWN);
            var a = stop.Content as Road;
            a.IsStop = true;

            FactoryStructure loadingbay = new FactoryStructure();
            loadingbay.ID = 3;
            loadingbay.SetType();
            stop.NeighbouringStructure = loadingbay;
            loadingbay.Output = 1;

            Vehicle vehicle = new Truck_Prod1();
            vehicle.Route = route;
            vehicle.Stops = stops;
            vehicle.currField = 0;
            vehicle.LoadCargo();
            FactoryStructure unloadFactoryStructure = new FactoryStructure();
            

            stop.NeighbouringStructure = unloadFactoryStructure;
            unloadFactoryStructure.ID = 0;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            unloadFactoryStructure.ID = 1;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            unloadFactoryStructure.ID = 2;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            unloadFactoryStructure.ID = 3;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            unloadFactoryStructure.ID = 4;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual(0, unloadFactoryStructure.Resources);

            CityStructure unloadCityStructure = new CityStructure();
            stop.NeighbouringStructure = unloadCityStructure;
            vehicle.UnloadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
        }
        [TestMethod]
        public void Truck_Prod1_UnloadTest_steel()
        {
            Field stop = new Field(0, 0);
            List<Field> route = new List<Field>();
            List<Field> stops = new List<Field>();
            route.Add(stop);
            stops.Add(stop);
            stops.Add(stop);
            stop.Content = new Road(DirectionMask.UP | DirectionMask.DOWN);
            var a = stop.Content as Road;
            a.IsStop = true;

            FactoryStructure loadingbay = new FactoryStructure();
            loadingbay.ID = 4;
            loadingbay.SetType();
            stop.NeighbouringStructure = loadingbay;
            loadingbay.Output = 1;

            Vehicle vehicle = new Truck_Prod1();
            vehicle.Route = route;
            vehicle.Stops = stops;
            vehicle.currField = 0;
            vehicle.LoadCargo();
            FactoryStructure unloadFactoryStructure = new FactoryStructure();


            stop.NeighbouringStructure = unloadFactoryStructure;
            unloadFactoryStructure.ID = 0;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            unloadFactoryStructure.ID = 1;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            unloadFactoryStructure.ID = 2;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            unloadFactoryStructure.ID = 3;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            unloadFactoryStructure.ID = 4;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual(0, unloadFactoryStructure.Resources);

            CityStructure unloadCityStructure = new CityStructure();
            stop.NeighbouringStructure = unloadCityStructure;
            vehicle.UnloadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
        }
        [TestMethod]
        public void Truck_Prod2_UnloadTest_paper()
        {
            Field stop = new Field(0, 0);
            List<Field> route = new List<Field>();
            List<Field> stops = new List<Field>();
            route.Add(stop);
            stops.Add(stop);
            stops.Add(stop);
            stop.Content = new Road(DirectionMask.UP | DirectionMask.DOWN);
            var a = stop.Content as Road;
            a.IsStop = true;

            FactoryStructure loadingbay = new FactoryStructure();
            loadingbay.ID = 3;
            loadingbay.SetType();
            stop.NeighbouringStructure = loadingbay;
            loadingbay.Output = 1;

            Vehicle vehicle = new Truck_Prod2();
            vehicle.Route = route;
            vehicle.Stops = stops;
            vehicle.currField = 0;
            vehicle.LoadCargo();
            FactoryStructure unloadFactoryStructure = new FactoryStructure();


            stop.NeighbouringStructure = unloadFactoryStructure;
            unloadFactoryStructure.ID = 0;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            unloadFactoryStructure.ID = 1;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            unloadFactoryStructure.ID = 2;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            unloadFactoryStructure.ID = 3;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            unloadFactoryStructure.ID = 4;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual(0, unloadFactoryStructure.Resources);

            CityStructure unloadCityStructure = new CityStructure();
            stop.NeighbouringStructure = unloadCityStructure;
            vehicle.UnloadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
        }
        [TestMethod]
        public void Truck_Prod2_UnloadTest_steel()
        {
            Field stop = new Field(0, 0);
            List<Field> route = new List<Field>();
            List<Field> stops = new List<Field>();
            route.Add(stop);
            stops.Add(stop);
            stops.Add(stop);
            stop.Content = new Road(DirectionMask.UP | DirectionMask.DOWN);
            var a = stop.Content as Road;
            a.IsStop = true;

            FactoryStructure loadingbay = new FactoryStructure();
            loadingbay.ID = 4;
            loadingbay.SetType();
            stop.NeighbouringStructure = loadingbay;
            loadingbay.Output = 1;

            Vehicle vehicle = new Truck_Prod2();
            vehicle.Route = route;
            vehicle.Stops = stops;
            vehicle.currField = 0;
            vehicle.LoadCargo();
            FactoryStructure unloadFactoryStructure = new FactoryStructure();


            stop.NeighbouringStructure = unloadFactoryStructure;
            unloadFactoryStructure.ID = 0;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            unloadFactoryStructure.ID = 1;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            unloadFactoryStructure.ID = 2;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            unloadFactoryStructure.ID = 3;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            unloadFactoryStructure.ID = 4;
            unloadFactoryStructure.SetType();
            vehicle.UnloadCargo();
            Assert.AreEqual(1, vehicle.GetFillLevel());
            Assert.AreEqual(0, unloadFactoryStructure.Resources);

            CityStructure unloadCityStructure = new CityStructure();
            stop.NeighbouringStructure = unloadCityStructure;
            vehicle.UnloadCargo();
            Assert.AreEqual(0, vehicle.GetFillLevel());
        }
    }
}
