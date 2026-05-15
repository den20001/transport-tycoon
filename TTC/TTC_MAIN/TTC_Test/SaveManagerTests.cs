using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using TTC;

namespace TTC.Tests
{
    [TestClass]
    public class SaveManagerTests
    {
        private string _tempSavePath = "";
        private string _dummyMapPath = "";

        [TestInitialize]
        public void Setup()
        {
            _tempSavePath = Path.GetTempFileName();

            _dummyMapPath = Path.GetTempFileName();

            string dummyMapContent = "1M;1M\n1M;1M";
            File.WriteAllText(_dummyMapPath, dummyMapContent);
        }

        [TestCleanup]
        public void Cleanup()
        {
            try { if (File.Exists(_tempSavePath)) File.Delete(_tempSavePath); } catch { }
            try { if (File.Exists(_dummyMapPath)) File.Delete(_dummyMapPath); } catch { }
        }

        [TestMethod]
        public void SaveAndLoad_EconomyAndTime_ArePreservedExactly()
        {
            var originalEngine = new GameEngine(_dummyMapPath);
            originalEngine.LoadTime(14.5);
            originalEngine.Economy.AddIncome(50000);
            double expectedBalance = originalEngine.Economy.Balance;

            SaveManager.SaveGame(originalEngine, _tempSavePath);
            var loadedEngine = SaveManager.LoadGame(_tempSavePath);

            Assert.IsNotNull(loadedEngine, "A betöltött motor nem lehet null!");
            Assert.AreEqual(14.5, loadedEngine.InGameHours, "Az in-game idő nem egyezik meg!");
            Assert.AreEqual(expectedBalance, loadedEngine.Economy.Balance, "A játékos egyenlege nem egyezik meg betöltés után!");
        }

        [TestMethod]
        public void SaveAndLoad_VehicleState_ResumesFromExactPosition()
        {
            var originalEngine = new GameEngine(_dummyMapPath);

            Vehicle testBus = originalEngine.PlayerVehicles.AddLoadedVehicle(VehicleModel.Bus1);
            testBus.currField = 1;
            testBus.LoadState(5.0, "people");

            SaveManager.SaveGame(originalEngine, _tempSavePath);
            var loadedEngine = SaveManager.LoadGame(_tempSavePath);

            var loadedBus = loadedEngine.PlayerVehicles.OwnedVehicles.FirstOrDefault();

            Assert.IsNotNull(loadedBus, "A mentett jármű nem töltődött vissza!");
            Assert.AreEqual("people", loadedBus.CargoType, "A rakomány típusa elveszett!");
            Assert.AreEqual(5.0, loadedBus.GetFillLevel(), "A rakomány mennyisége megváltozott!");
            Assert.AreEqual(1, loadedBus.currField, "A jármű nem ott folytatja az utat, ahol abbahagyta (currField hibás)!");
        }

        [TestMethod]
        public void LoadGame_FileNotFound_ThrowsFileNotFoundException()
        {
            string nonExistentPath = "nem_letezo_mentes_12345.json";

            Assert.ThrowsException<FileNotFoundException>(() =>
            {
                SaveManager.LoadGame(nonExistentPath);
            }, "A rendszernek FileNotFoundException-t kell dobnia, ha nincs meg a fájl.");
        }

        [TestMethod]
        public void LoadGame_CorruptedJson_ThrowsExceptionAndCleansUp()
        {
            File.WriteAllText(_tempSavePath, "Ez egy teljesen hibás, nem JSON formátumú szöveg.");

            Assert.ThrowsException<JsonException>(() =>
            {
                SaveManager.LoadGame(_tempSavePath);
            }, "A rendszer nem vette észre, hogy a mentés fájl korrupt (hibás JSON).");
        }
    }
}