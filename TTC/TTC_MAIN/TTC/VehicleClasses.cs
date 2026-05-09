using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TTC
{
    public class Truck_Res1 : Vehicle
    {
        public event EventHandler<int> vehiclePurchased;
        public Truck_Res1() : base(1.0, 100, 10, 120) //maxSpeed, Capacity, MaintanenceCost, MaintanenceInterval
        {

        }
        public override int LoadCargo(int amount, string type)
        {
            if (this.fillLevel != 0 && !type.Equals(CargoType))
            {
                return 0;
            }
            if (type == "wood")
            {
                CargoType = "wood";
            }
            else if (type == "ore")
            {
                CargoType = "ore";
            }
            else
            {
                CargoType = "";
                return 0;
            }
            int maxfill = Capacity - fillLevel;
            if (maxfill > amount)
            {
                return amount;
            }
            else return maxfill;
        }
    }
    public class Truck_Res2 : Vehicle
    {
        public event EventHandler<int> vehiclePurchased;
        public Truck_Res2() : base(1.2, 150, 15, 120)//maxSpeed, Capacity, MaintanenceCost, MaintanenceInterval
        {

        }
        public override int LoadCargo(int amount, string type)
        {
            if (this.fillLevel != 0 && !type.Equals(CargoType))
            {
                return 0;
            }
            if (type == "wood")
            {
                CargoType = "wood";
            }
            else if (type == "ore")
            {
                CargoType = "ore";
            }
            else
            {
                CargoType = "";
                return 0;
            }
            int maxfill = Capacity - fillLevel;
            if (maxfill > amount)
            {
                return amount;
            }
            else return maxfill;
        }
    }
    public class Truck_Prod1 : Vehicle
    {
        public event EventHandler<int> vehiclePurchased;
        public Truck_Prod1() : base(0.9, 80, 8, 100)//maxSpeed, Capacity, MaintanenceCost, MaintanenceInterval
        {

        }
        public override int LoadCargo(int amount, string type)
        {
            if (this.fillLevel != 0 && !type.Equals(CargoType))
            {
                return 0;
            }
            if (type == "paper" || type == "iron" || type == "steel")
            {
                CargoType = type;
            }
            else
            {
                CargoType = "";
                return 0;
            }
            int maxfill = Capacity - fillLevel;
            if (maxfill > amount)
            {
                return amount;
            }
            else return maxfill;
        }
    }
    public class Truck_Prod2 : Vehicle
    {
        public event EventHandler<int> vehiclePurchased;
        public Truck_Prod2() : base(1.0, 100, 20, 90)//maxSpeed, Capacity, MaintanenceCost, MaintanenceInterval
        {

        }
        public override int LoadCargo(int amount, string type)
        {
            if (this.fillLevel != 0 && !type.Equals(CargoType))
            {
                return 0;
            }
            if(type == "paper" || type == "iron" || type == "steel")
            {
                CargoType = type;
            }
            else
            {
                CargoType = "";
                return 0;
            }
            int maxfill = Capacity - fillLevel;
            if (maxfill > amount)
            {
                return amount;
            }
            else return maxfill;
        }
    }
    public class Bus1 : Vehicle
    {
        public event EventHandler<int> vehiclePurchased;
        public Bus1() : base(0.45, 20, 15, 75)//maxSpeed, Capacity, MaintanenceCost, MaintanenceInterval
        {

        }
        public override int LoadCargo(int amount, string type)
        {
            if (this.fillLevel != 0 && !type.Equals(CargoType))
            {
                return 0;
            }
            if (type == "people")
            {
                CargoType = type;
            }
            else
            {
                CargoType = "";
                return 0;
            }
            int maxfill = Capacity - fillLevel;
            if (maxfill > amount)
            {
                return amount;
            }
            else return maxfill;
        }
    }
    public class Bus2 : Vehicle
    {
        public event EventHandler<int> vehiclePurchased;
        public Bus2() : base(0.67, 8, 50, 95)//maxSpeed, Capacity, MaintanenceCost, MaintanenceInterval
        {

        }
        public override int LoadCargo(int amount, string type)
        {
            if (this.fillLevel != 0 && !type.Equals(CargoType))
            {
                return 0;
            }
            if (type == "people")
            {
                CargoType = type;
            }
            else
            {
                CargoType = "";
                return 0;
            }
            int maxfill = Capacity - fillLevel;
            if (maxfill > amount)
            {
                return amount;
            }
            else return maxfill;
        }
    }
}
