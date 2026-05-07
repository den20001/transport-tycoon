using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TTC
{
    public enum VehicleModel
    {
        Truck_Res1,
        Truck_Res2,
        Truck_Prod1,
        Truck_Prod2,
        Bus1,
        Bus2
    }

    public class Garage
    {
        public List<Vehicle> OwnedVehicles { get; private set; } = new();

        public Vehicle? BuyVehicle(VehicleModel model, EconomyManager economy)
        {
            int price = GetPriceForModel(model);
            if (!economy.CanAfford(price)) return null;

            economy.DeductCost(price);

            Vehicle newVehicle = model switch
            {
                VehicleModel.Truck_Res1 => new Truck_Res1(),
                VehicleModel.Truck_Res2 => new Truck_Res2(),
                VehicleModel.Truck_Prod1 => new Truck_Prod1(),
                VehicleModel.Truck_Prod2 => new Truck_Prod2(),
                VehicleModel.Bus1 => new Bus1(),
                VehicleModel.Bus2 => new Bus2(),
                _ => throw new Exception("Ismeretlen jármű model!")
            };

            OwnedVehicles.Add(newVehicle);

            return newVehicle;
        }

        public void PayMaintenance(double deltaTime, EconomyManager economy)
        {
            double totalMaintenanceThisFrame = 0;

            foreach (var vehicle in OwnedVehicles)
            {
                totalMaintenanceThisFrame += (vehicle.MaintenanceCost / (double)vehicle.MaintenanceInterval) * deltaTime;
            }

            if (totalMaintenanceThisFrame > 0)
            {
                economy.DeductCost(totalMaintenanceThisFrame);
            }
        }

        // Majd a UI is használhatja, hogy kiírja majd a gombokra az árakat
        public static int GetPriceForModel(VehicleModel model)
        {
            return model switch
            {
                VehicleModel.Truck_Res1 => 5000,
                VehicleModel.Truck_Res2 => 6500,
                VehicleModel.Truck_Prod1 => 4000,
                VehicleModel.Truck_Prod2 => 5500,
                VehicleModel.Bus1 => 2500,
                VehicleModel.Bus2 => 10000,
                _ => 0
            };
        }

        public Vehicle AddLoadedVehicle(VehicleModel model)
        {
            Vehicle newVehicle = model switch
            {
                VehicleModel.Truck_Res1 => new Truck_Res1(),
                VehicleModel.Truck_Res2 => new Truck_Res2(),
                VehicleModel.Truck_Prod1 => new Truck_Prod1(),
                VehicleModel.Truck_Prod2 => new Truck_Prod2(),
                VehicleModel.Bus1 => new Bus1(),
                VehicleModel.Bus2 => new Bus2(),
                _ => throw new Exception("Ismeretlen jármű model!")
            };

            OwnedVehicles.Add(newVehicle);
            return newVehicle;
        }
    }
}
