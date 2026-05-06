using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TTC
{
    public enum FactoryType {Forestry, Mine, Iron, Paper, Steel}
    public class Factory : Industry
    {
        public decimal Input;
        public decimal Output;

        public int ID;

        public FactoryType Type { get; private set; }

        public Factory()
        {
        }

        public void Produce()
        {
            //Itt is mit csinál?
        }

        public void SetType(int num)
        {
            Type = (FactoryType)num;
        }
    }
}
