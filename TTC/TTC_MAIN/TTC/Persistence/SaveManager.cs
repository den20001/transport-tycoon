using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using TTC.Persistence;

namespace TTC
{
    public static class SaveManager
    {
        public static void SaveGame(GameEngine engine, string filePath)
        {
            var saveData = new GameSaveData
            {
                BaseMapPath = engine.BaseMapPath,
                Balance = engine.Economy.Balance,
                Costs = engine.Economy.Costs,
                InGameHours = engine.InGameHours
            };

            int width = engine.GameMap.Fields.GetLength(0);
            int height = engine.GameMap.Fields.GetLength(1);

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    Field? field = engine.GameMap.GetField(x, y);
                    if (field == null) continue;

                    if (field.Content is City || field.Content is Factory) continue;

                    var fData = new FieldSaveData { X = x, Y = y, Height = field.Height };

                    if (field.Content == null) fData.ContentType = "Empty";
                    else if (field.Content is Forest forest)
                    {
                        fData.ContentType = "Forest";
                        fData.ForestTreeCount = forest.TreeCount;
                    }
                    else if (field.Content is Road road)
                    {
                        fData.ContentType = "Road";
                        fData.Connections = road.Connections;
                        fData.IsStop = road.IsStop;
                        fData.IsCityRoad = road.IsCityRoad;

                        if (road.TrafficLight != null)
                        {
                            foreach (var dir in road.TrafficLight.GetAllowedDirections())
                            {
                                fData.TrafficLights.Add(new TrafficLightSaveData
                                {
                                    Direction = dir,
                                    Interval = road.TrafficLight.GetInterval(dir)
                                });
                            }
                        }
                    }

                    saveData.Fields.Add(fData);
                }
            }

            foreach (var vehicle in engine.PlayerVehicles.OwnedVehicles)
            {
                var vData = new VehicleSaveData();
                vehicle.ExportState(vData);
                saveData.Vehicles.Add(vData);
            }

            var options = new JsonSerializerOptions { WriteIndented = true, Converters = { new JsonStringEnumConverter() } };
            string json = JsonSerializer.Serialize(saveData, options);
            File.WriteAllText(filePath, json);
        }

        public static GameEngine LoadGame(string filePath)
        {
            if (!File.Exists(filePath)) throw new FileNotFoundException("Mentés nem található!");

            var options = new JsonSerializerOptions { Converters = { new JsonStringEnumConverter() } };
            var saveData = JsonSerializer.Deserialize<GameSaveData>(File.ReadAllText(filePath), options)
                           ?? throw new InvalidDataException("Hibás vagy üres mentésfájl.");

            GameEngine engine = new GameEngine(saveData.BaseMapPath ?? throw new InvalidDataException("Mentés hiányos: BaseMapPath."));

            try
            {
                engine.LoadTime(saveData.InGameHours);
                engine.Economy.LoadState(saveData.Balance, saveData.Costs);

                foreach (var fData in saveData.Fields ?? Enumerable.Empty<FieldSaveData>())
                {
                    Field? field = engine.GameMap.GetField(fData.X, fData.Y);
                    if (field == null) continue;

                    if (field.Height != fData.Height) field.ChangeHeight(fData.Height - field.Height);

                    if (fData.ContentType == "Empty") field.Content = null;
                    else if (fData.ContentType == "Forest")
                    {
                        field.Content = new Forest(fData.ForestTreeCount);
                    }
                    else if (fData.ContentType == "Road")
                    {
                        var road = new Road(fData.Connections) { IsStop = fData.IsStop, IsCityRoad = fData.IsCityRoad };
                        if (fData.TrafficLights != null && fData.TrafficLights.Count > 0)
                        {
                            var light = new TrafficLight(fData.TrafficLights.Select(t => t.Direction).ToList());
                            foreach (var lData in fData.TrafficLights) light.ChangeInterval(lData.Direction, lData.Interval);
                            road.SetTrafficLight(light);
                            road.HasTrafficLight = true;
                        }
                        field.Content = road;
                    }
                }

                engine.UpdateRoadConnections(engine.GameMap);

                // Járművek importálása közvetlenül a kimentett útvonallal és haladási fázissal
                foreach (var vData in saveData.Vehicles ?? Enumerable.Empty<VehicleSaveData>())
                {
                    if (Enum.TryParse<VehicleModel>(vData.ModelType, out var model))
                    {
                        Vehicle vehicle = engine.PlayerVehicles.AddLoadedVehicle(model);
                        vehicle.ImportState(vData, engine.GameMap);
                    }
                }

                return engine;
            }
            catch
            {
                engine.Cleanup();
                throw;
            }
        }
    }
}