using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TTC
{
    public class Forest : MapObject
    {
        public int TreeCount;

        private double growthTimer = 0.0;
        private const double growthInterval = 5.0; //seconds

        public override bool IsPassable()
        {
            return false;
        }

        public void Grow(double deltaTime) //gets deltaTime from GameEngine
        {
            growthTimer += deltaTime;

            if (growthTimer >= growthInterval)
            {
                if (TreeCount < 4)
                {
                    TreeCount++;
                }

                if (TreeCount >= 3)
                {
                    //implementálni kell még azt, hogy szomszédos mezőket is erdősítse
                }

                growthTimer = 0.0;
            }
        }
    }
}
