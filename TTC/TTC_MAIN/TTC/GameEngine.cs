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
            //implementálni kell, ha nem jó a fájl, akkor error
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
        }

        private void HandleBankruptcy()
        {
            Stop();

            // TODO: Game Over ablakot feldobnia a UI-nak
            System.Diagnostics.Debug.WriteLine("Csődbe mentél! A játék véget ért.");
        }
    }
}
