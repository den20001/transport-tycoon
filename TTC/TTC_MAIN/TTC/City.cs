using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TTC
{
    public enum CityField { Empty, House, Pond }

    public class City : MapObject
    {
        private int Population;
        private int PassengerCount;

        public CityField CityFieldType { get; private set; }

        public City(CityField type = CityField.House)
        {
            CityFieldType = type;
        }

        public override bool IsPassable(Directions d) => false;

        public void Update(double deltaTime)
        {
            //Ez mit fog csinálni?

        }
    }
}
