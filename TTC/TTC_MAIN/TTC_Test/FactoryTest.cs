using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TTC;

namespace TTC_Test
{
    [TestClass]
    public class FactoryFieldTest
    {
        [TestMethod]
        public void FactoryFieldIsNotPassableTest()
        {
            Field f = new Field(1, 1);
            f.Content = new Factory();
            Assert.IsFalse(f.Content.IsPassable(Directions.UP));
            Assert.IsFalse(f.Content.IsPassable(Directions.DOWN));
            Assert.IsFalse(f.Content.IsPassable(Directions.RIGHT));
            Assert.IsFalse(f.Content.IsPassable(Directions.LEFT));
        }
    }
}
