using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TTC
{
    public class Truck_Res1 : Vehicle
    {
        public Truck_Res1() : base(1.0, 100, 10, 120) //maxSpeed, Capacity, MaintanenceCost, MaintanenceInterval
        {

        }
        public override void LoadCargo()
        {
            var a = Route[currField].NeighbouringStructure;
            if (a is null) return;
            if (a is CityStructure) return;
            if (a is FactoryStructure f)
            {
                if ((f.Type == FactoryType.Forestry && (CargoType == "wood" || CargoType == "")) || (f.Type == FactoryType.Mine && (CargoType == "ores" || CargoType == "")))
                {
                    double remcap = Capacity - fillLevel;
                    (var amountLoaded, _) = f.GetOutput(double.Min(remcap, f.Output));
                    fillLevel += amountLoaded;
                    if (CargoType == "" && fillLevel >= 0.01)
                    {
                        switch (f.Type)
                        {
                            case FactoryType.Forestry: CargoType = "wood"; break;
                            case FactoryType.Mine: CargoType = "ores"; break;
                        }
                    }
                }
            }
        }
    }
    public class Truck_Res2 : Vehicle
    {
        public Truck_Res2() : base(1.2, 150, 15, 120)//maxSpeed, Capacity, MaintanenceCost, MaintanenceInterval
        {

        }
        public override void LoadCargo()
        {
            var a = Route[currField].NeighbouringStructure;
            if (a is null) return;
            if (a is CityStructure) return;
            if (a is FactoryStructure f)
            {
                if ((f.Type == FactoryType.Forestry && (CargoType == "wood" || CargoType == "")) || (f.Type == FactoryType.Mine && (CargoType == "ores" || CargoType == "")))
                {
                    double remcap = Capacity - fillLevel;
                    (var amountLoaded, _) = f.GetOutput(double.Min(remcap, f.Output));
                    fillLevel += amountLoaded;
                    if (CargoType == "" && fillLevel >= 0.01)
                    {
                        switch (f.Type)
                        {
                            case FactoryType.Forestry: CargoType = "wood"; break;
                            case FactoryType.Mine: CargoType = "ores"; break;
                        }
                    }
                }
            }
        }
    }
    public class Truck_Prod1 : Vehicle
    {
        public Truck_Prod1() : base(0.9, 80, 8, 100)//maxSpeed, Capacity, MaintanenceCost, MaintanenceInterval
        {

        }
        public override void LoadCargo()
        {
            var a = Route[currField].NeighbouringStructure;
            if (a is null) return;
            if (a is CityStructure) return;
            if (a is FactoryStructure f)
            {
                if ((f.Type == FactoryType.Paper && (CargoType == "paper" || CargoType == "")) ||
                    (f.Type == FactoryType.Iron && (CargoType == "iron" || CargoType == "")) ||
                    (f.Type == FactoryType.Steel && (CargoType == "steel" || CargoType == "")))
                {
                    double remcap = Capacity - fillLevel;
                    (var amountLoaded, _) = f.GetOutput(double.Min(remcap, f.Output));
                    fillLevel += amountLoaded;
                    if (CargoType == "" && fillLevel > 0.01)
                    {
                        switch (f.Type)
                        {
                            case FactoryType.Iron: CargoType = "iron"; break;
                            case FactoryType.Paper: CargoType = "paper"; break;
                            case FactoryType.Steel: CargoType = "steel"; break;
                        }
                    }
                }
            }
        }
    }
    public class Truck_Prod2 : Vehicle
    {
        public Truck_Prod2() : base(1.0, 100, 20, 90)//maxSpeed, Capacity, MaintanenceCost, MaintanenceInterval
        {

        }
        public override void LoadCargo()
        {
            var a = Route[currField].NeighbouringStructure;
            if (a is null) return;
            if (a is CityStructure) return;
            if (a is FactoryStructure f)
            {
                if ((f.Type == FactoryType.Paper && (CargoType == "paper" || CargoType == "")) ||
                    (f.Type == FactoryType.Iron && (CargoType == "iron" || CargoType == "")) ||
                    (f.Type == FactoryType.Steel && (CargoType == "steel" || CargoType == "")))
                {
                    double remcap = Capacity - fillLevel;
                    (var amountLoaded, _) = f.GetOutput(double.Min(remcap, f.Output));
                    fillLevel += amountLoaded;
                    if (CargoType == "")
                    {
                        switch (f.Type)
                        {
                            case FactoryType.Iron: CargoType = "iron"; break;
                            case FactoryType.Paper: CargoType = "paper"; break;
                            case FactoryType.Steel: CargoType = "steel"; break;
                        }
                    }
                    if (CargoType == "" && fillLevel >= 0.01)
                    {
                        switch (f.Type)
                        {
                            case FactoryType.Iron: CargoType = "iron"; break;
                            case FactoryType.Paper: CargoType = "paper"; break;
                            case FactoryType.Steel: CargoType = "steel"; break;
                        }
                    }
                }
            }
        }
    }
    public class Bus1 : Vehicle
    {
        public Bus1() : base(0.45, 20, 15, 75)//maxSpeed, Capacity, MaintanenceCost, MaintanenceInterval
        {

        }
        public override void LoadCargo()
        {
            var a = Route[currField].NeighbouringStructure;
            if (a is FactoryStructure) return;
            if (a is CityStructure c)
            {
                var remCap = Capacity - fillLevel;
                var t = c.PassengerCount;
                c.PassengerLeaves(int.Min((int) remCap, c.PassengerCount));
                fillLevel = double.Min(Capacity, fillLevel + t);
                if (fillLevel > 0.01)
                {
                    CargoType = "people";
                }
                else
                {
                    CargoType = "";
                }
            }
        }
    }
    public class Bus2 : Vehicle
    {
        public Bus2() : base(0.67, 8, 50, 95)//maxSpeed, Capacity, MaintanenceCost, MaintanenceInterval
        {

        }
        public override void LoadCargo()
        {
            var a = Route[currField].NeighbouringStructure;
            if (a is FactoryStructure) return;
            if (a is CityStructure c)
            {
                var remCap = Capacity - fillLevel;
                var t = c.PassengerCount;
                c.PassengerLeaves(int.Min((int)remCap, c.PassengerCount));
                fillLevel = double.Min(Capacity, fillLevel + t);
                if (fillLevel > 0.01)
                {
                    CargoType = "people";
                }
                else
                {
                    CargoType = "";
                }
            }
        }
    }
}
