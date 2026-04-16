using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TTC
{
    public class Forest : MapObject
    {
        public int TreeCount{ get; private set; }

        private double growthTimer = 0.0;

        public Forest(int initialCount = 1)
        {
            TreeCount = initialCount;
        }

        public bool Grow(out bool wantsToSpread)
        {
            bool visualChanged = false;
            wantsToSpread = false;
            Random rnd = new Random();

            // 20%, h növekedik a mezőn
            if (TreeCount < 4 && rnd.NextDouble() < 0.2)
            {
                TreeCount++;
                visualChanged = true;
            }

            // 10%, h mellette is erdősít
            if (TreeCount >= 3 && rnd.NextDouble() < 0.10)
            {
                wantsToSpread = true;
            }

            return visualChanged;
        }

        public override bool IsPassable(Directions d) => false;
    }
}
