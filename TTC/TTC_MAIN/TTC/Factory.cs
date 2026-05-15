using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TTC
{
    public enum FactoryType { Forestry, Iron, Mine, Paper, Steel }
    public class Factory : Industry
    {
        public decimal Input;
        public decimal Output;

        public FactoryType Type { get; private set; }

        public Factory()
        {
        }

        public Factory(FactoryType type)
        {
            Type = type;
        }

        public void Produce()
        {
            //Itt is mit csinál?
        }
    }
}
