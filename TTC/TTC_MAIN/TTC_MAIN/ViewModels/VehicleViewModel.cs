using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TTC;

namespace TTC_MAIN.ViewModels
{
    public partial class VehicleViewModel : ViewModelBase
    {
        private readonly Vehicle _vehicle;
        private const int CellSize = 40; // Egy mező mérete pixelben

        public VehicleViewModel(Vehicle vehicle)
        {
            _vehicle = vehicle;
        }

        // A Canvas-en a jármű vizuális pozíciója
        public double PixelX => _vehicle.VisualX * CellSize;
        public double PixelY => _vehicle.VisualY * CellSize;

        // Ezt fogja hívni a játékmotor (vagy a MainViewModel) minden másodpercben 60-szor, 
        // hogy a felület újraolvassa a PixelX és PixelY értékeket, és arrébb tolja a képet.
        public void UpdateVisuals()
        {
            OnPropertyChanged(nameof(PixelX));
            OnPropertyChanged(nameof(PixelY));
        }
    }
}
