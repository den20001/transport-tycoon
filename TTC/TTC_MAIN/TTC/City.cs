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

        private static Random _rand = new Random();

        public CityField CityFieldType { get; private set; }

        public City()
        {
            CityFieldType = GetRandomCityField();
        }
        private CityField GetRandomCityField()
        {
            int roll = _rand.Next(100); // 0–99

            if (roll < 50 /*30*/)
                return CityField.House;

            /*if (roll < 60)
                return CityField.House2;*/ //EHHEZ KELL AZ 2.HÁZ TÍPÚS

            if (roll < 80)
                return CityField.Empty;

            return CityField.Pond;
        }

        public override bool IsPassable(Directions d) => false;

        public void Update(double deltaTime)
        {
            //Ez mit fog csinálni?

        }
    }
}
