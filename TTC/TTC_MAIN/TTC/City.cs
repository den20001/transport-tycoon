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

        public override bool IsPassable()
        {
            //Most a City az az épület, vagy Épület és városi utca?
            //Mit csinál a IsPassable?
            return false;
        }

        public void Update(double deltaTime)
        {
            //Ez mit fog csinálni?

        }
    }
}
