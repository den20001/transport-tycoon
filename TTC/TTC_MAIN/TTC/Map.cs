using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace TTC
{
    public class Map
    {
        private Field[,] fields;
        private List<City> cities;
        private List<Industry> industries;

        public void GenerateMap()
        {
            //Itt mi lenne a cél?
        }

        public Field? GetField(int x, int y)
        {
            if (x < 0 || x >= fields.GetLength(0) ||
                y < 0 || y >= fields.GetLength(1))
            {
                return null;
            }

            return fields[x, y];
        }

        public List<Field> GetNeighbours(Field f)
        {
            List<Field> neighbours = new List<Fields>();

            int x = f.x;
            int y = f.y;

            //Up
            if (x < 0)
                neighbours.Add(fields[x - 1, y]);
            //Down
            if (x > fields.GetLength(0) - 1)
                neighbours.Add(fields[x + 1, y]);

            //Left
            if (y < 0)
                neighbours.Add(fields[x, y - 1]);
            //Right
            if (y > fields.GetLength(1) - 1)
                neighbours.Add(fields[x, y + 1]);

            return neighbours;
        }
    }
}
