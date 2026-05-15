using Avalonia.Media.Imaging;
using Avalonia.Media.TextFormatting.Unicode;
using Avalonia.Platform;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using TTC;

namespace TTC_MAIN.ViewModels
{
    public partial class FieldViewModel : ViewModelBase
    {
        private readonly Field _field;
        private const int CellSize = 40; // px
        public double XPos => _field.X * CellSize;
        public double YPos => _field.Y * CellSize;
        public Bitmap BaseImage  => GetBaseImage();
        public Bitmap? OverlayImage => GetOverlayImage();
        public Bitmap? VehicleImage => _vehicleImage.Item2;
        public Bitmap? VehicleImage2 => _vehicleImage2.Item2;

        private Tuple<Vehicle?, Bitmap?> _vehicleImage = new Tuple<Vehicle?, Bitmap?>(null, null);
        private Tuple<Vehicle?, Bitmap?> _vehicleImage2 = new Tuple<Vehicle?, Bitmap?>(null, null);

        public Bitmap? TrafficLightImage => GetTrafficLightImage();        

        public FieldViewModel(Field field)
        {
            _field = field;
            Vehicle.VehicleUpdated += Vehicle_VehicleUpdated;
        }

        public void Cleanup()
        {
            Vehicle.VehicleUpdated -= Vehicle_VehicleUpdated;
        }

        private void Vehicle_VehicleUpdated(object? sender, EventArgs e)
        {
            var v = sender as Vehicle;
            var args = e as VehicleUpdateEventArgs;
            if (v is null) return;
            if (!args.visibility) //ha nem látható a jármű, eltávolítjuk a képét
            {
                if (_vehicleImage.Item1 == v)
                {
                    _vehicleImage = new Tuple<Vehicle?, Bitmap?>(null, null);
                    OnPropertyChanged(nameof(VehicleImage));
                }
                else if (_vehicleImage2.Item1 == v)
                {
                    _vehicleImage2 = new Tuple<Vehicle?, Bitmap?>(null, null);
                    OnPropertyChanged(nameof(VehicleImage2));
                }
            }
            else if (args.X == X && args.Y == Y) //ha a jármű látható, és a jelenlegi mezőn van
            {
                Bitmap? img = GetVehicleImage(v);
                if (img is not null)
                {
                    if (_vehicleImage.Item1 == v) //ha ez a jármű van az első képen, frissítjük a képét (lehet új irányba néz, stb...)
                    {
                        _vehicleImage = new Tuple<Vehicle?, Bitmap?>(v, img);
                        OnPropertyChanged(nameof(VehicleImage));
                    }
                    else if (_vehicleImage2.Item1 == v) //ha ez a jármű van a második képen, frissítjük a képét (lehet új irányba néz, stb...)
                    {
                        _vehicleImage2 = new Tuple<Vehicle?, Bitmap?>(v, img);
                        OnPropertyChanged(nameof(VehicleImage2));
                    }
                    else if (_vehicleImage.Item1 is null) //ha nincs első jármű, ide tesszük
                    {
                        _vehicleImage = new Tuple<Vehicle?, Bitmap?>(v, img);
                        OnPropertyChanged(nameof(VehicleImage));
                    }
                    else if (_vehicleImage2.Item1 is null) //ha nincs második jármű, ide tesszük
                    {
                        _vehicleImage2 = new Tuple<Vehicle?, Bitmap?>(v, img);
                        OnPropertyChanged(nameof(VehicleImage2));
                    }
                }
                else
                {
                    // Ha nem kaptunk képet, de a járműnek láthatónak kell lennie, akkor valami hiba történt. Ekkor eltávolítjuk a jármű képét, ha az első vagy második képen van.
                    if (_vehicleImage.Item1 == v)
                    {
                        _vehicleImage = new Tuple<Vehicle?, Bitmap?>(null, null);
                        OnPropertyChanged(nameof(VehicleImage));
                    }
                    else if (_vehicleImage2.Item1 == v)
                    {
                        _vehicleImage2 = new Tuple<Vehicle?, Bitmap?>(null, null);
                        OnPropertyChanged(nameof(VehicleImage2));
                    }
                }
            }
            else //jármű látható, de nem ezen a mezőn kell álljon, akkor eltávolítjuk
            {
                if (_vehicleImage.Item1 == v)
                {
                    _vehicleImage = new Tuple<Vehicle?, Bitmap?>(null, null);
                    OnPropertyChanged(nameof(VehicleImage));
                }
                else if (_vehicleImage2.Item1 == v)
                {
                    _vehicleImage2 = new Tuple<Vehicle?, Bitmap?>(null, null);
                    OnPropertyChanged(nameof(VehicleImage2));
                }
            }
        }

        public int X => _field.GetX();
        public int Y => _field.GetY();

        // Statikus szótár, hogy egy képet csak egyszer töltsünk be a memóriába
        private static readonly Dictionary<string, Bitmap> ImageCache = new();

        private Bitmap GetCachedImage(string path)
        {
            if (!ImageCache.ContainsKey(path))
            {
                // Avalonia belső elérési út formátuma
                // avares://[Projekt_Név]/[Mappa]/[Fájl]
                var uri = new Uri($"avares://TTC_MAIN/{path}");

                // Az AssetLoader megkeresi a képet a lefordított fájlban, és abból Bitmap
                ImageCache[path] = new Bitmap(AssetLoader.Open(uri));
            }
            return ImageCache[path];
        }

        // Képválasztó logika
        private Bitmap GetBaseImage()
        {
            if (_field.Content is Road && _field.Structure is not null)
            {
                return GetCachedImage("Assets/Map/city/Empty.png");
            }
            if (_field.Direction.HasValue && _field.Difference.HasValue)
            {
                string dirFolder = _field.Direction.Value.ToString().ToLower();
                int topHeight = _field.Height + _field.Difference.Value;

                return GetCachedImage($"Assets/Map/grass/slope/{dirFolder}/Slope_{_field.Height}_{topHeight}.png");
            }

            return GetCachedImage($"Assets/Map/grass/flat/flat{_field.Height}.png");
        }

        private Bitmap? GetOverlayImage()
        {
            if (_field.Content == null)
                return null;

            if (_field.Content is City city)
            {
                return city.CityFieldType switch
                {
                    CityField.Empty => GetCachedImage("Assets/Map/city/Empty.png"),
                    CityField.House => GetCachedImage("Assets/Map/city/House.png"),
                    CityField.House2 => GetCachedImage("Assets/Map/city/House2.png"),
                    CityField.Pond => GetCachedImage("Assets/Map/city/Pond.png"),
                    _ => null
                };
            }

            if (_field.Content is Factory factory)
            {
                return factory.Type switch
                {
                    FactoryType.Forestry => GetCachedImage("Assets/Map/factory/forestry_v2.png"),
                    FactoryType.Iron => GetCachedImage("Assets/Map/factory/iron_factory.png"),
                    FactoryType.Mine => GetCachedImage("Assets/Map/factory/mine.png"),
                    FactoryType.Paper => GetCachedImage("Assets/Map/factory/paper_factory.png"),
                    FactoryType.Steel => GetCachedImage("Assets/Map/factory/steel_factory.png"),
                    _ => null
                };
            }

            // Út | DirectionMask
            if (_field.Content is Road road)
            {
                if (!road.IsStop)
                {
                    // Connections enum alapján
                    return road.Connections switch
                    {
                        // Egyenesek
                        DirectionMask.UP | DirectionMask.DOWN => GetCachedImage("Assets/Map/roads/Road_Up_Down.png"),
                        DirectionMask.LEFT | DirectionMask.RIGHT => GetCachedImage("Assets/Map/roads/Road_Left_Right.png"),

                        // Kanyarok
                        DirectionMask.UP | DirectionMask.LEFT => GetCachedImage("Assets/Map/roads/Road_Up_Left.png"),
                        DirectionMask.UP | DirectionMask.RIGHT => GetCachedImage("Assets/Map/roads/Road_Up_Right.png"),
                        DirectionMask.DOWN | DirectionMask.LEFT => GetCachedImage("Assets/Map/roads/Road_Down_Left.png"),
                        DirectionMask.DOWN | DirectionMask.RIGHT => GetCachedImage("Assets/Map/roads/Road_Down_Right.png"),

                        // T-elágazások
                        DirectionMask.LEFT | DirectionMask.RIGHT | DirectionMask.DOWN => GetCachedImage("Assets/Map/roads/T_Junction_Down.png"),
                        DirectionMask.LEFT | DirectionMask.RIGHT | DirectionMask.UP => GetCachedImage("Assets/Map/roads/T_Junction_Up.png"),
                        DirectionMask.UP | DirectionMask.DOWN | DirectionMask.LEFT => GetCachedImage("Assets/Map/roads/T_Junction_Left.png"),
                        DirectionMask.UP | DirectionMask.DOWN | DirectionMask.RIGHT => GetCachedImage("Assets/Map/roads/T_Junction_Right.png"),

                        // Kereszteződés
                        DirectionMask.UP | DirectionMask.DOWN | DirectionMask.LEFT | DirectionMask.RIGHT => GetCachedImage("Assets/Map/roads/Junction.png"),

                        // Zsákutcák ?
                        DirectionMask.UP => GetCachedImage("Assets/Map/roads/Dead_End_Up.png"),
                        DirectionMask.DOWN => GetCachedImage("Assets/Map/roads/Dead_End_Down.png"),
                        DirectionMask.LEFT => GetCachedImage("Assets/Map/roads/Dead_End_Left.png"),
                        DirectionMask.RIGHT => GetCachedImage("Assets/Map/roads/Dead_End_Right.png"),

                        // Alapértelmezett (Ha valamiért nincs bekötve sehova, pl építés alatt)?
                        _ => GetCachedImage("Assets/Map/roads/Road_Dot.png")
                    };
                }
                else
                {
                    return road.Connections switch
                    {
                        // Egyenesek
                        DirectionMask.UP | DirectionMask.DOWN => GetCachedImage("Assets/Map/roads/Road_Stop_Y.png"),
                        DirectionMask.LEFT | DirectionMask.RIGHT => GetCachedImage("Assets/Map/roads/Road_Stop_X.png"),
                        _ => GetCachedImage("Assets/Map/roads/Road_Dot.png")
                    };
                }
            }

            if (_field.Content is Forest forest)
            {
                return GetCachedImage($"Assets/Map/forest/forest_{forest.TreeCount}.png");
            }

            return null;
        }
        
        private Bitmap? GetVehicleImage()//ha nem tudjuk melyik járművet kell frissíteni, pl ha változik a pálya, vagy mentés betöltésekor
        {

            if (Engine is null || Engine.PlayerVehicles.OwnedVehicles is null) { return null; }
            foreach (var v in Engine.PlayerVehicles.OwnedVehicles)
            {
                if (v.Route is not null && v.Stops.Count >= 2 && v.Route.Count != 0 && v.X == X && v.Y == Y) {
                    string v_name = "Bus_1";//Bus_1 jelenik meg ha valami hiba tortenik
                    if (v is Truck_Res1)
                    {
                        v_name = "Truck_Resource_1";
                    }
                    if (v is Truck_Res2)
                    {
                        v_name = "Truck_Resource_2";
                    }
                    if (v is Truck_Prod1)
                    {
                        v_name = "Truck_Product_1";
                    }
                    if (v is Truck_Prod2)
                    {
                        v_name = "Truck_Product_2";
                    }
                    if (v is Bus1)
                    {
                        v_name = "Bus_1";
                    }
                    if (v is Bus2)
                    {
                        v_name = "Bus_2";
                    }
                    switch (v.Heading)
                    {
                        case Directions.LEFT:
                            switch (v.LastHeading)
                            {
                                case Directions.LEFT: return GetCachedImage($"Assets/Vehicles/{v_name}/Left.png");
                                case Directions.UP: return GetCachedImage($"Assets/Vehicles/{v_name}/Top_Right.png");
                                case Directions.DOWN: return GetCachedImage($"Assets/Vehicles/{v_name}/Top_Left.png");
                                case Directions.RIGHT: return GetCachedImage($"Assets/Vehicles/{v_name}/Up.png");
                            }
                            break;
                        case Directions.RIGHT:
                            switch (v.LastHeading)
                            {
                                case Directions.LEFT: return GetCachedImage($"Assets/Vehicles/{v_name}/Up.png");
                                case Directions.UP: return GetCachedImage($"Assets/Vehicles/{v_name}/Bottom_Right.png");
                                case Directions.DOWN: return GetCachedImage($"Assets/Vehicles/{v_name}/Bottom_Left.png");
                                case Directions.RIGHT: return GetCachedImage($"Assets/Vehicles/{v_name}/Right.png");
                            }
                            break;
                        case Directions.UP:
                            switch (v.LastHeading)
                            {
                                case Directions.LEFT: return GetCachedImage($"Assets/Vehicles/{v_name}/Top_Right.png");
                                case Directions.UP: return GetCachedImage($"Assets/Vehicles/{v_name}/Up.png");
                                case Directions.DOWN: return GetCachedImage($"Assets/Vehicles/{v_name}/Right.png");
                                case Directions.RIGHT: return GetCachedImage($"Assets/Vehicles/{v_name}/Bottom_Right.png");
                            }
                            break;
                        case Directions.DOWN:
                            switch (v.LastHeading)
                            {
                                case Directions.LEFT: return GetCachedImage($"Assets/Vehicles/{v_name}/Top_Left.png");
                                case Directions.UP: return GetCachedImage($"Assets/Vehicles/{v_name}/Left.png");
                                case Directions.DOWN: return GetCachedImage($"Assets/Vehicles/{v_name}/Down.png");
                                case Directions.RIGHT: return GetCachedImage($"Assets/Vehicles/{v_name}/Bottom_Left.png");
                            }
                             break;
                    }
                }
                
            }
            return null;
        }
        private Bitmap? GetVehicleImage(Vehicle v)//Overload, ha tudjuk melyik járművet kell frissíteni, pl mozgás esetén
        {
            if (v is null) return GetVehicleImage();

            //if (Engine is null || Engine.PlayerVehicles.OwnedVehicles is null) { return null; }
            if (v.Route is not null && v.Stops.Count >= 2 && v.Route.Count != 0 && v.X == X && v.Y == Y)
            {
                string v_name = "Bus_1";//Bus_1 jelenik meg ha valami hiba tortenik
                if (v is Truck_Res1)
                {
                    v_name = "Truck_Resource_1";
                }
                if (v is Truck_Res2)
                {
                    v_name = "Truck_Resource_2";
                }
                if (v is Truck_Prod1)
                {
                    v_name = "Truck_Product_1";
                }
                if (v is Truck_Prod2)
                {
                    v_name = "Truck_Product_2";
                }
                if (v is Bus1)
                {
                    v_name = "Bus_1";
                }
                if (v is Bus2)
                {
                    v_name = "Bus_2";
                }
                switch (v.Heading)
                {
                    case Directions.LEFT:
                        switch (v.LastHeading)
                        {
                            case Directions.LEFT: return GetCachedImage($"Assets/Vehicles/{v_name}/Left.png");
                            case Directions.UP: return GetCachedImage($"Assets/Vehicles/{v_name}/Top_Right.png");
                            case Directions.DOWN: return GetCachedImage($"Assets/Vehicles/{v_name}/Top_Left.png");
                            case Directions.RIGHT: return GetCachedImage($"Assets/Vehicles/{v_name}/Up.png");
                        }
                        break;
                    case Directions.RIGHT:
                        switch (v.LastHeading)
                        {
                            case Directions.LEFT: return GetCachedImage($"Assets/Vehicles/{v_name}/Down.png");
                            case Directions.UP: return GetCachedImage($"Assets/Vehicles/{v_name}/Bottom_Right.png");
                            case Directions.DOWN: return GetCachedImage($"Assets/Vehicles/{v_name}/Bottom_Left.png");
                            case Directions.RIGHT: return GetCachedImage($"Assets/Vehicles/{v_name}/Right.png");
                        }
                        break;
                    case Directions.UP:
                        switch (v.LastHeading)
                        {
                            case Directions.LEFT: return GetCachedImage($"Assets/Vehicles/{v_name}/Top_Right.png");
                            case Directions.UP: return GetCachedImage($"Assets/Vehicles/{v_name}/Up.png");
                            case Directions.DOWN: return GetCachedImage($"Assets/Vehicles/{v_name}/Right.png");
                            case Directions.RIGHT: return GetCachedImage($"Assets/Vehicles/{v_name}/Bottom_Right.png");
                        }
                        break;
                    case Directions.DOWN:
                        switch (v.LastHeading)
                        {
                            case Directions.LEFT: return GetCachedImage($"Assets/Vehicles/{v_name}/Top_Left.png");
                            case Directions.UP: return GetCachedImage($"Assets/Vehicles/{v_name}/Left.png");
                            case Directions.DOWN: return GetCachedImage($"Assets/Vehicles/{v_name}/Down.png");
                            case Directions.RIGHT: return GetCachedImage($"Assets/Vehicles/{v_name}/Bottom_Left.png");
                        }
                        break;
                }

            }
            return null;
        }
        private Bitmap? GetTrafficLightImage()
        {
            if (_field.Content is not Road road || road.TrafficLight == null)
                return null;

            var dir = road.TrafficLight.CurrentGreen;

            switch (dir)
            {
                case Directions.UP: return GetCachedImage("Assets/Map/lights/Traffic_Light_Up.png");
                case Directions.DOWN: return GetCachedImage("Assets/Map/lights/Traffic_Light_Down.png");
                case Directions.RIGHT: return GetCachedImage("Assets/Map/lights/Traffic_Light_Right.png");
                case Directions.LEFT: return GetCachedImage("Assets/Map/lights/Traffic_Light_Left.png");
                default: return null;
            }
        }

        public void UpdateImage()
        {
            OnPropertyChanged(nameof(BaseImage));
            OnPropertyChanged(nameof(OverlayImage));
            OnPropertyChanged(nameof(VehicleImage));
            OnPropertyChanged(nameof(VehicleImage2));
            OnPropertyChanged(nameof(TrafficLightImage));
        }
    }
}
