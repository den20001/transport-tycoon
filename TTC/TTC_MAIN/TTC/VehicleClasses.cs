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
        public Truck_Res1() : base(50, 100, 10, 3000)
        {

            vehiclePurchased?.Invoke(this, 5000);
        }
        public int LoadCargo(int amount, string type)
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
        public Truck_Res2() : base(60, 150, 15, 5000)
        {

            vehiclePurchased?.Invoke(this, 6500);
        }
        public int LoadCargo(int amount, string type)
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
        public Truck_Prod1() : base(45, 80, 8, 2700)
        {

            vehiclePurchased?.Invoke(this, 4000);
        }
        public int LoadCargo(int amount, string type)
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
        public Truck_Prod2() : base(50, 100, 20, 10000)
        {

            vehiclePurchased?.Invoke(this, 5500);
        }
        public int LoadCargo(int amount, string type)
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
        public Bus1() : base(20, 20, 15, 8000)
        {

            vehiclePurchased?.Invoke(this, 2500);
        }
        public int LoadCargo(int amount, string type)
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
        public Bus2() : base(12, 8, 50, 3000)
        {

            vehiclePurchased?.Invoke(this, 10000);
        }
        public int LoadCargo(int amount, string type)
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
