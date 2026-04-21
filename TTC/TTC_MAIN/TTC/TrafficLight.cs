using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TTC
{
    public class TrafficLight
    {
        private List<Directions> AllowedDirections;
        private readonly Dictionary<Directions, double> Intervals;

        private int CurrentIndex = 0;
        private double Timer = 0;

        public Directions CurrentGreen => AllowedDirections[CurrentIndex];        

        public TrafficLight(List<Directions> directions)
        {
            AllowedDirections = directions;

            Intervals = new Dictionary<Directions, double>();
            foreach(var dir in AllowedDirections)
            {
                Intervals[dir] = 3.0; // Alapból 3 tick
            }
        }

        public void SwitchState()
        {
            CurrentIndex = (CurrentIndex + 1) % AllowedDirections.Count;
            Timer = 0;
        }

        public bool CanPass(Directions dir)
        {
            return dir == CurrentGreen;
        }

        public void Update(double deltaTime)
        {
            Timer += deltaTime;

            if (Timer >= Intervals[CurrentGreen])
            {
                SwitchState();
            }
        }

        public void ChangeInterval(Directions dir, double interval)
        {
            if (Intervals.ContainsKey(dir))
            {
                Intervals[dir] = interval;
            }
        }
        public List<Directions> GetAllowedDirections()
        {
            return AllowedDirections;
        }
        public double GetInterval(Directions dir)
        {
            return Intervals[dir];
        }
    }
}
