using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TTC
{
    public class City : MapObject
    {
        private int Population;
        private int PassengerCount;

        private bool isPassable;

        public bool IsPassable()
        {
            return isPassable;
        }

        public void Update(double deltaTime)
        {
            //Ez mit fog csinálni?

        }
    }
}
