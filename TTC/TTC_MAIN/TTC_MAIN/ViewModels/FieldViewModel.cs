using Avalonia.Media.Imaging;
using Avalonia.Platform;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TTC;

namespace TTC_MAIN.ViewModels
{
    public partial class FieldViewModel : ViewModelBase
    {
        private readonly Field _field;
        private const int CellSize = 40; // px
        public Bitmap CellImage => GetImageForField();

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
        private Bitmap GetImageForField()
        {
            if (_field.Content == null)
            {
                if (_field.Direction.HasValue) // lejtős
                {
                    string dirFolder = _field.Direction.Value.ToString().ToLower();

                    int topHeight = _field.Height + (_field.Difference ?? 1);

                    return GetCachedImage($"Assets/Map/grass/slope/{dirFolder}/Slope_{_field.Height}_{topHeight}.png");
                }
                else // vízszintes 
                {
                    return GetCachedImage($"Assets/Map/grass/flat/flat{_field.Height}.png");
                }
            }

            if (_field.Content is City city)
            {
                if (city.CityFieldType == CityField.Empty)
                    return GetCachedImage("Assets/Map/city/Empty.png");

                if (city.CityFieldType == CityField.House)
                    return GetCachedImage("Assets/Map/city/House.png");

                if (city.CityFieldType == CityField.Pond)
                    return GetCachedImage("Assets/Map/city/Pond.png");
            }

            if (_field.Content is Factory factory)
            {
                if (factory.Type == FactoryType.Forestry)
                    return GetCachedImage("Assets/Map/factory/forestry.png");

                if (factory.Type == FactoryType.Iron)
                    return GetCachedImage("Assets/Map/factory/iron_factory.png");

                if (factory.Type == FactoryType.Mine)
                    return GetCachedImage("Assets/Map/factory/mine.png");

                if (factory.Type == FactoryType.Paper)
                    return GetCachedImage("Assets/Map/factory/paper_factory.png");

                if (factory.Type == FactoryType.Steel)
                    return GetCachedImage("Assets/Map/factory/steel_factory.png");
            }

            // Út | DirectionMask
            if (_field.Content is Road road)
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
                    DirectionMask.UP => GetCachedImage("Assets/Map/roads/Road_Up_Down.png"), // külön zsákutca kép?
                    DirectionMask.DOWN => GetCachedImage("Assets/Map/roads/Road_Up_Down.png"),
                    DirectionMask.LEFT => GetCachedImage("Assets/Map/roads/Road_Left_Right.png"),
                    DirectionMask.RIGHT => GetCachedImage("Assets/Map/roads/Road_Left_Right.png"),

                    // Alapértelmezett (Ha valamiért nincs bekötve sehova, pl építés alatt)?
                    _ => GetCachedImage("Assets/Map/roads/Junction.png")
                };
            }

            if(_field.Content is Forest forest)
            {
                if(forest.TreeCount == 1)
                    return GetCachedImage("Assets/Map/forest/forest_1.png");
                if (forest.TreeCount == 2)
                    return GetCachedImage("Assets/Map/forest/forest_2.png");
                if (forest.TreeCount == 3)
                    return GetCachedImage("Assets/Map/forest/forest_3.png");
                if (forest.TreeCount == 4)
                    return GetCachedImage("Assets/Map/forest/forest_4.png");
            }

            // Biztonsági tartalék, ha valami ismeretlen dolog lenne a mezőn
            return GetCachedImage("Assets/Map/flat/flat1.png");
        }

        public void UpdateImage()
        {
            OnPropertyChanged(nameof(CellImage));
        }
    }
}
