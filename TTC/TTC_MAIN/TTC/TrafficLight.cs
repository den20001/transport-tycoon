using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TTC
{
    public class TrafficLight
    {
        public LightColor CurrentColor;

        private Dictionary<Directions, float> timers; //Ez miért van nekünk?

        public void Update(double deltaTime) //Itt mit update-elünk?
        {

        }

        public void SwitchState()
        {
            if (CurrentColor == LightColor.RED)
            {
                CurrentColor = LightColor.GREEN;
            }
            else
            {
                CurrentColor = LightColor.RED;
            }
        }
    }

    public enum LightColor
    {
        RED, GREEN
    }
}
