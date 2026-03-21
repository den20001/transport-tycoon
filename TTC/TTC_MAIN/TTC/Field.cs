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
        private int X;
        private int Y;

        public int height;

        //Ezek null adatok lehetnek, ha az adott field nem Slope
        public Directions? Direction;
        public int? Difference;

        public MapObject? Content;


        public int GetX() { return X; }
        public int GetY() { return Y; }

        public Vector2 GetVisualPos()
        {
            return new Vector2(X, Y);
        }
    }
}
