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
        public TrafficLight? TrafficLight { get; private set; }
        public bool HasTrafficLight { get; set; }
        public bool IsCityRoad { get; set; }

        public Road(DirectionMask initialConnections = DirectionMask.NONE)
        {
            Connections = initialConnections;
        }
        //adattagok, amik segitenek eldönteni, hogy hajthat-e autó erre a mezőre
        private bool passable_1 = true;//kereszteződés és visszafordító esetén csak ezt használjunk, egyébként a Directions-ben és DirectionMask-ban és GetAvailableDirections()-ben hamarabb álló (Up, Down, Left, Right)
        //irányhoz tartozó sáv. Tehát ha függőlegesen megy az út pl, akkor ez az Up Direction-höz tartozó sávhoz tartozó adatot tárolja.
        private bool passable_2 = true;//2. sáv ha van. Ha nem kétirányú az út, az értéke nem számít.
        public override bool IsPassable(Directions d)
        {
            List<Directions> a = GetAvailableDirections();
            if (a.Count != 2)
            {
                return passable_1;
            }
            else
            {
                if (d == a[0]) return passable_1;
                else if (d == a[1])return passable_2;
                else return false;
            }
        }
        public void SetPassable(Directions d, bool p) //privát passable adattagok beállítása
        {
            List<Directions> a = GetAvailableDirections();
            if (a.Count == 2)
            {
                if (d == a[0]) passable_1 = p;
                else if (d == a[1]) passable_2 = p;
                else return;
            }
            else
            {
                SetPassable(p);
            }
        }
        public void SetPassable(bool p) //kereszteződésben nem kell irány
        {
            List<Directions> a = GetAvailableDirections();
            if (a.Count == 2)
            {
                return;
            }
            else
            {
                passable_1 = p;
            }
        }
        //megállók
        private bool isStop = false;
        public bool IsStop
        {
            get { return isStop; }
            set
            {
                if (GetAvailableDirections().Count == 2 && GameEngine.GetOppositeDirection(GetAvailableDirections()[0]) == GetAvailableDirections()[1])
                    //csak egyenes útra lehet lehelyezni és felvenni onnan.
                {
                    isStop = value;
                }
            }
        }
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

        public void SetTrafficLight(TrafficLight? light)
        {
            TrafficLight = light;
        }
    }
}
