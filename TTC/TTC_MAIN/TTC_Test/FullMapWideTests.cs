using System.Diagnostics;
using TTC;

namespace TTC_Test
{
    [TestClass]
    public class FullMapWideTests
    {
        private string CreateRealMap()
        {
            string[] map =
            {
                "1F1;1F1;1M;1M;1M",
                "1F1;1F1;1M;1M;1M",
                "1M;1M;1C2;1C2;1C2",
                "1M;1M;1C2;1C2;1C2",
                "1M;1M;1C2;1C2;1C2"
            };

            string path = Path.GetTempFileName();
            File.WriteAllLines(path, map);
            return path;
        }

        [TestMethod]
        public void RealMap_ShouldLoadSuccessfully()
        {
            var engine = new GameEngine(CreateRealMap());

            Assert.IsNotNull(engine.GameMap);
        }

        [TestMethod]
        public void RealMap_ShouldContainStructures()
        {
            var engine = new GameEngine(CreateRealMap());

            Assert.AreEqual(1, engine.GameMap.Cities.Count);
            Assert.AreEqual(9, engine.GameMap.Cities[0].Tiles.Count);
            Assert.AreEqual(1, engine.GameMap.Industries.Count);
            Assert.AreEqual(4, engine.GameMap.Industries[0].Tiles.Count);
        }

        [TestMethod]
        public void RealMap_Terraform_ShouldModifyTerrain()
        {
            var engine = new GameEngine(CreateRealMap());

            var field = engine.GameMap.GetField(4, 0);

            if (field == null)
            {
                Assert.IsTrue(false);
            }

            int original = field.Height;

            engine.TerraformingUpAt(4, 0);

            Assert.AreEqual(original + 1, field.Height);
        }

        [TestMethod]
        public void RealMap_Terraform_ShouldNotWorkInCity()
        {
            var engine = new GameEngine(CreateRealMap());

            var field = engine.GameMap.GetField(2, 2);

            if (field == null)
            {
                Assert.IsTrue(false);
            }

            int original = field.Height;

            engine.TerraformingUpAt(2, 2);

            Assert.AreNotEqual(original + 1, field.Height);
        }

        [TestMethod]
        public void RealMap_Terraform_ShouldKeepValidHeights()
        {
            var engine = new GameEngine(CreateRealMap());

            for (int i = 0; i < 5; i++)
                engine.TerraformingUpAt(2, 2);

            foreach (var field in engine.GameMap.Fields)
            {
                Assert.IsTrue(field.Height >= 1 && field.Height <= 8);
            }
        }

    }
}
