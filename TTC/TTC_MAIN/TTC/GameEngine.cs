using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using Timer = System.Timers.Timer;

namespace TTC
{
    public enum GameSpeed
    {
        Pause = 0,
        Normal = 1,
        Fast = 2,
        SuperFast = 4
    }

    public class GameEngine
    {
        public GameSpeed CurrentSpeed { get; private set; } = GameSpeed.Pause;
        private Timer _timer;
        private Stopwatch _stopwatch;
        private double _lastTickTime;
        private double _forestUpdateTimer = 0;
        private List<Field>? selectedStops;
        private Vehicle? selectedVehicle;

        public Map GameMap { get; private set; }
        public string BaseMapPath { get; private set; }
        public EconomyManager Economy { get; private set; }
        public double InGameHours { get; private set; } = 0.0;
        public Garage PlayerVehicles { get; private set; }

        public event EventHandler<double>? GameAdvanced;
        public event EventHandler<Field>? ForestGrew;
        public event EventHandler? RouteDone;

        public GameEngine(string filename)
        {
            BaseMapPath = filename;
            Economy = new EconomyManager(100000);
            Economy.OnBankrupt += HandleBankruptcy;
            Vehicle.RouteRequest += RouteRequest;
            Vehicle.CargoUnload += Vehicle_CargoUnload;

            GameMap = MapGenerator(filename)!;
            PlayerVehicles = new Garage();

            // ~60 FPS -> 16ms
            _stopwatch = new Stopwatch();
            _timer = new Timer(16);
            _timer.Elapsed += Timer_Tick;
        }

        public Map MapGenerator(string filename)
        {
            string[] lines;
            try
            {
                lines = System.IO.File.ReadAllLines(filename);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Hiba a térkép betöltésekor: {ex.Message}");
                throw new Exception($"Nem sikerült betölteni a pályát: {filename}");
            }

            if (lines.Length == 0)
                throw new Exception("A kiválasztott fájl üres!");

            int height = lines.Length;
            int width = lines[0].Split(';').Length;

            Map newMap = new Map();
            newMap.GenerateMap(width, height);

            // Dictionary a NagyVáros/Factory-knak
            Dictionary<int, Structure> structures = new();

            for (int y = 0; y < height; y++)
            {
                string[] cells = lines[y].Split(';');

                if (cells.Length != width)
                    throw new Exception($"Hiba a térképfájlban: a(z) {y}. sor cellaszáma nem egyezik!");

                for (int x = 0; x < width; x++)
                {
                    string cell = cells[x].Trim();

                    if (cell.Length < 2)
                        throw new Exception($"Hibás cella X:{x}, Y:{y}");

                    //van-e group ID-ja
                    int? groupId = null;

                    if (cell.Length > 2)
                    {
                        if (!int.TryParse(cell.Substring(2), out int id))
                            throw new Exception($"Hibás ID X:{x}, Y:{y}");

                        groupId = id;
                    }

                    // Magasság
                    if (!int.TryParse(cell[0].ToString(), out int baseHeight) || baseHeight < 1 || baseHeight > 8)
                        throw new Exception($"Érvénytelen magasság X:{x}, Y:{y}");

                    Field currentField = new Field(x, y, baseHeight);

                    // Típus
                    switch (cell[1])
                    {
                        case 'M':
                            break;

                        case 'R':
                            Road road = new Road();
                            currentField.Content = road;
                            break;

                        case 'C':
                            City city = new City();
                            currentField.Content = city;
                            break;

                        case 'F':
                            Factory factory = new Factory();                            
                            currentField.Content = factory;
                            break;

                        case 'T':
                            Forest forest = new Forest(new Random().Next(1, 5));
                            currentField.Content = forest;
                            break;

                        default:
                            System.Diagnostics.Debug.WriteLine($"Ismeretlen típus: '{cell[1]}' X:{x}, Y:{y}");
                            break;
                    }

                    //Fieldeknek megadni az ID-t
                    if(groupId != null)
                    {
                        int id = groupId.Value;

                        if (currentField.Content is Factory fact)
                        {
                            fact.ID = id;                            
                        }                        

                        if (!structures.ContainsKey(id))
                        {
                            Structure structure;

                            if (currentField.Content is City)
                            {
                                structure = new CityStructure { ID = id };
                            }
                            else if (currentField.Content is Factory)
                            {
                                structure = new FactoryStructure { ID = id };
                            }
                            else
                                continue;

                            structures[id] = structure;
                        }
                        structures[id].Tiles.Add(currentField);
                        currentField.Structure = structures[id];

                        if (currentField.Content is Road road && structures[id] is CityStructure)
                        {
                            road.IsCityRoad = true;
                        }
                    }
                    newMap.Fields[x, y] = currentField;
                }
            }

            //Mapnak megadja a városokat, gyárakat
            foreach (var structure in structures.Values)
            {
                if (!structure.IsValid())
                {
                    throw new Exception($"Érvénytelen struktúra ID: {structure.ID}");
                }
                if (structure is CityStructure city)
                {
                    newMap.Cities.Add(city);
                    city.SetCities();
                }
                else if (structure is FactoryStructure factory)
                {
                    newMap.Industries.Add(factory);
                    factory.SetMines();
                    factory.SetType();

                }
            }

            AssignFactoryType(newMap);
            AssignNeighbouringStructures(newMap);

            // slope számítás height alapján
            CalculateSlopes(newMap);

            UpdateRoadConnections(newMap);

            return newMap;
        }

        public void Cleanup()
        {
            Stop();
            if (_timer != null)
            {
                _timer.Stop();
                _timer.Dispose();
            }
            Vehicle.RouteRequest -= RouteRequest;
            Vehicle.CargoUnload -= Vehicle_CargoUnload;
        }

        private void AssignFactoryType(Map map)
        {
            int width = map.Fields.GetLength(0);
            int height = map.Fields.GetLength(1);
            

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    Field current = map.Fields[x, y];

                    if (current == null)
                        continue;

                    if (current.Content is null)
                        continue;

                    if (current.Content is Factory factor)
                    {
                        int typeF = factor.ID % 5;
                        factor.SetType(typeF);
                    }
                }
            }
        }
        private void AssignNeighbouringStructures(Map map)
        {
            int width = map.Fields.GetLength(0);
            int height = map.Fields.GetLength(1);


            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    Field current = map.Fields[x, y];
                    if (current == null)
                        continue;
                    if (current.Structure is not null)
                    {
                        current.NeighbouringStructure = current.Structure;
                    }
                    else
                    {
                        current.NeighbouringStructure = null;
                        if (map.GetNeighbor(current, Directions.UP) is Field f && f.Structure is not null)
                        {
                            current.NeighbouringStructure = f.Structure;
                        }
                        else if (map.GetNeighbor(current, Directions.DOWN) is Field f1 && f1.Structure is not null)
                        {
                            current.NeighbouringStructure = f1.Structure;
                        }
                        else if (map.GetNeighbor(current, Directions.LEFT) is Field f2 && f2.Structure is not null)
                        {
                            current.NeighbouringStructure = f2.Structure;
                        }
                        else if (map.GetNeighbor(current, Directions.RIGHT) is Field f3 && f3.Structure is not null)
                        {
                            current.NeighbouringStructure = f3.Structure;
                        }
                    }
                }
            }
        }
        private void CalculateSlopes(Map map)
        {
            int width = map.Fields.GetLength(0);
            int height = map.Fields.GetLength(1);

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    Field current = map.Fields[x, y];

                    if (current == null)
                        continue;

                    // reset
                    current.Direction = null;
                    current.Difference = null;

                    int bestDiff = 0;
                    Directions? bestDir = null;

                    // négy szomszéd vizsgálata
                    var neighbors = new (int nx, int ny, Directions dir)[]
                    {
                        (x, y - 1, Directions.UP),
                        (x, y + 1, Directions.DOWN),
                        (x - 1, y, Directions.LEFT),
                        (x + 1, y, Directions.RIGHT)
                    };

                    foreach (var (nx, ny, dir) in neighbors)
                    {
                        if (nx < 0 || ny < 0 || nx >= width || ny >= height)
                            continue;

                        Field neighbor = map.Fields[nx, ny];
                        int diff = neighbor.Height - current.Height;

                        // csak felfelé érdekes
                        if (diff > bestDiff && diff <= 2)
                        {
                            bestDiff = diff;
                            bestDir = dir;
                        }
                    }

                    if (bestDir.HasValue)
                    {
                        current.Direction = bestDir;
                        current.Difference = bestDiff;
                    }
                }
            }
        }

        // Út irányainak kiszámolása a DirectionMask-kal
        public void UpdateRoadConnections(Map map)
        {
            for (int x = 0; x < map.Fields.GetLength(0); x++)
            {
                for (int y = 0; y < map.Fields.GetLength(1); y++)
                {
                    Field currentField = map.Fields[x, y];

                    if (currentField != null && currentField.Content is Road currentRoad && !currentRoad.IsStop)
                    {
                        currentRoad.ResetConnections();

                        Field? up = map.GetField(x, y - 1);
                        Field? down = map.GetField(x, y + 1);
                        Field? left = map.GetField(x - 1, y);
                        Field? right = map.GetField(x + 1, y);

                        // Fel
                        if (IsValidRoadConnection(currentField, up, Directions.UP))
                            currentRoad.AddConnection(DirectionMask.UP);

                        // Le
                        if (IsValidRoadConnection(currentField, down, Directions.DOWN))
                            currentRoad.AddConnection(DirectionMask.DOWN);

                        // Bal
                        if (IsValidRoadConnection(currentField, left, Directions.LEFT))
                            currentRoad.AddConnection(DirectionMask.LEFT);

                        // Jobb
                        if (IsValidRoadConnection(currentField, right, Directions.RIGHT))
                            currentRoad.AddConnection(DirectionMask.RIGHT);
                    }
                }
            }
        }

        private bool IsValidRoadConnection(Field current, Field? neighbour, Directions dirToNeighbour)
        {
            if (neighbour == null) return false;

            /*if (neighbour.Content is City || neighbour.Content is Factory)
            {
                // csak a current mezőt nézzük
                return IsDirectionAllowed(current, dirToNeighbour);
            }*/

            if (neighbour.Content is not Road)
                return false;

            int heightDiff = neighbour.Height - current.Height;

            // =========================
            // AZONOS MAGASSÁG
            // =========================
            if (heightDiff == 0)
            {
                if (neighbour.Content is Road r && r.IsStop)
                {
                    return r.GetAvailableDirections().Contains(dirToNeighbour) || r.GetAvailableDirections().Contains(GetOppositeDirection(dirToNeighbour));
                }
                return IsDirectionAllowed(current, dirToNeighbour) &&
                       IsDirectionAllowed(neighbour, GetOppositeDirection(dirToNeighbour));
            }

            // =========================
            // LEJTŐ (diff = 1)
            // =========================
            if (Math.Abs(heightDiff) == 1)
            {
                return IsDirectionAllowed(current, dirToNeighbour) &&
                       IsDirectionAllowed(neighbour, GetOppositeDirection(dirToNeighbour));
            }

            return false;
        }

        private bool IsDirectionAllowed(Field field, Directions dir)
        {
            if (field.Direction == null)
                return true;
            
            return dir == field.Direction ||
                   dir == GetOppositeDirection(field.Direction.Value);
        }

        public static Directions GetOppositeDirection(Directions dir)
        {
            return dir switch
            {
                Directions.UP => Directions.DOWN,
                Directions.DOWN => Directions.UP,
                Directions.RIGHT => Directions.LEFT,
                Directions.LEFT => Directions.RIGHT,
                _ => dir
            };
        }

        public void BuildRoadAt(int x, int y)
        {
            Field? targetField = GameMap.GetField(x, y);

            if (targetField != null && (targetField.Difference < 2 || targetField.Difference is null))
            {
                if(targetField.Content == null)
                {
                    if(!TryPayCost(100)) return;
                }
                else if(targetField.Content is Forest)
                {
                    if (!TryPayCost(150)) return;
                }
                else if (targetField.Content != null)
                {
                    return;
                }

                targetField.Content = new Road();

                ForestGrew?.Invoke(this, targetField);

                RefreshRoadState(GameMap);
            }
        }

        public void DeleteRoadAt(int x, int y)
        {
            Field? targetField = GameMap.GetField(x, y);

            //Nem engedem ezeket törölni
            if(targetField?.Content == null || targetField?.Content is City || targetField?.Content is Factory)
            {
                return;
            }
            if(targetField?.Content is Road r11)
            {
                if (r11.IsCityRoad)
                {
                    return;
                }
            }
            
            
            bool removedVehicle = false;
            foreach (var v in PlayerVehicles.OwnedVehicles)
            {
                if (v is not null && v.Route is not null && v.Route.Count != 0 && v.X == x && v.Y == y)
                {
                    if (v.Route[v.currField].Content is Road road)
                    {
                        road.SetPassable(v.Heading, true);
                    }
                    removedVehicle = true;
                    v.Route = new List<Field>();
                    v.Stops = new List<Field>();
                    v.UpdateVehicle();
                    
                }
            }
            if (removedVehicle) return;
            //pénzbe kerül
            if (!TryPayCost(100))
                return;
            if (targetField?.Content is Road r && r.IsStop) {
                DeleteStopAt(x, y);
                return;
            }

            //Ha közlámpa van az adott mezőn
            if (GameMap.GetField(x, y)?.Content is Road r5 && r5.HasTrafficLight)
            { 
                DeleteTrafficLightAt(x, y);
                return;
            }

            //Ha city road, akkor nem csinálunk vele semmit
            if (targetField?.Content is Road r6 && r6.IsCityRoad)
                return;

            //Ha szomszéd mező megálló ÉS erre a mezőre mutat, akkor le kell azt a megállót törölni, különben út mutat egy üres mezőre
            if (x > 0 && GameMap.GetField(x-1,y)?.Content is Road r1 && r1.IsStop && r1.GetAvailableDirections().Contains(Directions.RIGHT)) DeleteStopAt(x - 1, y);
            if (y > 0 && GameMap.GetField(x, y-1)?.Content is Road r2 && r2.IsStop && r2.GetAvailableDirections().Contains(Directions.UP)) DeleteStopAt(x, y-1);
            if (x < GameMap.Fields.GetLength(0)-1 && GameMap.GetField(x + 1, y)?.Content is Road r3 && r3.IsStop && r3.GetAvailableDirections().Contains(Directions.LEFT)) DeleteStopAt(x + 1, y);
            if (y < GameMap.Fields.GetLength(1) - 1 && GameMap.GetField(x, y +1)?.Content is Road r4 && r4.IsStop && r4.GetAvailableDirections().Contains(Directions.DOWN)) DeleteStopAt(x, y + 1);

            
            if (targetField != null && targetField.Content is Road)
            {
                targetField.Content = null;

                RefreshRoadState(GameMap);
            }
        }
        

        
        public void NewRoute(Vehicle v)
        {
            selectedVehicle = v;
            selectedStops = new List<Field>();
        }
        public void RouteAt(int x, int y)
        {
            if (GameMap is null || GameMap.GetField(x, y) is null) return;
            if (GameMap.GetField(x,y).Content is Road r && r.IsStop)
            {
                if (selectedStops is not null && selectedStops.Count > 0 && GameMap.GetField(x, y) == selectedStops[selectedStops.Count - 1]) return;
                if (selectedStops.Count < 2)
                {
                    selectedStops.Add(GameMap.GetField(x, y));
                }
                else
                {
                    if (selectedStops[0] == GameMap.GetField(x, y))
                    {
                        Tuple<Directions, int> bestRoute = new Tuple<Directions, int>(Directions.UP, int.MaxValue);
                        foreach (var d in r.GetAvailableDirections())
                        {
                            var route = GameMap.FindRoute(selectedStops[0], selectedStops[1], d);
                            if (route != null && route.Count < bestRoute.Item2)
                            {
                                bestRoute = new Tuple<Directions, int>(d, route.Count);
                            }
                        }
                        selectedVehicle.Stops = new List<Field>();
                        selectedVehicle.Route = new List<Field>();
                        if (bestRoute.Item2 == int.MaxValue)
                        {
                            return;
                        }
                        selectedVehicle.SpawnAt(selectedStops, bestRoute.Item1, 0);
                        RouteDone?.Invoke(this, EventArgs.Empty);
                    }
                    else
                    {
                        selectedStops.Add(GameMap.GetField(x, y));
                    }
                }
            }
        }

        private void DeleteTrafficLightAt(int x, int y)
        {
            Field? targetField = GameMap.GetField(x, y);
            if (targetField?.Content is Road r10 && r10.HasTrafficLight)
            {
                r10.HasTrafficLight = false;
                r10.SetTrafficLight(null);
            }

        }

        public void BuildStopAt(int x, int y){
            Field? targetField = GameMap.GetField(x, y);

            if (targetField == null)
                return;

            var field = targetField?.Content;
            bool buildableNextTo = false;

            if (field is Road r6 && r6.IsCityRoad)
                return;
            if (field is Road r7 && r7.IsStop)
                return;
            if (field is City || field is Factory)
                return;
            if (field is Road r8 && targetField != null)
            {
                var neighbours = GameMap.GetNeighbours(targetField);

                foreach(var n in neighbours)
                {
                    if (n.Content is Road r && r.IsCityRoad)
                        buildableNextTo = true;
                    if (n.Content is City)
                        buildableNextTo = true;
                    if (n.Content is Factory)
                        buildableNextTo = true;
                }
            }
            if(field is Road r9 && buildableNextTo)
            {
                var directions = r9.GetAvailableDirections();
                if (directions.Count > 2)
                    return;
                else if (directions.Count < 2)
                    return;
                if(directions[0] != GetOppositeDirection(directions[1]))
                    return;
                r9.IsStop = true;
                if (!TryPayCost(100))
                    return;
            }            
        }
        public void DeleteStopAt(int x, int y)
        {
            Field? targetField = GameMap.GetField(x, y);
            if (targetField.Content is Road r && r.IsStop)
            {
                r.IsStop = false;
            }else{
                return;
            }
            foreach (var v in PlayerVehicles.OwnedVehicles)
            {
                if (v.Route.Count > v.currField && v.Route[v.currField] == targetField)
                {
                    v.Stops = new List<Field>();
                    v.Route = new List<Field>();
                }
                if (v.Stops.Contains(targetField))
                {
                    while (v.Stops.Contains(targetField))
                    {
                        int i = v.Stops.IndexOf(targetField);
                        if (v.NextStop >= i)
                        {
                            v.NextStop--;
                        }
                        v.Stops.Remove(targetField);
                        UpdateVehicleRoutes(v);
                    }
                    if (v.Stops.Count <= 1)
                    {
                        v.Stops = new List<Field>();
                        v.Route = new List<Field>();
                    }
                }
            }
        }
        private void UpdateVehicleRoutes() //meghívva ha: új út épül, út törlődik. Minden autót frissít
        {
            foreach(var v in PlayerVehicles.OwnedVehicles)
            {
                if (v.Stops.Count >= 2) UpdateVehicleRoutes(v);
            }
        }
        private void UpdateVehicleRoutes(Vehicle v) //Útvonal a következő megállóig.
        {
            if (v.NextStop == v.CurrStop)
            {
                v.NextStop++;
                if (v.NextStop >= v.Stops.Count) v.NextStop = 0;
            }
            List<Field>? newRoute = null;
            while (v.NextStop != v.CurrStop)
            {
                if (v.Route is not null && v.Route.Count != 0) newRoute = GameMap.FindRoute(v.Route[v.currField], v.Stops[v.NextStop], v.Heading);
                else newRoute = GameMap.FindRoute(v.Stops[v.CurrStop], v.Stops[v.NextStop], v.Heading);
                if (newRoute is null)
                {
                    v.NextStop++;
                    if (v.NextStop >= v.Stops.Count) v.NextStop = 0;
                }
                else
                {
                    break;
                }
            }
            if (newRoute == null || newRoute.Count == 0)
            {
                // Betöltéskor a v.Route még üres, ilyenkor a v.Stops[v.CurrStop] kiinduló mezőt kell vizsgálni
                Field currentFieldForRoute = (v.Route is not null && v.Route.Count > v.currField)
                    ? v.Route[v.currField]
                    : v.Stops[v.CurrStop];

                if (currentFieldForRoute.Content is Road r)
                {
                    var ds = r.GetAvailableDirections();
                    ds.Remove(v.Heading);
                    foreach (var d in ds)
                    {
                        if (v.NextStop == v.CurrStop)
                        {
                            v.NextStop++;
                            if (v.NextStop >= v.Stops.Count) v.NextStop = 0;
                        }
                        while (v.NextStop != v.CurrStop)
                        {
                            if (v.Route is not null && v.Route.Count != 0) newRoute = GameMap.FindRoute(v.Route[v.currField], v.Stops[v.NextStop], d);
                            else newRoute = GameMap.FindRoute(v.Stops[v.CurrStop], v.Stops[v.NextStop], d);
                            if (newRoute is null)
                            {
                                v.NextStop++;
                                if (v.NextStop >= v.Stops.Count) v.NextStop = 0;
                            }
                            else
                            {
                                break;
                            }
                        }
                        if (newRoute is not null && newRoute.Count > 0) break;
                    }
                }
            }
            if (newRoute is null || newRoute.Count == 0)
            {
                v.Route = new List<Field>();
                v.Stops = new List<Field>();
            }
            else
            {
                v.Route = newRoute;
            }
            v.currField = 0;
        }

        public void Start()
        {
            SetSpeed(1); // Normál sebesség start
        }

        public void Stop()
        {
            SetSpeed(0);
        }

        public void SetSpeed(int speedMultiplier)
        {
            CurrentSpeed = (GameSpeed)speedMultiplier;

            if (CurrentSpeed == GameSpeed.Pause)
            {
                _timer.Stop();
                _stopwatch.Stop();
            }
            else
            {
                if (!_timer.Enabled)
                {
                    _timer.Start();
                    _stopwatch.Start();
                    _lastTickTime = _stopwatch.Elapsed.TotalSeconds;
                }
            }

            // TODO event, h a UI-on is látszódjon, h melyik gomb aktív
        }

        public void Tick(double deltaTime)
        {
            // Városok és Ipar frissítése ITT EZT ÁT KELL ÍRNI, HOGY MŰKÖDJÖN AZ ÚJ STRUCTURE-REL
            //foreach(var city in GameMap.Cities) city.Update(deltaTime);

            //Minden TrafficLight változtatása
            foreach (var field in GameMap.Fields)
            {
                if (field?.Content is Road road)
                {
                    road.TrafficLight?.Update(deltaTime);
                }
            }

            // Járművek mozgatása
            foreach (var vehicle in PlayerVehicles.OwnedVehicles)
            {
                vehicle.Move(deltaTime);
            }

            //Factory változtatása
            foreach (var factory in GameMap.Industries)
            {
                if (factory == null)
                    continue;
                if (factory is FactoryStructure)
                {
                    factory.ChangeResource(deltaTime);
                }
            }

            //Cityk változtatása
            foreach (var city in GameMap.Cities)
            {
                if (city == null)
                    continue;
                if (city is CityStructure)
                {
                    city.ChangePassengers(deltaTime);
                }
            }


            // Economy (időszakos levonás) és jármű költségek
            Economy.Tick(deltaTime);
            PlayerVehicles.PayMaintenance(deltaTime, Economy);

            // 1 mp (1x sebességen) 10 játékbeli perc
            InGameHours += deltaTime * (10.0 / 60.0);
            if (InGameHours >= 24.0) InGameHours -= 24.0;

            _forestUpdateTimer += deltaTime * (10.0 / 60.0);         
            if (_forestUpdateTimer >= 6.0) // 6 játékbeli óránként
            {
                _forestUpdateTimer -= 6.0;
                UpdateForests();
            }

            GameAdvanced?.Invoke(this, deltaTime);
        }

        public void LoadTime(double loadedTime) { InGameHours = loadedTime; }

        private void UpdateForests()
        {
            Random rnd = new Random();
            List<Action> pendingChanges = new List<Action>();

            for (int x = 0; x < GameMap.Fields.GetLength(0); x++)
            {
                for (int y = 0; y < GameMap.Fields.GetLength(1); y++)
                {
                    Field field = GameMap.Fields[x, y];

                    if (field.Content is Forest forest)
                    {
                        // Növekedés
                        bool grew = forest.Grow(out bool wantsToSpread);

                        if (grew)
                        {
                            pendingChanges.Add(() => ForestGrew?.Invoke(this, field));
                        }

                        // Terjedés
                        if (wantsToSpread)
                        {
                            List<Field> emptyNeighbors = GetEmptyNeighbors(x, y);

                            if (emptyNeighbors.Count > 0)
                            {
                                Field target = emptyNeighbors[rnd.Next(emptyNeighbors.Count)];
                                pendingChanges.Add(() => {
                                    target.Content = new Forest(1);
                                    ForestGrew?.Invoke(this, target);
                                });
                            }
                        }
                    }
                    else if (field.Content == null)
                    {
                        // Random: Üres mezőn 2%, h megjelenik egy fa
                        if (rnd.NextDouble() < 0.02)
                        {
                            pendingChanges.Add(() => {
                                field.Content = new Forest(1);
                                ForestGrew?.Invoke(this, field);
                            });
                        }
                    }
                }
            }

            foreach (var change in pendingChanges) change();
        }

        private List<Field> GetEmptyNeighbors(int x, int y)
        {
            List<Field> empty = new();
            Field?[] neighbors = {
                GameMap.GetField(x, y - 1), GameMap.GetField(x, y + 1),
                GameMap.GetField(x - 1, y), GameMap.GetField(x + 1, y)
            };

            foreach (var n in neighbors)
            {
                if (n != null && n.Content == null) empty.Add(n);
            }
            return empty;
        }

        private void HandleBankruptcy()
        {
            Stop();

            // TODO: Game Over ablakot feldobnia a UI-nak
            System.Diagnostics.Debug.WriteLine("Csődbe mentél! A játék véget ért.");
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            double currentTime = _stopwatch.Elapsed.TotalSeconds;

            // valós eltelt idő az utolsó lefutás óta
            double rawDeltaTime = currentTime - _lastTickTime;
            _lastTickTime = currentTime;

            // sebeség
            double gameDeltaTime = rawDeltaTime * (int)CurrentSpeed;

            Tick(gameDeltaTime);
        }

        private bool TryPayCost(double cost)
        {
            if (!Economy.CanAfford(cost)) return false;
            Economy.DeductCost(cost); return true;
        }

        //TERRAFORMÁLÁS
        public void TerraformingUpAt(int x, int y)
        {
            var field = GameMap.GetField(x, y);
            if (field == null) return;

            if (field.Height >= 8) return;

            field.ChangeHeight(+1);

            var (changes, IsCity) = ResolveTerrain(field);

            if (IsCity)
            {
                field.ChangeHeight(-1);
                return;
            }

            double cost = CalculateTerraformCost(changes);

            if (!TryPayCost(cost+100))
            {
                field.ChangeHeight(-1);
                return;
            }

            ApplyChanges(changes);

            RefreshRoadState(GameMap);
        }
        public void TerraformingDownAt(int x, int y)
        {
            var field = GameMap.GetField(x, y);
            if (field == null) return;

            if (field.Height <= 1) return;

            field.ChangeHeight(-1);

            var (changes, IsCity) = ResolveTerrain(field);
            if (IsCity)
            {
                field.ChangeHeight(+1);
                return;
            }

            double cost = CalculateTerraformCost(changes);

            if (!TryPayCost(cost+100))
            {
                field.ChangeHeight(+1);
                return;
            }

            ApplyChanges(changes);

            RefreshRoadState(GameMap);
        }

        private (Dictionary<Field, int>, bool) ResolveTerrain(Field start)
        {
            Queue<Field> queue = new();
            HashSet<Field> visited = new();

            Dictionary<Field,int> changes = new();
            bool IsCity = false;

            queue.Enqueue(start);
            visited.Add(start);

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();

                foreach (var n in GetNeighbors(current))
                {
                    int currentHeight = current.Height;

                    if (n.Content is Factory || n.Content is City || (n.Content is Road road && road.IsCityRoad))
                        IsCity = true;

                    if (changes.ContainsKey(current))
                        currentHeight += changes[current];

                    int neighbourHeight = n.Height;

                    if (changes.ContainsKey(n))
                        neighbourHeight += changes[n];

                    int diff = currentHeight - neighbourHeight;

                    if (Math.Abs(diff) <= 2)
                        continue;

                    int delta;

                    if (diff > 2)
                        delta = diff - 2;
                    else
                        delta = diff + 2;

                    if (!changes.ContainsKey(n))
                        changes[n] = 0;

                    changes[n] += delta;

                    if(visited.Add(n))
                        queue.Enqueue(n);
                }
            }
            if (IsCity)
            {
                return (changes, IsCity);
            }

            foreach (var key in changes.Keys.ToList())
            {
                var field = key;
                int totalDelta = changes[key];

                int newHeight = field.Height + totalDelta;

                if (newHeight < 1)
                    changes[key] = 1 - field.Height;

                if (newHeight > 8)
                    changes[key] = 8 - field.Height;
            }

            return (changes,IsCity);
        }
        private double CalculateTerraformCost(Dictionary<Field, int> changes)
        {
            return changes.Sum(c => Math.Abs(c.Value) * 100);
        }
        private List<Field> GetNeighbors(Field field)
        {
            int x = field.X;
            int y = field.Y;
            List<Field> neigh = new();
            Field?[] neighbors = {
                GameMap.GetField(x, y - 1), GameMap.GetField(x, y + 1),
                GameMap.GetField(x - 1, y), GameMap.GetField(x + 1, y)
            };

            foreach (var n in neighbors)
            {
                if (n != null) neigh.Add(n);
            }
            return neigh;
        }
        private void ApplyChanges(Dictionary<Field, int> changes)
        {
            foreach (var kvp in changes)
            {
                kvp.Key.ChangeHeight(kvp.Value);
            }
        }

        private void RemoveInvalidRoads(Map map)
        {
            int width = map.Fields.GetLength(0);
            int height = map.Fields.GetLength(1);

            foreach(var field in map.Fields)
            {
                if (field?.Content is not Road road)
                    continue;

                if(field.Difference > 1)
                {
                    DeleteRoadAt(field.X, field.Y);
                }
            }
        }

        public TrafficLight? TrafficLightAt(int x, int y)
        {
            var field = GameMap.GetField(x, y);
            if (field?.Content is not Road road)
                return null;

            //városba nem lehet rakni
            if (road.IsCityRoad)
                return null;

            var directions = road.GetAvailableDirections();

            if (directions.Count < 3)
                return null;

            if (road.TrafficLight == null)
            {
                if (!TryPayCost(100))
                {
                    return null;
                }
                var light = new TrafficLight(directions);
                road.SetTrafficLight(light);
                road.HasTrafficLight = true;
                return null;
            }
            else
            {
                return road.TrafficLight;
            }
        }

        private void RefreshRoadState(Map map)
        {
            CalculateSlopes(map);
            RemoveInvalidRoads(map);
            UpdateRoadConnections(map);

            UpdateTrafficLights(map);
            UpdateVehicleRoutes();
        }

        private void RouteRequest(object? sender, EventArgs e)
        {
            if (sender is Vehicle v)
            {
                UpdateVehicleRoutes(v);
            }
            else
            {
                UpdateVehicleRoutes();
            }
            
        }
        private void UpdateTrafficLights(Map map)
        {
            foreach(var field in map.Fields)
            {
                if (field?.Content is not Road road)
                    continue;

                var directions = road.GetAvailableDirections();

                if (directions.Count < 3)
                {
                    road.SetTrafficLight(null);
                    continue;
                }

                if (road.TrafficLight != null)
                {
                    UpdateTrafficLightDirection(road, directions);
                }
            }
        }

        private void UpdateTrafficLightDirection(Road road, List<Directions> newDirs)
        {
            var light = road.TrafficLight!;

            if (light == null || lightDirectionsChanged(light, newDirs))
            {
                var newLight = new TrafficLight(newDirs);
                road.SetTrafficLight(newLight);
            }
        }
        private bool lightDirectionsChanged(TrafficLight light, List<Directions> newDirs)
        {
            var current = light.GetAllowedDirections();

            if (current.Count != newDirs.Count)
                return true;

            return !current.All(d => newDirs.Contains(d));
        }

        public void SellVehicle(Vehicle veh)
        {
            veh.Route = new List<Field>();
            veh.Stops = new List<Field>();
            if (veh is not null)
            {
                PlayerVehicles.OwnedVehicles.Remove(veh);
                string type = veh.GetType().Name;
                switch (type) {
                    case "Truck_Res1":
                        Economy.AddIncome(Garage.GetPriceForModel(VehicleModel.Truck_Res1)/2); break;
                    case "Truck_Res2":
                        Economy.AddIncome(Garage.GetPriceForModel(VehicleModel.Truck_Res2)/2); break;
                    case "Truck_Prod1":
                        Economy.AddIncome(Garage.GetPriceForModel(VehicleModel.Truck_Prod1)/2); break;
                    case "Truck_Prod2":
                        Economy.AddIncome(Garage.GetPriceForModel(VehicleModel.Truck_Prod2)/2); break;
                    case "Bus1":
                        Economy.AddIncome(Garage.GetPriceForModel(VehicleModel.Bus1)/2); break;
                    case "Bus2":
                        Economy.AddIncome(Garage.GetPriceForModel(VehicleModel.Bus2)/2); break;
                    default: break;


                }
            }
        }
        public void Vehicle_CargoUnload(object? sender, CargoUnloadEventArgs e)
        {
            int amount = (int)Math.Round(e.amount);
            switch (e.type)
            {
                case "": break;
                case "wood": Economy.AddIncome(amount * 2); break;
                case "ores": Economy.AddIncome(amount * 3); break;
                case "iron": Economy.AddIncome(amount * 5); break;
                case "steel": Economy.AddIncome(amount * 80); break;
                case "paper": Economy.AddIncome(amount * 30); break;
                case "people": Economy.AddIncome(amount * 8); break;
            }
        }
    }
}
