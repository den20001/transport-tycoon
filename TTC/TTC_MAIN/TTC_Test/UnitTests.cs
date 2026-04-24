using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TTC;

namespace TTC_Test
{
    [TestClass]
    public class UnitTests
    {
        // TRAFIC LIGHT //
        [TestMethod]
        public void TrafficLight_InitialState_ShouldStartWithFirstDirection()
        {
            var dirs = new List<Directions> { Directions.UP, Directions.RIGHT };
            var light = new TrafficLight(dirs);

            Assert.AreEqual(Directions.UP, light.CurrentGreen);
        }

        [TestMethod]
        public void TrafficLight_SwitchState_ShouldCycleDirections()
        {
            var dirs = new List<Directions> { Directions.UP, Directions.RIGHT };
            var light = new TrafficLight(dirs);

            light.SwitchState();
            Assert.AreEqual(Directions.RIGHT, light.CurrentGreen);

            light.SwitchState();
            Assert.AreEqual(Directions.UP, light.CurrentGreen);
        }

        [TestMethod]
        public void TrafficLight_CanPass_ShouldAllowOnlyCurrentDirection()
        {
            var dirs = new List<Directions> { Directions.UP, Directions.RIGHT };
            var light = new TrafficLight(dirs);

            Assert.IsTrue(light.CanPass(Directions.UP));
            Assert.IsFalse(light.CanPass(Directions.RIGHT));
        }

        [TestMethod]
        public void TrafficLight_Update_ShouldSwitchAfterInterval()
        {
            var dirs = new List<Directions> { Directions.UP, Directions.RIGHT };
            var light = new TrafficLight(dirs);

            // alapból 3.0
            light.Update(3.1);

            Assert.AreEqual(Directions.RIGHT, light.CurrentGreen);
        }

        [TestMethod]
        public void TrafficLight_CustomInterval_ShouldAffectSwitchTiming()
        {
            var dirs = new List<Directions> { Directions.UP, Directions.RIGHT };
            var light = new TrafficLight(dirs);

            Assert.AreEqual(dirs, light.GetAllowedDirections());

            
            Assert.AreEqual(Directions.UP, light.CurrentGreen); // felnéz

            light.Update(light.GetInterval(Directions.UP));

            Assert.AreEqual(Directions.RIGHT, light.CurrentGreen); // jobbranéz
        }

        // //
    }
}
