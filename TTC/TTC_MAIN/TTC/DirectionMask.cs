using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TTC
{
    [Flags]
    public enum DirectionMask
    {
        NONE = 0,
        UP = 1 << 0,//1
        DOWN = 1 << 1,//2
        LEFT = 1 << 2,//4
        RIGHT = 1 << 3,//8
    }
}