using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TTC
{
    public abstract class MapObject
    {
        public abstract bool IsPassable(Directions d);
    }
}
