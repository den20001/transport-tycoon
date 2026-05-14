using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Resources;
using System.Text;
using System.Threading.Tasks;

namespace TTC
{
    public abstract class Structure
    {
        public int ID { get; set; }
        public List<Field> Tiles { get; set; } = new();
        public abstract bool IsValid();
        public double timer { get; set; } = 0;
    }

    public class CityStructure : Structure
    {
        public int Population { get; set; }
        public int PassengerCount { get; set; }

        private int SinHelper = 0;

        public override bool IsValid()
        {
            return Has3x3Block();
        }

        private bool Has3x3Block()
        {
            var tileSet = new HashSet<(int x, int y)>(Tiles.Select(t => (t.X, t.Y)));

            foreach (var tile in tileSet)
            {
                int startX = tile.x;
                int startY = tile.y;

                bool fullBlock = true;

                for (int dx = 0; dx < 3 && fullBlock; dx++)
                {
                    for (int dy = 0; dy < 3; dy++)
                    {
                        if (!tileSet.Contains((startX + dx, startY + dy)))
                        {
                            fullBlock = false;
                            break;
                        }
                    }
                }

                if (fullBlock)
                    return true;
            }

            return false;
        }

        public void PassengerArrive(int passengers)
        {
            Population += passengers;
        }

        public void ChangePassengers(double deltaTime)
        {
            timer += deltaTime;
            if (timer > 1)
            {
                timer = timer - 1;
                SinHelper += 30;
                if ((Population + (((ID % 3) + 1) * Math.Sin(SinHelper)) * 30) < 0)
                {
                    return;
                }
                Population += (int)((((ID % 3) + 1) * Math.Sin(SinHelper)) * 30);

                PassengerCount += (int)(Population * 0.002);
                Population -= (int)(Population * 0.002);
            }            
        }

        public void SetCities()
        {
            Population = 10000 * ((ID % 3) + 1);
        }

        public int PassengerLeaves(int passengers)
        {
            if (PassengerCount - passengers < 0)
                return 0;
            PassengerCount = PassengerCount - passengers;

            return PassengerCount;
        }
    }

    public class FactoryStructure : Structure
    {
        public double Resources { get; private set; } = 0;
        public double Output { get; set; } = 0;

        private double SinHelper = 0;
        private double ResourceHelper = 0;

        public FactoryType Type { get; private set; }

        public override bool IsValid()
        {
            return Has2x2Block();
        }

        private bool Has2x2Block()
        {
            var tileSet = new HashSet<(int x, int y)>(Tiles.Select(t => (t.X, t.Y)));

            foreach (var tile in tileSet)
            {
                int startX = tile.x;
                int startY = tile.y;

                bool fullBlock = true;

                for (int dx = 0; dx < 2 && fullBlock; dx++)
                {
                    for (int dy = 0; dy < 2; dy++)
                    {
                        if (!tileSet.Contains((startX + dx, startY + dy)))
                        {
                            fullBlock = false;
                            break;
                        }
                    }
                }

                if (fullBlock)
                    return true;
            }

            return false;
        }
        public void SetMines()
        {
            if (ID % 5 == 0 || ID % 5 == 1)
            {
                Resources = 10000 * ((ID % 3) + 1);
            }
        }

        public void ChangeResource(double deltaTime)
        {
            timer += deltaTime;
            if (timer > 1)
            {
                timer = timer - 1;
                if (ID % 5 == 0 || ID % 5 == 1)
                {
                    //Csak bányáknál kell változtatni a Resource-t
                    SinHelper += 30;
                    if ((Resources + (((ID % 3) + 1) * Math.Sin(SinHelper)) * 30) < 0)
                    {
                        return;
                    }
                    Resources += (((ID % 3) + 1) * Math.Sin(SinHelper)) * 30;

                    Output += Resources * 0.002;
                    Resources -= Resources * 0.002;
                }
                else
                {
                    if (ResourceHelper == 3)
                    {
                        Output += Resources * 0.3;
                        Resources -= Resources * 0.3;
                    }
                    ResourceHelper = (ResourceHelper + 1) % 4;
                }
            }
        }

        public void PutInput(double input, FactoryType type)
        {
            if (ID % 5 == 0 || ID % 5 == 1)
                return;
            Resources += input; //kivettem a tesztelést, mivel az UnloadVehicle egyébként is teszteli
            /*if (type == FactoryType.Forestry && Type == FactoryType.Paper)
                Resources += input;
            if (type == FactoryType.Mine && Type == FactoryType.Iron)
                Resources += input;
            if (type == FactoryType.Iron && Type == FactoryType.Steel)
                Resources += input;*/
            return;
        }

        public (double, FactoryType) GetOutput(double output)
        {
            if (Output - output < 0)
                return (0.0, Type);
            Output -= output;
            return (output, Type);
        }

        public void SetType()
        {
            Type = (FactoryType)(ID % 5);
        }
    }
}
