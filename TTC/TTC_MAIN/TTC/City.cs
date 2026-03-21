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

        public override bool IsPassable() => false;

        public void Update(double deltaTime)
        {
            //Ez mit fog csinálni?

        }
    }
}
