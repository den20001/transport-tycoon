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
        
        public int X { get; protected set; }
        public int Y { get; protected set; }
        private int timeTillMaintenance;

        public Field logicPos { get; protected set; }
        protected int fillLevel = 0;

        public readonly int Capacity;
        public readonly int MaintenanceCost;
        public readonly int MaintenanceInterval;

        public Tuple<int, int> XY => new Tuple<int, int>(X, Y);

        public Directions LogicHeading { private set; get; } //Merre van a következő mező. Például ha jobbra kanyarodik, akkor ez már jobbra mutat, de a VisualHeading még nem.
        //Arra is használatos, hogy a jármű csak előre indulhasson megállóból
        public int VisualHeading { private set; get; } //Merre néz a jármű viewban. Ha ez eltér a LogicHeadingtől (0 = fel, 90 = jobbra...), akkor ahogy a jármű halad a mezőn folyamatosan változnia kell
        public int PurchasePrice { get; protected set; }

        public double VisualX { get; protected set; }
        public double VisualY { get; protected set; }
        protected Field? targetField;


        protected readonly int maxSpeed; //clock intervals to reach next field
        public int CurrSpeed { get; protected set; } //has to be HIGHER than maxSpeed

        public string CargoType = "";

        private bool isStopped;

        //Útvonal információk
        public List<Field> Route { get; set; } = new List<Field>();
        public List<Field> Stops { get; set; } = new List<Field>();
        public int NextStop { get; set; } //index in Stops

        public Vehicle(int maxSpeed, int Capacity, int MaintenanceCost, int MaintenanceInterval)
        {
            this.maxSpeed = maxSpeed;
            CurrSpeed = maxSpeed;
            this.Capacity = Capacity;
            this.MaintenanceCost = MaintenanceCost;
            this.MaintenanceInterval = MaintenanceInterval;
        }

        public void SpawnAt(Field startField)
        {
            logicPos = startField;
            X = startField.GetX();
            Y = startField.GetY();
            VisualX = X;
            VisualY = Y;

            isStopped = false;
        }

        public virtual void Move(double deltaTime)
        {
            // Ha a jármű áll, nincs útvonala, vagy nincs célmezője
            if (isStopped || targetField == null) return;

            // Mennyit haladhat előre ebben a tickben
            double moveDistance = CurrSpeed * deltaTime;

            // Távolság a jelenlegi vizuális pozíció és a célmező között
            double dx = targetField.GetX() - VisualX;
            double dy = targetField.GetY() - VisualY;
            double distanceToTarget = Math.Sqrt((dx * dx) + (dy * dy)); // Pitagorasz-tétel

            // Ezzel a lépéssel elérjük-e a mezőt
            if (distanceToTarget <= moveDistance)
            {
                // Pontosan a koordinátákra igazítás
                VisualX = targetField.GetX();
                VisualY = targetField.GetY();
                X = targetField.GetX();
                Y = targetField.GetY();
                logicPos = targetField;

                // TODO: következő lépés a Route-tól
            }
            else
            {
                // Mozgás arányosítása és hozzáadása a vizuális pozícióhoz
                double ratio = moveDistance / distanceToTarget;
                VisualX += dx * ratio;
                VisualY += dy * ratio;
            }
        }

        public int UnloadCargo(string type)
        {
            if (type.Equals(CargoType))
            {
                int unloaded = fillLevel;
                fillLevel = 0;
                return unloaded;
            }
            return 0;
        }
    }

    public class Truck_Products1 : Vehicle
    {
        public Truck_Products1() : base(50, 100, 10, 3000) {
            
            PurchasePrice = 5000;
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