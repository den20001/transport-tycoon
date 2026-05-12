using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace TTC.Persistence
{
    public class GameSaveData
    {
        public string BaseMapPath { get; set; } = "";
        public double Balance { get; set; }
        public double Costs { get; set; }
        public double InGameHours { get; set; }

        public List<FieldSaveData> Fields { get; set; } = new();
        public List<VehicleSaveData> Vehicles { get; set; } = new();
    }

    public class FieldSaveData
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Height { get; set; }
        public string ContentType { get; set; } = ""; // "Empty", "Road", "Forest"

        // Erdő adatok
        public int ForestTreeCount { get; set; }

        // Út adatok
        public DirectionMask Connections { get; set; }
        public bool IsStop { get; set; }
        public bool IsCityRoad { get; set; }

        // Lámpa adatok
        public List<TrafficLightSaveData> TrafficLights { get; set; } = new();
    }

    public class TrafficLightSaveData
    {
        public Directions Direction { get; set; }
        public double Interval { get; set; }
    }

    public class VehicleSaveData
    {
        public string ModelType { get; set; } = "";
        public string CargoType { get; set; } = "";
        public double FillLevel { get; set; }
        public Directions LastHeading { get; set; }

        // Csak a megállók koordinátáit mentjük
        public List<Coordinate> Stops { get; set; } = new();
        public int NextStopIndex { get; set; }
    }

    public class Coordinate
    {
        public int X { get; set; }
        public int Y { get; set; }
    }
}