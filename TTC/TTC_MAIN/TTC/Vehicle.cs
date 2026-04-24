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
        public abstract int LoadCargo(int amount, string type);
        public static event EventHandler? RouteRequest;
        public int X {
            get
            {
                return Stops[currField].GetX();
            }
        }
        public int Y
        {
            get
            {
                return Stops[currField].GetY();
            }
        }
        private int timeTillMaintenance;

        public int currField { get; set; } //Stops[currField] a jelenlegi mező
        protected int fillLevel = 0;
        public readonly int Capacity;
        public readonly int MaintenanceCost;
        public readonly int MaintenanceInterval;

        public Tuple<int, int> XY => new Tuple<int, int>(X, Y);
        public int IsInService //Debug feature
        {
            get
            {
                return Route.Count;
            }
        }
        public Directions Heading { private set; get; } //Merre van a következő mező. Például ha jobbra kanyarodik, akkor ez már jobbra mutat, de a LastHeading még nem.
        public Directions LastHeading { private set; get; } //Merre lépett legutóbb az autó, kanyarokban fontos
        //Arra is használatos, hogy a jármű csak előre indulhasson megállóból
        public int PurchasePrice { get; protected set; }
        private bool stopped = true;
        protected int maxSpeed; //tickek elérni következő mezőt. Állítani kell lejtőn és megállókban
        private readonly int maxSpeed_ref; //tényleges végsebesség, segít visszaállítani emelkedők és megállók után
        private int currSpeed; //eltöltött idő jelenlegi mezőn

        public string CargoType = "";

        //Útvonal információk
        public List<Field> Route { get; set; } = new List<Field>();
        public List<Field> Stops { get; set; } = new List<Field>();
        public int NextStop { get; set; } //index in Stops
        public int CurrStop { get; private set; }

        public Vehicle(int maxSpeed, int Capacity, int MaintenanceCost, int MaintenanceInterval)
        {
            this.maxSpeed = maxSpeed;
            maxSpeed_ref = maxSpeed;
            currSpeed = 0;
            this.Capacity = Capacity;
            this.MaintenanceCost = MaintenanceCost;
            this.MaintenanceInterval = MaintenanceInterval;
        }

        public void SpawnAt(List<Field> Stops, Directions heading)
        {
            currField = 0;
            currSpeed = 0;
            CurrStop = 0;
            NextStop = 0;
            this.Stops = Stops;
            LastHeading = heading;
            Heading = heading;
            RouteRequest?.Invoke(this, EventArgs.Empty);
        }

        public virtual void Move()//minden tickben meghívódik
        {
            if (Route is null || Route.Count == 0 || Stops is null || Stops.Count < 2) return;
            maxSpeed = maxSpeed_ref; //autó alapesetben haladjon maxspeedref-el
            if (currField == Route.Count - 1 || (currField == 0 && stopped)) //megállóba érkeztünk
            {
                maxSpeed = 500; //500 ticket várjon megállóban a jármű. 1x sebességen kb 8 mp, lehet állítani
                if (currField == Route.Count - 1)//Ha most érkezett az autó, akkor kérjünk útvonalat a következő megállóba.
                {
                    stopped = true;
                    CurrStop = NextStop;
                    RouteRequest?.Invoke(this, EventArgs.Empty);
                }
            }
            else if (Stops[currField].Difference is not null)
            {
                maxSpeed = (int)(maxSpeed * 1.4f);//lejtőn 40%-ot lassul a jármü, de nem teszi ha már megállóban van
            }
            if (currSpeed < maxSpeed)
            {
                currSpeed++;
                return;
            }
            else
            {
                stopped = false;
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
             * 1 - Kanyar
             * 2 - Kereszteződés
             * 3 - zsákutca
             * 4 - Egyenes út
             * 5 - új útvonalat kaptunk, ezért előző mező nem elérhető, de nem feltétlen megálló tehát nem biztos egyenes az út
             */
             //Route[currField+1] feltehető hogy létezik, és oldalszomszédos mező

             if (Stops[currField+1].Content is Road r && r.GetAvailableDirections().Count == 1) //zsákutca (3)
             {
                currField++;
                LastHeading = Heading;
                Heading = r.GetAvailableDirections()[0];
             }
             else if (Stops[currField + 1].Content is Road r2 && r2.GetAvailableDirections().Count == 2)//Egyenes, Kanyar (1, 4)
             {
                currField++;
                LastHeading = Heading;
                List<Directions> temp = r2.GetAvailableDirections();
                temp.Remove(GameEngine.GetOppositeDirection(Heading));
                Heading = temp[0];
             }
             else //keresztezodes es elindulas
             {
                var tempLastHeading = Heading;
                if (Stops[currField].X + 1 == Stops[currField + 1].X) //Jobbra kell menni
                {
                    Heading = Directions.RIGHT;
                    currField++;
                }
                else if (Stops[currField].X - 1 == Stops[currField + 1].X) //Balra kell menni
                {
                    Heading = Directions.LEFT;
                    currField++;
                }
                else if (Stops[currField].Y + 1 == Stops[currField + 1].Y) //Fel kell menni
                {
                    Heading = Directions.UP;
                    currField++;
                }
                else if (Stops[currField].Y - 1 == Stops[currField + 1].Y) //Le kell menni
                {
                    Heading = Directions.DOWN;
                    currField++;
                }
                if (Heading == GameEngine.GetOppositeDirection(tempLastHeading))
                {
                    currField--; //ha zsákutcára frissül a mező amin az autó áll
                }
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
}