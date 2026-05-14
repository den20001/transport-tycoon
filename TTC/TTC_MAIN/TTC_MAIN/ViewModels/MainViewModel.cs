using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Avalonia.Input;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TTC;

namespace TTC_MAIN.ViewModels;

public enum ToolMode
{
    None,
    BuildRoad,
    BuildStop,
    Bulldozer,
    TrafficLight,
    TerraformerUp,
    TerraformerDown,
    RouteSelect
}

public partial class MainViewModel : ViewModelBase
{
    public ObservableCollection<FieldViewModel> MapFields { get; }

    public new GameEngine Engine { get; set; }

    private readonly MainWindowViewModel _navigator;
    private const int CellSize = 40; // px

    public bool IsRoadToolActive => ActiveTool == ToolMode.BuildRoad;
    public bool IsStopToolActive => ActiveTool == ToolMode.BuildStop;
    public bool IsBulldozerToolActive => ActiveTool == ToolMode.Bulldozer;
    public bool IsTrafficLightToolActive => ActiveTool == ToolMode.TrafficLight;
    public bool IsTerraformerUpToolActive => ActiveTool == ToolMode.TerraformerUp;
    public bool IsTerraformerDownToolActive => ActiveTool == ToolMode.TerraformerDown;

    public bool IsPauseActive => Engine.CurrentSpeed == GameSpeed.Pause;
    public bool IsStartActive => Engine.CurrentSpeed == GameSpeed.Normal;
    public bool IsSpeed2Active => Engine.CurrentSpeed == GameSpeed.Fast;
    public bool IsSpeed4Active => Engine.CurrentSpeed == GameSpeed.SuperFast;
    
    private Tuple<Vehicle, string>? _selectedVehicle;
    private int _resumeSpeed;
    private GameSpeed _previousSpeed;

    [ObservableProperty]
    private bool _isTrafficLightEditorOpen;

    public TrafficLight? SelectedTrafficLight { get; set; }

    public ObservableCollection<TrafficLightDirectionVM> SelectedTrafficLightDirections { get; } = new();
    public Tuple<Vehicle, string>? SelectedVehicle
    {
        get
        {
            return _selectedVehicle;
        }
        set
        {
            _selectedVehicle = value;
            OnPropertyChanged(nameof(SelectedVehicle));
            OnPropertyChanged(nameof(IsVehicleSelected));
            OnPropertyChanged(nameof(IsSellVehicleAvailable));
            OnPropertyChanged(nameof(IsMoveToGarageAvailable));
            OnPropertyChanged(nameof(IsRouteSelectionAvailable));
        }
    }
    public bool IsSellVehicleAvailable => SelectedVehicle != null && (SelectedVehicle.Item1.Stops.Count == 0);
    public bool IsMoveToGarageAvailable => SelectedVehicle != null && !(SelectedVehicle.Item1.Stops.Count == 0);
    public bool IsRouteSelectionAvailable => SelectedVehicle != null;
    private bool _isButtonPanelVisible = true;
    public bool IsButtonPanelVisible
    {
        get
        {
            return _isButtonPanelVisible;
        }
        set
        {
            _isButtonPanelVisible= value;
            OnPropertyChanged(nameof(IsButtonPanelVisible));
            OnPropertyChanged(nameof(IsRouteSelectionPanelVisible));

        }
    }
    public bool IsRouteSelectionPanelVisible
    {
        get
        {
            return !IsButtonPanelVisible;
        }
    }
    public bool IsVehicleSelected => SelectedVehicle is not null;

    [ObservableProperty]
    private double _mapWidth;

    [ObservableProperty]
    private double _mapHeight;

    // Ebből publikus CurrentBalance propertyt generál a fordító
    [ObservableProperty]
    private double _currentBalance;

    [ObservableProperty]
    private ToolMode _activeTool = ToolMode.None;

    [ObservableProperty]
    private string _gameTimeDisplay = "00:00";

    [ObservableProperty]
    private string _regionName = "Silicon Valley";

    public MainViewModel(string mapPath, MainWindowViewModel navigator)
    {
        _navigator = navigator;
        MapFields = new ObservableCollection<FieldViewModel>();

        Engine = new GameEngine(mapPath);
        CurrentBalance = Engine.Economy.Balance;
        Engine.GameAdvanced += Engine_GameAdvanced;
        Engine.ForestGrew += Engine_ForestGrew;
        Engine.RouteDone += Engine_RouteDone;

        InitializeFields();
    }

    public MainViewModel(GameEngine loadedEngine, MainWindowViewModel navigator)
    {
        _navigator = navigator;
        MapFields = new ObservableCollection<FieldViewModel>();

        Engine = loadedEngine;
        CurrentBalance = Engine.Economy.Balance;

        int hours = (int)Engine.InGameHours;
        int minutes = (int)((Engine.InGameHours - hours) * 60);
        GameTimeDisplay = $"{hours:D2}:{minutes:D2}";

        Engine.GameAdvanced += Engine_GameAdvanced;
        Engine.ForestGrew += Engine_ForestGrew;
        Engine.RouteDone += Engine_RouteDone;

        // Mezők felépítése (feliratkoznak a VehicleUpdated eseményre)
        var fieldsArray = Engine.GameMap.Fields;
        MapWidth = fieldsArray.GetLength(0) * CellSize;
        MapHeight = fieldsArray.GetLength(1) * CellSize;
        for (int x = 0; x < fieldsArray.GetLength(0); x++)
        {
            for (int y = 0; y < fieldsArray.GetLength(1); y++)
            {
                Field currentField = fieldsArray[x, y];
                if (currentField != null)
                {
                    MapFields.Add(new FieldViewModel(currentField));
                }
            }
        }

        // Alap képek frissítése
        foreach (var fieldVm in MapFields)
        {
            fieldVm.UpdateImage();
        }

        foreach (var vehicle in Engine.PlayerVehicles.OwnedVehicles)
        {
            vehicle.UpdateVehicle();
        }
    }

    private void InitializeFields()
    {
        var fieldsArray = Engine.GameMap.Fields;
        MapWidth = fieldsArray.GetLength(0) * CellSize;
        MapHeight = fieldsArray.GetLength(1) * CellSize;
        for (int x = 0; x < fieldsArray.GetLength(0); x++)
        {
            for (int y = 0; y < fieldsArray.GetLength(1); y++)
            {
                Field currentField = fieldsArray[x, y];
                if (currentField != null)
                {
                    MapFields.Add(new FieldViewModel(currentField));
                }
            }
        }
    }

    public void Cleanup()
    {
        if (Engine != null)
        {
            Engine.Cleanup();
        }

        foreach (var fieldVm in MapFields)
        {
            fieldVm.Cleanup();
        }
    }

    // [RelayCommand] attribútum, a Viewben SetSpeedCommand-ként használható
    [RelayCommand]
    private void SetSpeed(string speedParam)
    {
        if (int.TryParse(speedParam, out int speedMultiplier))
        {
            Engine.SetSpeed(speedMultiplier);
            _resumeSpeed = speedMultiplier;

            OnPropertyChanged(nameof(IsPauseActive));
            OnPropertyChanged(nameof(IsStartActive));
            OnPropertyChanged(nameof(IsSpeed2Active));
            OnPropertyChanged(nameof(IsSpeed4Active));
        }
    }

    [RelayCommand]
    private void SelectTool(string toolName)
    {
        switch (toolName){
            case "Road": ActiveTool = ToolMode.BuildRoad; break;
            case "Stop": ActiveTool = ToolMode.BuildStop; break;
            case "Bulldozer": ActiveTool = ToolMode.Bulldozer; break;
            case "TrafficLight": ActiveTool = ToolMode.TrafficLight; break;
            case "TerraformerUp": ActiveTool = ToolMode.TerraformerUp; break;
            case "TerraformerDown": ActiveTool = ToolMode.TerraformerDown; break;
            default: ActiveTool = ToolMode.None; break;
        }
    }

    [RelayCommand]
    private void HandleFieldClick(FieldViewModel clickedField)
    {
        if (clickedField == null) return;

        if (ActiveTool == ToolMode.BuildRoad)
        {
            Engine.BuildRoadAt(clickedField.X, clickedField.Y);
        }
        if (ActiveTool == ToolMode.BuildStop)
        {
            Engine.BuildStopAt(clickedField.X, clickedField.Y);
        }
        else if (ActiveTool == ToolMode.Bulldozer)
        {
            Engine.DeleteRoadAt(clickedField.X, clickedField.Y);
        }
        else if (ActiveTool == ToolMode.TrafficLight)
        {
            var field = Engine.GameMap.GetField(clickedField.X, clickedField.Y);

            if (field?.Content is Road road)
            {
                if (road.TrafficLight != null)
                {
                    OpenTrafficLightEditor(road.TrafficLight);
                }
                else
                {
                    Engine.TrafficLightAt(clickedField.X, clickedField.Y);
                }
            }
        }
        else if (ActiveTool == ToolMode.TerraformerUp)
        {
            Engine.TerraformingUpAt(clickedField.X, clickedField.Y);
        }
        else if (ActiveTool == ToolMode.TerraformerDown)
        {
            Engine.TerraformingDownAt(clickedField.X, clickedField.Y);
        }
        else if (ActiveTool == ToolMode.RouteSelect)
        {
            Engine.RouteAt(clickedField.X, clickedField.Y);
        }

        CurrentBalance = Engine.Economy.Balance;
        /* KISZEDTEM, MERT A TERRAFORMÁLÁSNÁL TÖBB DOLOG VÁLTOZIK MINT A KONKRÉT SZOMSZÉD
        var fieldsToUpdate = MapFields.Where(f =>
            Math.Abs(f.LogicalX - clickedField.LogicalX) <= 1 &&
            Math.Abs(f.LogicalY - clickedField.LogicalY) <= 1);

        foreach (var fieldVm in fieldsToUpdate)
        {
            fieldVm.UpdateImage();
        }
        */
        foreach (var fieldVm in MapFields)
        {
            fieldVm.UpdateImage();
        }
    }

    [RelayCommand]
    private void SaveGame()
    {
        Engine.Stop();
        try
        {
            // Jelenleg fix fájlnévre ment (később FileDialoggal bővíthető)
            SaveManager.SaveGame(Engine, "savegame.json");
            System.Diagnostics.Debug.WriteLine("Sikeres mentés!");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Hiba mentéskor: " + ex.Message);
        }
        Engine.SetSpeed(_resumeSpeed);
    }

    private void OpenTrafficLightEditor(TrafficLight light)
    {
        SelectedTrafficLight = light;
        SelectedTrafficLightDirections.Clear();

        foreach (var dir in light.GetAllowedDirections())
        {
            SelectedTrafficLightDirections.Add(new TrafficLightDirectionVM
            {
                Direction = dir,
                Interval = light.GetInterval(dir)
            });
        }
        _previousSpeed = Engine.CurrentSpeed;
        Engine.Stop(); // pause
        IsTrafficLightEditorOpen = true;
    }

    [RelayCommand]
    private void CloseTrafficLightEditor()
    {
        IsTrafficLightEditorOpen = false;
        Engine.SetSpeed((int) _previousSpeed); // resume
    }

    [RelayCommand]
    private void SaveTrafficLight()
    {
        if (SelectedTrafficLight == null) return;

        foreach (var item in SelectedTrafficLightDirections)
        {
            SelectedTrafficLight.ChangeInterval(item.Direction, item.Interval);
        }

        CloseTrafficLightEditor();
    }

    [RelayCommand]
    private void GoHome()
    {
        Engine.Stop();
        _navigator.NavigateToMenu();
    }

    [RelayCommand]
    private void RouteSelection()
    {
        Engine.Stop();
        ActiveTool = ToolMode.RouteSelect;
        ToggleGarage();
        IsButtonPanelVisible = false;
        Engine.NewRoute(SelectedVehicle!.Item1);
    }

    [ObservableProperty]
    private bool _isGarageOpen = false;

    public ObservableCollection<Tuple<Vehicle, string>> FleetDisplay { get; } = new ObservableCollection<Tuple<Vehicle, string>>();


    [RelayCommand]
    private void ToggleGarage()
    {
        IsGarageOpen = !IsGarageOpen;
        if (IsGarageOpen)
        {
            UpdateFleetDisplay();
        }
    }

    [RelayCommand]
    private void BuyVehicle(string modelName)
    {
        // XAML-ből Enum-má a kapott stringet
        if (Enum.TryParse<VehicleModel>(modelName, out var model))
        {
            var newVehicle = Engine.PlayerVehicles.BuyVehicle(model, Engine.Economy);

            if (newVehicle != null)
            {
                CurrentBalance = Engine.Economy.Balance;
                UpdateFleetDisplay();

                // TODO: járművet a  térképre heylezni
                System.Diagnostics.Debug.WriteLine($"{modelName} megvásárolva!");
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("Nincs elég pénzed a járműre!");
            }
        }
    }

    [RelayCommand]
    private void SellVehicle()
    {
        Engine.SellVehicle(SelectedVehicle.Item1);
        CurrentBalance = Engine.Economy.Balance;
        UpdateFleetDisplay();
    }
    [RelayCommand]
    private void MoveToGarage()
    {
        if (SelectedVehicle != null)
        {
            SelectedVehicle.Item1.MoveToGarage();
            UpdateFleetDisplay();
        }
    }

    [RelayCommand]
    public void OnEscape()
    {
        if (IsGarageOpen)
        {
            ToggleGarage();
        }
        ActiveTool = ToolMode.None;
        IsButtonPanelVisible = true;
    }
    private void UpdateFleetDisplay()
    {
        FleetDisplay.Clear();
        foreach (var vehicle in Engine.PlayerVehicles.OwnedVehicles)
        {
            string vehicle_name = "";
            switch (vehicle.GetType().Name)
            {
                case "Truck_Res1":
                    vehicle_name = "Nyersanyag Kamion 1"; break;
                case "Truck_Res2":
                    vehicle_name = "Nyersanyag Kamion 2"; break;
                case "Truck_Prod1":
                    vehicle_name = "Áruszállító Kamion 1"; break;
                case "Truck_Prod2":
                    vehicle_name = "Áruszállító Kamion 2"; break;
                case "Bus1":
                    vehicle_name = "Kisbusz"; break;
                case "Bus2":
                    vehicle_name = "Nagybusz"; break;
                default: vehicle_name = vehicle.GetType().Name; break;
            }
            FleetDisplay.Add(new Tuple<Vehicle, string>(vehicle,$"{ vehicle_name} {vehicle.IsInService}"));
        }
    }

    private void Engine_GameAdvanced(object? sender, double deltaTime)
    {
        // grafikus szál
        Dispatcher.UIThread.Post(() =>
        {
            int hours = (int)Engine.InGameHours;
            int minutes = (int)((Engine.InGameHours - hours) * 60);

            GameTimeDisplay = $"{hours:D2}:{minutes:D2}";

            CurrentBalance = Engine.Economy.Balance;

            //Lámpák változtatása
            foreach (var fieldVM in MapFields)
            {
                fieldVM.UpdateImage();
            }

            // TODO: járművek mozgatásának frissítése itt
        });
    }

    private void Engine_ForestGrew(object? sender, Field e)
    {
        Dispatcher.UIThread.Post(() =>
        {
            var fieldVm = MapFields.FirstOrDefault(f => f.X == e.GetX() && f.Y == e.GetY());

            fieldVm?.UpdateImage();
        });
    }
    private void Engine_RouteDone(object? sender, EventArgs e)
    {
        Engine.SetSpeed(_resumeSpeed);
        ActiveTool = ToolMode.None;
        IsButtonPanelVisible = true;
    }

    partial void OnActiveToolChanged(ToolMode value)
    {
        OnPropertyChanged(nameof(IsRoadToolActive));
        OnPropertyChanged(nameof(IsStopToolActive));
        OnPropertyChanged(nameof(IsBulldozerToolActive));
        OnPropertyChanged(nameof(IsTrafficLightToolActive));
        OnPropertyChanged(nameof(IsTerraformerUpToolActive));
        OnPropertyChanged(nameof(IsTerraformerDownToolActive));
    }
}
