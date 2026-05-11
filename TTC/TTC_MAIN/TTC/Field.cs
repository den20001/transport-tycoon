using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace TTC
{
    public class Field
    {
        public int X { get; private set; }
        public int Y { get; private set; }

        public int Height { get; private set; }

        //Ezek null adatok lehetnek, ha az adott field nem Slope
        public Directions? Direction;
        public int? Difference;
        public Structure? Structure { get; set; }
        public Structure? NeighbouringStructure { get; set; }

        public MapObject? Content;

        public Field(int x, int y, int height = 1)
        {
            this.X = x;
            this.Y = y;
            this.Height = height;
        }


        public void ChangeHeight(int diff)
        {
            Height += diff;
        }

        public int GetX() { return X; }
        public int GetY() { return Y; }

        public Vector2 GetVisualPos()
        {
            return new Vector2(X, Y);
        }
    }
}
