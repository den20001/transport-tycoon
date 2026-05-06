using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace TTC
{
    public abstract class Structure
    {
        public int ID { get; set; }
        public List<Field> Tiles { get; set; } = new();

        public abstract bool IsValid();
    }

    public class CityStructure : Structure
    {
        public override bool IsValid()
        {
            return Has3x3Block();
        }

        private bool Has3x3Block()
        {
            var tileSet = new HashSet<(int x, int y)>(Tiles.Select(t => (t.X, t.Y)));

            foreach(var tile in tileSet)
            {
                int startX = tile.x;
                int startY = tile.y;

                bool fullBlock = true;

                for(int dx = 0; dx < 3 && fullBlock; dx++)
                {
                    for(int dy = 0; dy < 3; dy++)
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
    }

    public class FactoryStructure : Structure
    {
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
    }
}
