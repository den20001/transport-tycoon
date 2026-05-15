using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TTC;

namespace TTC_Test
{
    [TestClass]
    public class StructureTest
    {
        [TestMethod]
        public void CityCreate_Test()
        {
            List<Field> Tiles = new();
            Tiles.Add(new Field(1, 1));
            Tiles.Add(new Field(1, 2));
            Tiles.Add(new Field(2, 1));
            Tiles.Add(new Field(3, 1));
            Tiles.Add(new Field(1, 3));
            Tiles.Add(new Field(2, 2));
            Tiles.Add(new Field(2, 3));
            Tiles.Add(new Field(3, 2));
            Tiles.Add(new Field(3, 3));

            CityStructure city = new CityStructure();
            city.Tiles = Tiles;

            Assert.IsTrue(city.IsValid());
        }

        [TestMethod]
        public void CityPassengerArriveAndLeave_Test()
        {
            CityStructure city = new CityStructure();

            city.Population = 100;
            city.PassengerArrive(100);

            Assert.IsTrue(city.Population == 200);

            city.PassengerCount = 100;

            Assert.IsTrue(city.PassengerLeaves(50) == 50);
        }

        [TestMethod]
        public void CityChangePassengers_Test()
        {
            CityStructure city = new CityStructure();
            city.ID = 11;

            city.Population = 100;
            city.ChangePassengers(0.9);

            Assert.IsTrue(city.PassengerCount == 0);

            city.ChangePassengers(0.6);
            int number = 30;
            int counter = 100 + (int)((((city.ID % 3) + 1) * Math.Sin(number)) * 30);
            int passengers = (int)(counter * 0.002);
            counter -= passengers;

            Assert.IsTrue(city.Population == counter);
            Assert.IsTrue(city.PassengerCount == passengers);
        }        

        [TestMethod]
        public void FactoryCreateType_Test()
        {
            List<Field> Tiles = new();
            Tiles.Add(new Field(1, 1));
            Tiles.Add(new Field(1, 2));
            Tiles.Add(new Field(2, 1));
            Tiles.Add(new Field(2, 2));

            FactoryStructure fact = new FactoryStructure();
            fact.Tiles = Tiles;

            Assert.IsTrue(fact.IsValid());

            fact.ID = 0;
            fact.SetType();
            Assert.IsTrue(fact.Type == FactoryType.Forestry);
            fact.SetMines();
            Assert.IsTrue(10000 * ((fact.ID % 3) + 1) == fact.Resources);

            fact.ID = 1;
            fact.SetType();
            Assert.IsTrue(fact.Type == FactoryType.Mine);

            fact.ID = 2;
            fact.SetType();
            Assert.IsTrue(fact.Type == FactoryType.Iron);

            fact.ID = 3;
            fact.SetType();
            Assert.IsTrue(fact.Type == FactoryType.Paper);

            fact.ID = 4;
            fact.SetType();
            Assert.IsTrue(fact.Type == FactoryType.Steel);

            // Forestry, Mine, Iron, Paper, Steel
        }

        [TestMethod]
        public void FactoryChangeResourcesInMine_Test()
        {
            FactoryStructure fact = new FactoryStructure();
            fact.ID = 0;            

            fact.SetMines();
            Assert.IsTrue(fact.Resources > 0);

            fact.ChangeResource(0.6);
            Assert.IsTrue(fact.Output == 0);

            fact.ChangeResource(0.6);
            Assert.IsTrue(fact.Output > 0);
        }

        [TestMethod]
        public void FactoryNotMine_Test()
        {
            FactoryStructure fact = new FactoryStructure();
            fact.ID = 3;
            fact.SetType();

            fact.SetMines();
            Assert.IsTrue(fact.Resources == 0);

            fact.PutInput(100, FactoryType.Forestry);
            Assert.IsTrue(fact.Resources == 100);

            fact.ChangeResource(1.1);
            fact.ChangeResource(1.1);
            fact.ChangeResource(1.1);
            fact.ChangeResource(1.1);
            Assert.IsTrue(fact.Output > 0);

            fact.GetOutput(fact.Output);
            Assert.IsTrue(fact.Output == 0);
        }
    }
}
