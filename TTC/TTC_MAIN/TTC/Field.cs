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
        private int x;
        private int y;

        public int height;

        public MapObject? Content;

        public Vector2 GetVisualPos()
        {
            return new Vector2(x, y);
        }
    }
}
