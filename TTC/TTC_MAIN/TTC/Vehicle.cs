using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace TTC
{
    public abstract class Vehicle
    {
        
        private int X;
        private int Y;
        public Tuple<int, int> XY
        {
            get
            {
                return new Tuple<int, int>(X, Y);
            }
        }
        public int Heading { private set; get; }
        protected Field logicPos;
        protected readonly int maxSpeed; //clock intervals to reach next field
        public int currSpeed { get; } //has to be HIGHER than maxSpeed
        public readonly int Capacity;
        protected int fillLevel = 0;
        public readonly int MaintenanceCost;
        public readonly int MaintenanceInterval;
        private int timeTillMaintenance;
        public string CargoType = "";
        private Route route;
        public bool IsVisible{
            get
            {
                return route != null && route.route is not null;
            }
        }
        private bool isStopped;
        public Vehicle(int maxSpeed, int Capacity, int MaintenanceCost, int MaintenanceInterval)
        {
            this.maxSpeed = maxSpeed;
            this.Capacity = Capacity;
            this.MaintenanceCost = MaintenanceCost;
            this.MaintenanceInterval = MaintenanceInterval;
        }
        public int UnloadCargo(string type)
        {
            if (type.Equals(CargoType))
            {
                fillLevel = 0;
                return fillLevel;
            }
            return 0;
        }
    }

    public class Truck_Products1 : Vehicle
    {
        public event EventHandler<int> vehiclePurchased;
        public Truck_Products1() : base(50, 100, 10, 3000) {
            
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
}