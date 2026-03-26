using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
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
        public Map GameMap { get; private set; }
        public List<Vehicle> Vehicles { get; private set; }
        public EconomyManager Economy { get; private set; }

        public GameSpeed CurrentSpeed { get; private set; } = GameSpeed.Pause;
        private Timer _timer;
        private Stopwatch _stopwatch;
        private double _lastTickTime;
        public double InGameHours { get; private set; } = 0.0;

        public event EventHandler<double>? GameAdvanced;
        

        public GameEngine(string filename)
        {
            Economy = new EconomyManager(100000);
            Economy.OnBankrupt += HandleBankruptcy;

            GameMap = MapGenerator(filename)!;
            Vehicles = new List<Vehicle>();

            // ~60 FPS -> 16ms
            _stopwatch = new Stopwatch();
            _timer = new Timer(16);
            _timer.Elapsed += Timer_Tick;
        }

        private Map MapGenerator(string filename)
        {
            string[] lines;
            try
            {
                lines = System.IO.File.ReadAllLines(filename);
            }
            catch (Exception ex)
            {
                // TODO: Ezt a UI rétegben majd elkapni és kiírni a játékosnak.
                System.Diagnostics.Debug.WriteLine($"Hiba a térkép betöltésekor: {ex.Message}");
                throw new Exception($"Nem sikerült betölteni a pályát: {filename}");
            }

            if (lines.Length == 0)
                throw new Exception("A kiválasztott fájl üres!");

            int height = lines.Length;
            int width = lines[0].Length;

            Map newMap = new Map();
            newMap.GenerateMap(width, height);

            for (int y = 0; y < height; y++)
            {
                string currentRow = lines[y];

                if (currentRow.Length != width)
                    throw new Exception($"Hiba a térképfájlban: A(z) {y}. sor hossza nem egyezik meg az első sorral!");

                for (int x = 0; x < width; x++)
                {
                    char cellType = currentRow[x];

                    Field currentField = new Field(x, y);

                    switch (cellType)
                    {
                        case '.':
                            // Üres mező, content marad null.
                            break;

                        case 'R':
                            // Út
                            Road road = new Road();
                            currentField.Content = road;
                            // Itt később be lehet kötni a DirectionMask generálást is (?)
                            break;

                        case 'C':
                            // Város
                            City city = new City();
                            currentField.Content = city;
                            newMap.Cities.Add(city);
                            break;

                        case 'F':
                            // Gyár
                            Factory factory = new Factory();
                            currentField.Content = factory;
                            newMap.Industries.Add(factory);
                            break;

                        default:
                            System.Diagnostics.Debug.WriteLine($"Figyelmeztetés: Ismeretlen karakter a térképen: '{cellType}' az X:{x}, Y:{y} pozíción.");
                            break;
                    }

                    newMap.Fields[x, y] = currentField;
                }
            }

            UpdateRoadConnections(newMap);

            return newMap;
        }

        // Út irányainak kiszámolása a DirectionMask-kal
        public void UpdateRoadConnections(Map map)
        {
            for (int x = 0; x < map.Fields.GetLength(0); x++)
            {
                for (int y = 0; y < map.Fields.GetLength(1); y++)
                {
                    Field currentField = map.Fields[x, y];

                    if (currentField != null && currentField.Content is Road currentRoad)
                    {
                        currentRoad.ResetConnections();

                        Field? up = map.GetField(x, y - 1);
                        Field? down = map.GetField(x, y + 1);
                        Field? left = map.GetField(x - 1, y);
                        Field? right = map.GetField(x + 1, y);

                        // Fel
                        if (up != null && (up.Content is Road || up.Content is City))
                            currentRoad.AddConnection(DirectionMask.UP);

                        // Lef
                        if (down != null && (down.Content is Road || down.Content is City))
                            currentRoad.AddConnection(DirectionMask.DOWN);

                        // Bal
                        if (left != null && (left.Content is Road || left.Content is City))
                            currentRoad.AddConnection(DirectionMask.LEFT);

                        // Jobb
                        if (right != null && (right.Content is Road || right.Content is City))
                            currentRoad.AddConnection(DirectionMask.RIGHT);
                    }
                }
            }
        }

        public void BuildRoadAt(int x, int y)
        {
            Field? targetField = GameMap.GetField(x, y);

            if (targetField != null && targetField.Content == null)
            {
                if (!Economy.CanAfford(100)) return;
                Economy.DeductCost(100);

                targetField.Content = new Road();

                UpdateRoadConnections(GameMap);
            }
        }

        public void DeleteRoadAt(int x, int y)
        {
            Field? targetField = GameMap.GetField(x, y);

            if (targetField != null && targetField.Content is Road)
            {
                targetField.Content = null;

                UpdateRoadConnections(GameMap);
            }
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

        private void Timer_Tick(object? sender, EventArgs e)
        {
            double currentTime = _stopwatch.Elapsed.TotalSeconds;

            // valós eltelt időt az utolsó lefutás óta
            double rawDeltaTime = currentTime - _lastTickTime;
            _lastTickTime = currentTime;

            // sebeség
            double gameDeltaTime = rawDeltaTime * (int)CurrentSpeed;

            Tick(gameDeltaTime);
        }

        public void Tick(double deltaTime)
        {
            // Városok és Ipar frissítése
            foreach(var city in GameMap.Cities) city.Update(deltaTime);

            // Járművek mozgatása
            foreach(var vehicle in Vehicles) vehicle.Move(deltaTime);

            // Economy (időszakos levonás)
            Economy.Tick(deltaTime);

            // 1 mp (1x sebességen) 10 játékbeli perc
            InGameHours += deltaTime * (10.0 / 60.0);

            if (InGameHours >= 24.0) InGameHours -= 24.0;

            GameAdvanced?.Invoke(this, deltaTime);
        }

        private void HandleBankruptcy()
        {
            Stop();

            // TODO: Game Over ablakot feldobnia a UI-nak
            System.Diagnostics.Debug.WriteLine("Csődbe mentél! A játék véget ért.");
        }
    }
}
