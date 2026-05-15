using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TTC;

namespace TTC_Test
{
    [TestClass]
    public class VehicleTests
    {
        [TestMethod]
        public void IsInServiceTest()
        {
            Bus1 v = new Bus1();
            v.CargoType = "";
            string a = v.IsInService;
            Assert.AreEqual("[Inaktív]", v.IsInService);
            List<Field> fields = new List<Field>();
            fields.Add(new Field(1, 1));
            fields.Add(new Field(1, 2));
            v.Stops = fields;
            v.Route = fields;

            v.CargoType = "";
            a = v.IsInService;
            Assert.AreEqual("[Aktív]: üres", v.IsInService);

            v.CargoType = "ores";
            a = v.IsInService;
            Assert.AreEqual("[Aktív]: 0 érc", v.IsInService);

            v.CargoType = "wood";
            a = v.IsInService;
            Assert.AreEqual("[Aktív]: 0 fa", v.IsInService);

            v.CargoType = "paper";
            a = v.IsInService;
            Assert.AreEqual("[Aktív]: 0 papír", v.IsInService);

            v.CargoType = "iron";
            a = v.IsInService;
            Assert.AreEqual("[Aktív]: 0 vas", v.IsInService);

            v.CargoType = "steel";
            a = v.IsInService;
            Assert.AreEqual("[Aktív]: 0 acél", v.IsInService);

            v.CargoType = "people";
            a = v.IsInService;
            Assert.AreEqual("[Aktív]: 0 ember", v.IsInService);

            v.CargoType = "blab";
            a = v.IsInService;
            Assert.AreEqual("[Aktív]: 0 blab", v.IsInService);
        }
        [TestMethod]
        public void VehicleUpdateEventArgsTest()
        {
            var v = new VehicleUpdateEventArgs(1, 2, false);
            Assert.AreEqual(1, v.X);
            Assert.AreEqual(2, v.Y);
            Assert.IsFalse(v.visibility);
        }
        [TestMethod]
        public void CargoUnloadEventArgsTest()
        {
            var v = new CargoUnloadEventArgs(1, "a");
            Assert.AreEqual(1, v.amount);
            Assert.AreEqual("a", v.type);
        }
        [TestMethod]
        public void MoveToGarageTest()
        {
            var v = new Bus1();
            List<Field> fields = new List<Field>();
            fields.Add(new Field(1, 1));
            fields.Add(new Field(1, 2));
            v.Stops = fields;
            v.Route = fields;
            v.currField = 1;

            bool a = false;
            Vehicle.VehicleUpdated += (_, _) => a = true;

            v.MoveToGarage();
            Assert.AreEqual(0, v.Stops.Count);
            Assert.AreEqual(0, v.Route.Count);
            Assert.AreEqual(0, v.currField);
            Assert.IsTrue(a);
        }
        [TestMethod]
        public void LoadStateTest()
        {
            var v = new Bus1();
            v.LoadState(5, "a");
            Assert.AreEqual(5, v.GetFillLevel());
            Assert.AreEqual("a", v.CargoType);
        }
        [TestMethod]
        public void VehicleUpdateTest()
        {
            var v = new Bus1();
            List<Field> fields = new List<Field>();
            fields.Add(new Field(2, 1));
            fields.Add(new Field(1, 2));
            v.Stops = fields;
            v.Route = fields;
            v.currField = 1;
            int x = 0;
            int y = 0;
            bool vis = false;

            Vehicle.VehicleUpdated += (_, e) =>
            {
                x = e.X; y = e.Y; vis = e.visibility;
            };
            v.UpdateVehicle();
            Assert.AreEqual(1, x);
            Assert.AreEqual(2, y);
            Assert.IsTrue(vis);
            v.currField = 0;
            v.UpdateVehicle(false);
            Assert.AreEqual(2, x);
            Assert.AreEqual(1, y);
            Assert.IsFalse(vis);
        }
        [TestMethod]
        public void RestorePositionTest()
        {
            var v = new Bus1();
            List<Field> fields = new List<Field>();
            fields.Add(new Field(2, 1));
            fields.Add(new Field(1, 2));
            v.Stops = fields;
            v.Route = fields;
            v.currField = 1;

            v.RestorePosition(fields, 0, 1, Directions.UP, Directions.DOWN, 2, 3);
            Assert.AreEqual(fields, v.Route);
            Assert.AreEqual(0, v.currField);
            Assert.AreEqual(1, v.currSpeed);
            Assert.AreEqual(Directions.UP, v.Heading);
            Assert.AreEqual(Directions.DOWN, v.LastHeading);
            Assert.AreEqual(2, v.NextStop);
            Assert.AreEqual(3, v.CurrStop);
        }
    }
}
