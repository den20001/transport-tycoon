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

        public int currField { get; protected set; } //Stops[currField] a jelenlegi mező
        protected int fillLevel = 0;

        public readonly int Capacity;
        public readonly int MaintenanceCost;
        public readonly int MaintenanceInterval;

        public Tuple<int, int> XY => new Tuple<int, int>(X, Y);

        public Directions Heading { private set; get; } //Merre van a következő mező. Például ha jobbra kanyarodik, akkor ez már jobbra mutat, de a VisualHeading még nem.
        //Arra is használatos, hogy a jármű csak előre indulhasson megállóból
        public int PurchasePrice { get; protected set; }

        protected int maxSpeed; //tickek elérni következő mezőt. Állítani kell lejtőn és megállókban
        private int currSpeed; //eltöltött idő jelenlegi mezőn

        public string CargoType = "";

        //Útvonal információk
        public List<Field> Route { get; set; } = new List<Field>();
        public List<Field> Stops { get; set; } = new List<Field>();
        public int NextStop { get; set; } //index in Stops

        public Vehicle(int maxSpeed, int Capacity, int MaintenanceCost, int MaintenanceInterval)
        {
            this.maxSpeed = maxSpeed;
            currSpeed = 0;
            this.Capacity = Capacity;
            this.MaintenanceCost = MaintenanceCost;
            this.MaintenanceInterval = MaintenanceInterval;
        }

        public void SpawnAt(List<Field> Stops, Directions heading)
        {
            currField = 0;
            currSpeed = 0;
            this.Stops = Stops;
            X = Stops[0].GetX();
            Y = Stops[0].GetY();
            Heading = heading;
        }

        public virtual void Move()//minden tickben meghívódik
        {
            if (currSpeed < maxSpeed)
            {
                currSpeed++;
                return;
            }
            if (Stops[currField].GetX() + 1 == Stops[currField + 1].GetX() && Stops[currField + 1].Content is Road rr)//ha jobbra lépünk rr útra
            {
                if (rr.GetAvailableDirections().Count == 2)//és ez az út kétirányú
                {
                    if (rr.GetAvailableDirections()[0] == Directions.LEFT)//ha az első tag BAL
                    {
                        if (!rr.IsPassable(rr.GetAvailableDirections()[1])) return; //akkor a másik irányba nézzük meg járható-e az út
                    }
                    else
                    {
                        if (!rr.IsPassable(rr.GetAvailableDirections()[0])) return; //különben balra járható-e az út
                    }
                }
                else //ha kereszteződés/zsákutca, az irány nem számít
                {
                    if (!rr.IsPassable(Directions.UP)) return; //különben balra járható-e az út
                }
            }
            //------------------------------------------
            else if (Stops[currField].GetX() - 1 == Stops[currField + 1].GetX() && Stops[currField + 1].Content is Road rl)
            {
                if (rl.GetAvailableDirections().Count == 2)
                {
                    if (rl.GetAvailableDirections()[0] == Directions.RIGHT)
                    {
                        if (!rl.IsPassable(rl.GetAvailableDirections()[1])) return;
                    }
                    else
                    {
                        if (!rl.IsPassable(rl.GetAvailableDirections()[0])) return;
                    }
                }
                else //ha kereszteződés/zsákutca, az irány nem számít
                {
                    if (!rl.IsPassable(Directions.UP)) return;
                }
            }
            //------------------------------------------
            else if (Stops[currField].GetY() - 1 == Stops[currField + 1].GetY() && Stops[currField + 1].Content is Road rd)
            {
                if (rd.GetAvailableDirections().Count == 2)
                {
                    if (rd.GetAvailableDirections()[0] == Directions.UP)
                    {
                        if (!rd.IsPassable(rd.GetAvailableDirections()[1])) return;
                    }
                    else
                    {
                        if (!rd.IsPassable(rd.GetAvailableDirections()[0])) return;
                    }
                }
                else //ha kereszteződés/zsákutca, az irány nem számít
                {
                    if (!rd.IsPassable(Directions.UP)) return;
                }
            }
            //------------------------------------------
            else if (Stops[currField].GetY() + 1 == Stops[currField + 1].GetY() && Stops[currField + 1].Content is Road ru)
            {
                if (ru.GetAvailableDirections().Count == 2)
                {
                    if (ru.GetAvailableDirections()[0] == Directions.UP)
                    {
                        if (!ru.IsPassable(ru.GetAvailableDirections()[1])) return;
                    }
                    else
                    {
                        if (!ru.IsPassable(ru.GetAvailableDirections()[0])) return;
                    }
                }
                else //ha kereszteződés/zsákutca, az irány nem számít
                {
                    if (!ru.IsPassable(Directions.UP)) return;
                }
            }
            //Eddigre ha bármi miatt nem tudunk továbblépni, akkor visszatértünk, lehet lépni
            /* Lekezelendő esetek:
             * - Kanyar
             * - Kereszteződés (ugyanaz mint a kanyar?)
             * - Megálló
             * - Egyenes út
             * - Lejtő
             * - Megálló + Lejtő
             */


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