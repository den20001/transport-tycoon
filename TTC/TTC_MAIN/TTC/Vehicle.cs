using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using TTC.Persistence;

namespace TTC
{
    public abstract class Vehicle
    {
        public abstract void LoadCargo();
        public static event EventHandler? RouteRequest;
        public static event EventHandler<VehicleUpdateEventArgs>? VehicleUpdated;
        public static event EventHandler<CargoUnloadEventArgs>? CargoUnload;
        private bool searchingforroute = false;
        private bool moving = false;
        private double maintenanceTimer = 0.0f;

        public double GetFillLevel() => fillLevel;

        public int X
        {
            get
            {
                // Ha a lista üres, vagy az index túl nagy, ne fagyjon ki
                if (Route == null || Route.Count == 0 || currField < 0 || currField >= Route.Count)
                {
                    return 0;
                }
                return Route[currField].GetX();
            }
        }
        public int Y
        {
            get
            {
                if (Route == null || Route.Count == 0 || currField < 0 || currField >= Route.Count)
                {
                    return 0;
                }
                return Route[currField].GetY();
            }
        }

        public int currField { get; set; } //Route[currField] a jelenlegi mező
        protected double _fillLevel;
        protected double fillLevel
        {
            get
            {
                return _fillLevel;
            }
            set
            {
                if (value <= 0.01)
                {
                    CargoType = "";
                }
                _fillLevel = value;
            }
        }
        public readonly double Capacity;
        public readonly int MaintenanceCost;
        public readonly int MaintenanceInterval;

        public Tuple<int, int> XY => new Tuple<int, int>(X, Y);
        public string IsInService
        {
            get
            {
                if (Stops is null || Stops.Count == 0)
                {
                    return "[Inaktív]";
                }
                else
                {
                    switch (CargoType)
                    {
                        case "ores": return "[Aktív]: " + fillLevel.ToString() + " érc";
                        case "people": return "[Aktív]: " + fillLevel.ToString() + " ember";
                        case "wood": return "[Aktív]: " + fillLevel.ToString() + " fa";
                        case "paper": return "[Aktív]: " + fillLevel.ToString() + " papír";
                        case "iron": return "[Aktív]: " + fillLevel.ToString() + " vas";
                        case "steel": return "[Aktív]: " + fillLevel.ToString() + " acél";
                        case "": return "[Aktív]: üres"; 
                        default: return "[Aktív]: " + fillLevel.ToString() + " " + CargoType.ToString();
                    }
                    
                }
            }
        }
        public Directions Heading { private set; get; } //Merre van a következő mező. Például ha jobbra kanyarodik, akkor ez már jobbra mutat, de a LastHeading még nem.
        public Directions LastHeading { private set; get; } //Merre lépett legutóbb az autó, kanyarokban fontos
        //Arra is használatos, hogy a jármű csak előre indulhasson megállóból
        private bool stopped = true;
        protected double maxSpeed; //tickek elérni következő mezőt. Állítani kell lejtőn és megállókban
        private readonly double maxSpeed_ref; //tényleges végsebesség, segít visszaállítani emelkedők és megállók után
        public double currSpeed { get; protected set; } //eltöltött idő jelenlegi mezőn
        private bool loading = false;

        public string CargoType = "";

        //Útvonal információk
        public List<Field> Route { get; set; } = new List<Field>();
        public List<Field> Stops { get; set; } = new List<Field>();
        public int NextStop { get; set; } //index in Stops
        public int CurrStop { get; private set; }

        public Vehicle(double maxSpeed, int Capacity, int MaintenanceCost, int MaintenanceInterval)
        {
            this.maxSpeed = maxSpeed;
            maxSpeed_ref = maxSpeed;
            currSpeed = 0;
            this.Capacity = Capacity;
            this.MaintenanceCost = MaintenanceCost;
            this.MaintenanceInterval = MaintenanceInterval;
        }

        public void SpawnAt(List<Field> Stops, Directions heading, int stopCount = 0)
        {
            if (!searchingforroute) {
                searchingforroute = true;
                CurrStop = stopCount;
                NextStop = stopCount;
                this.Stops = Stops;
                LastHeading = heading;
                Heading = heading;
                RouteRequest?.Invoke(this, EventArgs.Empty);
                VehicleUpdated?.Invoke(this, new VehicleUpdateEventArgs(X, Y, Route is not null && Route.Count != 0));
                currSpeed = 0;
                searchingforroute = false;
                if (Route is not null && Route.Count > 0)
                {
                    var a = Route[currField].Content as Road;
                    a.SetPassable(Heading, false);
                    LoadCargo();//ha most raktuk le a járművet, akkor ez felrakodik
                    //ha megállóból indulna, akkor már felrakodtunk, nem csinál semmit a függvény mert nincs mit/hova rakodni
                }


            }
        }

        public virtual void Move(double deltatime)//minden tickben meghívódik
        {
            if (searchingforroute || moving) { currSpeed+= deltatime; return; }
            if (Route is null || Route.Count == 0 || Stops is null || Stops.Count < 2)
            {
                VehicleUpdated?.Invoke(this, new VehicleUpdateEventArgs(X, Y, Route is not null && Route.Count != 0));
                return;
            }
            currSpeed+=deltatime;
            maxSpeed = maxSpeed_ref; //autó alapesetben haladjon maxspeedref-el
            if (currField.Equals(Route.Count - 1))//Ha most érkezett az autó, akkor kérjünk útvonalat a következő megállóba.
            {
                if (!loading)
                {
                    loading = true;
                    CurrStop = NextStop;
                    stopped = true;
                    double amountUnloaded;
                    bool readyToLoad;
                    string unloadedCargo = CargoType;
                    (amountUnloaded, readyToLoad) = UnloadCargo();
                    if (amountUnloaded > 0.01) //nagyon kis mennyiségek esetén nincs kifizetés
                    {
                        CargoUnload?.Invoke(this, new CargoUnloadEventArgs(amountUnloaded, unloadedCargo));
                    }
                    if (readyToLoad) LoadCargo();
                    SpawnAt(Stops, Heading, NextStop);
                    loading = false;
                    return;
                }
            }
            if (currField == Route.Count - 1 || (currField == 0 && stopped)) //megállóba érkeztünk
            {
                maxSpeed = 5; //5 mp-t várjon megállóban a jármű
            }
            else if (Route[currField].Difference is not null)
            {
                maxSpeed = (int)(maxSpeed * 1.5f);//lejtőn 50%-ot lassul a jármü, de nem teszi ha már megállóban van
            }
            if (currSpeed < maxSpeed)
            {
                return;
            }
            if (currField >= Route.Count - 1) return;
            if (Route[currField].GetX() + 1 == Route[currField + 1].GetX() && Route[currField + 1].Content is Road rr)//ha jobbra lépünk rr útra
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
            else if (Route[currField].GetX() - 1 == Route[currField + 1].GetX() && Route[currField + 1].Content is Road rl)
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
            else if (Route[currField].GetY() - 1 == Route[currField + 1].GetY() && Route[currField + 1].Content is Road rd)
            {
                if (rd.GetAvailableDirections().Count == 2)
                {
                    if (rd.GetAvailableDirections()[0] == Directions.DOWN)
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
                    if (!rd.IsPassable(Directions.DOWN)) return;
                }
            }
            //------------------------------------------
            else if (Route[currField].GetY() + 1 == Route[currField + 1].GetY() && Route[currField + 1].Content is Road ru)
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
            if (Route[currField+1].Content is Road r_lights && r_lights.TrafficLight is TrafficLight light && light is not null)
            //ha lámpa van a következő mezőn
            {
                if (!light.CanPass(GameEngine.GetOppositeDirection(Heading)))
                {
                    return;
                }
            }
            stopped = false;
            currSpeed = 0;
            //Eddigre ha bármi miatt nem tudunk továbblépni, akkor visszatértünk, lehet lépni
            /* Lekezelendő esetek:
             * 1 - Kanyar
             * 2 - Kereszteződés
             * 3 - zsákutca
             * 4 - Egyenes út
             * 5 - új útvonalat kaptunk, ezért előző mező nem elérhető, de nem feltétlen megálló tehát nem biztos egyenes az út
             */

            //TODO: IsPassable beallitas
            //Route[currField+1] feltehető hogy létezik, út, és oldalszomszédos mező
            moving = true;
            int prevField = currField;
            if (Route[currField+1].Content is Road r && r.GetAvailableDirections().Count == 1) //zsákutca (3)
             {
                currField++;
                LastHeading = Heading;
                Heading = r.GetAvailableDirections()[0];
             }
             else if (Route[currField + 1].Content is Road r2 && r2.IsStop)//megálló vmiért nem működik a másik ágon
             {
                
                 currField++;
                 LastHeading = Heading;
                 List<Directions> temp = r2.GetAvailableDirections();
                 temp.Remove(GameEngine.GetOppositeDirection(Heading));
                 Heading = temp[0];
             }
             else //keresztezodes es elindulas, egyenes, kanyar
             {
                LastHeading = Heading;
                var tempLastHeading = Heading;
                currField++;
                if (Route[currField].X + 1 == Route[currField + 1].X) //Jobbra kell menni
                {
                    Heading = Directions.RIGHT;
                }
                else if (Route[currField].X - 1 == Route[currField + 1].X) //Balra kell menni
                {
                    Heading = Directions.LEFT;
                }
                else if (Route[currField].Y - 1 == Route[currField + 1].Y) //Fel kell menni
                {
                    Heading = Directions.UP;
                }
                else if (Route[currField].Y + 1 == Route[currField + 1].Y) //Le kell menni
                {
                    Heading = Directions.DOWN;
                }
                if (Route[currField - 1].Content is Road r3 && r3.GetAvailableDirections().Count == 1 && tempLastHeading != r3.GetAvailableDirections()[0])
                {
                    currField--; //ha zsákutcára frissül a mező amin az autó áll.
                }
            }
            if (prevField != currField)
            {
                var a = Route[prevField].Content as Road;
                var b = Route[currField].Content as Road;
                a.SetPassable(LastHeading, true);
                b.SetPassable(Heading, false);
            }
            VehicleUpdated?.Invoke(this, new VehicleUpdateEventArgs(X, Y, Route is not null && Route.Count != 0));
            moving = false;
        }

        public (double, bool) UnloadCargo() //két értéket ad vissza, mennyi terméket pakolt le, és készen áll-e rakodni
        {
            if (fillLevel == 0)
            {
                return (0, true);
            }
            var a = Route[currField].NeighbouringStructure;
            if (a is null)
            {
                return (0, false);
            }
            CityStructure? city = a as CityStructure;
            if (city is not null)
            {
                var t_p = fillLevel;
                if (CargoType == "people")
                {
                    city.PassengerArrive((int)fillLevel);
                    fillLevel = 0;
                    return (t_p, true);
                }
                if (CargoType == "steel" || CargoType == "paper")
                {
                    fillLevel = 0;
                    return (t_p, false);
                }
            }
            
            var af = a as FactoryStructure; FactoryType t;
            if (af is not null) t = af.Type;
            else return (0, false);
            if (t == FactoryType.Forestry || t == FactoryType.Mine) return (0, false);
            double temp = fillLevel;
            if (t == FactoryType.Steel && CargoType == "iron") {
                af.PutInput(fillLevel, FactoryType.Iron);
                fillLevel = 0;
                return (temp, true);
            }
            if (t == FactoryType.Iron && CargoType == "ores")
            {
                af.PutInput(fillLevel, FactoryType.Mine);
                fillLevel = 0;
                return (temp, true);
            }
            if (t == FactoryType.Paper && CargoType == "wood")
            {
                af.PutInput(fillLevel, FactoryType.Forestry);
                fillLevel = 0;
                return (temp, true);
            }
            if (t == FactoryType.Forestry && CargoType == "wood") return (0, true);
            if (t == FactoryType.Paper && CargoType == "paper") return (0, true);
            if (t == FactoryType.Mine && CargoType == "ores") return (0, true);
            if (t == FactoryType.Iron && CargoType == "iron") return (0, true);
            if (t == FactoryType.Steel && CargoType == "steel") return (0, true);
            return (0, false);
        }

        public void RestorePosition(List<Field> fullRoute, int fieldIndex, double progress, Directions heading, Directions lastHeading, int nextStop, int currStop)
        {
            this.Route = fullRoute;
            this.currField = fieldIndex;
            this.currSpeed = progress; // Ehhez a currSpeed protected-re vagy public-ra
            this.Heading = heading;
            this.LastHeading = lastHeading;
            this.NextStop = nextStop;
            this.CurrStop = currStop;

            UpdateVehicle();
        }

        public void LoadState(double fill, string cargoType)
        {
            fillLevel = fill;
            CargoType = cargoType;
        }
        public void UpdateVehicle()
        {
            VehicleUpdated?.Invoke(this, new VehicleUpdateEventArgs(X, Y, Route is not null && Route.Count != 0));
        }
        public void UpdateVehicle(bool v)
        {
            VehicleUpdated?.Invoke(this, new VehicleUpdateEventArgs(X, Y, v));
        }
        public void MoveToGarage()
        {
            currField = 0;
            Stops.Clear();
            Route.Clear();
            VehicleUpdated?.Invoke(this, new VehicleUpdateEventArgs(X, Y, false));
        }

        public double PayMaintenance(double deltaTime)
        {
            if (Route is null || Route.Count == 0)
            {
                return 0;
            }
            maintenanceTimer += deltaTime;
            if (maintenanceTimer >= MaintenanceInterval)
            {
                maintenanceTimer %= MaintenanceInterval;
                return MaintenanceCost;
            }
            return 0;
        }
        public double GetMaintenanceTimer()
        {
            return maintenanceTimer;
        }



        // Perzisztencia: Pontos állapot kimentése és betöltése
        public void ExportState(VehicleSaveData data)
        {
            data.ModelType = this.GetType().Name;
            data.CargoType = this.CargoType;
            data.FillLevel = this.fillLevel;

            data.Stops = this.Stops.Select(s => new Coordinate { X = s.X, Y = s.Y }).ToList();
            data.CurrStopIndex = this.CurrStop;
            data.NextStopIndex = this.NextStop;

            data.Route = this.Route.Select(r => new Coordinate { X = r.X, Y = r.Y }).ToList();
            data.CurrFieldIndex = this.currField;
            data.CurrSpeedProgress = this.currSpeed;
            data.Heading = this.Heading;
            data.LastHeading = this.LastHeading;
            data.Stopped = this.stopped;
            data.Loading = this.loading;
            data.MaintenanceTimer = this.maintenanceTimer;
        }

        public void ImportState(VehicleSaveData data, Map loadedMap)
        {
            this.CargoType = data.CargoType;
            this.fillLevel = data.FillLevel;

            this.Stops = data.Stops
                .Select(s => loadedMap.GetField(s.X, s.Y))
                .Where(f => f != null)
                .Select(f => f!)
                .ToList();

            this.CurrStop = data.CurrStopIndex;
            this.NextStop = data.NextStopIndex;

            this.Route = data.Route
                .Select(r => loadedMap.GetField(r.X, r.Y))
                .Where(f => f != null)
                .Select(f => f!)
                .ToList();

            this.currField = data.CurrFieldIndex;
            this.currSpeed = data.CurrSpeedProgress;
            this.Heading = data.Heading;
            this.LastHeading = data.LastHeading;
            this.stopped = data.Stopped;
            this.loading = data.Loading;
            this.maintenanceTimer = data.MaintenanceTimer;

            // Út foglaltságának beállítása, ha a kimentett jármű éppen az úton állt
            if (this.Route.Count > 0 && this.currField < this.Route.Count)
            {
                if (this.Route[this.currField].Content is Road currentRoad)
                {
                    currentRoad.SetPassable(this.Heading, false);
                }
            }

            UpdateVehicle();
        }
    }

    public class CargoUnloadEventArgs : EventArgs
    {
        public double amount;
        public string type;
        public CargoUnloadEventArgs(double amount, string type)
        {
            this.amount = amount;
            this.type = type;
        }
    }

    public class VehicleUpdateEventArgs : EventArgs
    {
        public int X { get; }
        public int Y { get; }
        public bool visibility { get; }
        public VehicleUpdateEventArgs(int x, int y, bool v)
        {
            X = x;
            Y = y;
            visibility = v;
        }
    }
}