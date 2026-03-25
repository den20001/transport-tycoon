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
        public Field[,] Fields { get; private set; }
        public List<City> Cities { get; private set; }
        public List<Industry> Industries { get; private set; }

        public Map()
        {
            Fields = new Field[0, 0];
            Cities = new List<City>();
            Industries = new List<Industry>();
        }
        public Map(Field[,] fields, List<City> cities, List<Industry> industries)
        {
            Fields = fields;
            Cities = cities;
            Industries = industries;
        }

        public void GenerateMap(int width, int height)
        {
            Fields = new Field[width, height];
            Cities = new List<City>();
            Industries = new List<Industry>();
        }

        public Field? GetField(int x, int y)
        {
            if (x < 0 || x >= Fields.GetLength(0) ||
                y < 0 || y >= Fields.GetLength(1))
            {
                return null;
            }

            return Fields[x, y];
        }

        public List<Field> GetNeighbours(Field f)
        {
            List<Field> neighbours = new List<Field>();

            int x = f.GetX();
            int y = f.GetY();

            // Up
            if (x > 0)
                neighbours.Add(Fields[x - 1, y]);

            // Down
            if (x < Fields.GetLength(0) - 1)
                neighbours.Add(Fields[x + 1, y]);

            // Left
            if (y > 0)
                neighbours.Add(Fields[x, y - 1]);

            // Right
            if (y < Fields.GetLength(1) - 1)
                neighbours.Add(Fields[x, y + 1]);

            return neighbours;
        }
    }
}
