using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TTC
{
    public class Road : MapObject
    {
        public DirectionMask Connections { get; private set; }
        private TrafficLight? TrafficLight { get; set; }
        public bool HasTrafficLight { get; set; }
        public bool IsCityRoad { get; set; }

        public Road(DirectionMask initialConnections = DirectionMask.NONE)
        {
            Connections = initialConnections;
        }

        public override bool IsPassable() => true;

        public bool HasConnection(DirectionMask dir)
        {
            return (Connections & dir) != 0;
        }

        public List<Directions> GetAvailableDirections()
        {
            var list = new List<Directions>();

            if ((Connections & DirectionMask.UP) != 0)
            {
                list.Add(Directions.UP);
            }
            if ((Connections & DirectionMask.DOWN) != 0)
            {
                list.Add(Directions.DOWN);
            }
            if ((Connections & DirectionMask.LEFT) != 0)
            {
                list.Add(Directions.LEFT);
            }
            if ((Connections & DirectionMask.RIGHT) != 0)
            {
                list.Add(Directions.RIGHT);
            }

            return list;
        }

        public void AddConnection(DirectionMask newDirection)
        {
            Connections |= newDirection;
        }

        public void ResetConnections()
        {
            Connections = DirectionMask.NONE;
        }
    }
}
