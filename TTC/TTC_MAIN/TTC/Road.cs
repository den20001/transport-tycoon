using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TTC
{
    public class Road : MapObject
    {
        public DirectionMask connections;
        public bool HasTrafficLight;

        private TrafficLight? trafficLight;

        public override bool IsPassable() //Ez itt mit csinál?
        {
            return true;
        }
    }
}
