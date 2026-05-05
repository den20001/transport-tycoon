using Avalonia.Media.Imaging;
using Avalonia.Platform;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;
using TTC;

namespace TTC_MAIN.ViewModels
{
    public partial class FieldViewModel : ViewModelBase
    {
        private readonly Field _field;
        private const int CellSize = 40; // px
        public Bitmap BaseImage  => GetBaseImage();
        public Bitmap? OverlayImage => GetOverlayImage();

        public Bitmap? TrafficLightImage => GetTrafficLightImage();        

        public FieldViewModel(Field field)
        {
            _field = field;
        }

        // Canvas.Left és Canvas.Top beállításához
        public double PixelX => _field.X * CellSize;
        public double PixelY => _field.Y * CellSize;

        public int LogicalX => _field.GetX();
        public int LogicalY => _field.GetY();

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
            OnPropertyChanged(nameof(TrafficLightImage));
        }
    }
}
