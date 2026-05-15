using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;
using TTC;
namespace TTC_Test;

[TestClass]
public class GarageTests
{
    [TestMethod]
    public void GetPriceForModel_ShouldReturnCorrectPrices()
    {
        Assert.AreEqual(5000, Garage.GetPriceForModel(VehicleModel.Truck_Res1));
        Assert.AreEqual(2500, Garage.GetPriceForModel(VehicleModel.Bus1));
        Assert.AreEqual(10000, Garage.GetPriceForModel(VehicleModel.Bus2));
    }

    [TestMethod]
    public void BuyVehicle_InsufficientFunds_ShouldReturnNull_AndNotAddVehicle()
    {
        var economy = new EconomyManager(1000); // Nincs elég pénz egy Bus1-re (2500)
        var garage = new Garage();

        var vehicle = garage.BuyVehicle(VehicleModel.Bus1, economy);

        Assert.IsNull(vehicle);
        Assert.AreEqual(0, garage.OwnedVehicles.Count);
        Assert.AreEqual(1000, economy.Balance); // A pénz is megmaradt
    }

    [TestMethod]
    public void BuyVehicle_SufficientFunds_ShouldDeductCost_AndAddVehicle()
    {
        var economy = new EconomyManager(5000);
        var garage = new Garage();

        var vehicle = garage.BuyVehicle(VehicleModel.Bus1, economy);

        Assert.IsNotNull(vehicle);
        Assert.IsInstanceOfType(vehicle, typeof(Bus1));
        Assert.AreEqual(1, garage.OwnedVehicles.Count);
        Assert.AreEqual(2500, economy.Balance); // 5000 - 2500
    }

    [TestMethod]
    public void PayMaintenance_ShouldDeductCorrectAmountBasedOnDeltaTime()
    {
        var economy = new EconomyManager(10000);
        var garage = new Garage();

        // A Bus1 fenntartása a konstruktora alapján (MaintenanceCost: 15, Interval: 8000)
        // A BuyVehicle hozzáadja a listához
        var bus = garage.BuyVehicle(VehicleModel.Bus1, economy);

        double initialBalance = economy.Balance;
        double deltaTime = 74.0; // 74 másodperc telt el, busz 75 után fizet fenntartást

        garage.PayMaintenance(deltaTime, economy);
        Assert.AreEqual(initialBalance, economy.Balance);
        Assert.AreEqual(0.0, bus.GetMaintenanceTimer()); //mivel nincs a jármûnek útvonala, nem megy a fenntartási költség

        bus.Route = new List<Field> { new Field(0, 0), new Field(1, 0) }; // Adjuk hozzá az útvonalat, hogy a fenntartási költség számolódjon
        bus.Stops = bus.Route; // 2 megállós útvonal
        garage.PayMaintenance(deltaTime, economy);
        Assert.AreEqual(initialBalance, economy.Balance);
        Assert.AreEqual(74.0, bus.GetMaintenanceTimer());

        double expectedDeduction = 15.0;
        garage.PayMaintenance(deltaTime, economy);
        Assert.AreEqual(initialBalance - expectedDeduction, economy.Balance);
        Assert.AreEqual((74.0+74.0)%75.0, bus.GetMaintenanceTimer());
    }
    [TestMethod]
    public void AddLoadedVehicleTest()
    {
        var economy = new EconomyManager(10000);
        var garage = new Garage();
        garage.AddLoadedVehicle(VehicleModel.Bus1);
        garage.AddLoadedVehicle(VehicleModel.Bus2);
        garage.AddLoadedVehicle(VehicleModel.Truck_Res2);
        garage.AddLoadedVehicle(VehicleModel.Truck_Res1);
        garage.AddLoadedVehicle(VehicleModel.Truck_Prod2);
        garage.AddLoadedVehicle(VehicleModel.Truck_Prod1);
        Assert.AreEqual(6, garage.OwnedVehicles.Count);

    }
}
