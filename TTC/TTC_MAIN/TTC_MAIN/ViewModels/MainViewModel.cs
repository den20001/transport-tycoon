using System;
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
    TerraformerDown
}

public partial class MainViewModel : ViewModelBase
{
    public ObservableCollection<VehicleViewModel> Vehicles { get; }
    public ObservableCollection<FieldViewModel> MapFields { get; }
    private readonly GameEngine _engine;
    private readonly MainWindowViewModel _navigator;
    private const int CellSize = 40; // px

    public bool IsRoadToolActive => ActiveTool == ToolMode.BuildRoad;
    public bool IsStopToolActive => ActiveTool == ToolMode.BuildStop;
    public bool IsBulldozerToolActive => ActiveTool == ToolMode.Bulldozer;
    public bool IsTrafficLightToolActive => ActiveTool == ToolMode.TrafficLight;
    public bool IsTerraformerUpToolActive => ActiveTool == ToolMode.TerraformerUp;
    public bool IsTerraformerDownToolActive => ActiveTool == ToolMode.TerraformerDown;

    public bool IsPauseActive => _engine.CurrentSpeed == GameSpeed.Pause;
    public bool IsStartActive => _engine.CurrentSpeed == GameSpeed.Normal;
    public bool IsSpeed2Active => _engine.CurrentSpeed == GameSpeed.Fast;
    public bool IsSpeed4Active => _engine.CurrentSpeed == GameSpeed.SuperFast;

    private GameSpeed _previousSpeed;

    [ObservableProperty]
    private bool _isTrafficLightEditorOpen;

    public TrafficLight? SelectedTrafficLight { get; set; }

    public ObservableCollection<TrafficLightDirectionVM> SelectedTrafficLightDirections { get; }
    = new();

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

        Vehicles = new ObservableCollection<VehicleViewModel>();
        MapFields = new ObservableCollection<FieldViewModel>();

        _engine = new GameEngine(mapPath);
        CurrentBalance = _engine.Economy.Balance;
        _engine.GameAdvanced += Engine_GameAdvanced;
        _engine.ForestGrew += Engine_ForestGrew;

        var fieldsArray = _engine.GameMap.Fields;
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

    // [RelayCommand] attribútum, a Viewben SetSpeedCommand-ként használható
    [RelayCommand]
    private void SetSpeed(string speedParam)
    {
        if (int.TryParse(speedParam, out int speedMultiplier))
        {
            _engine.SetSpeed(speedMultiplier);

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
            _engine.BuildRoadAt(clickedField.LogicalX, clickedField.LogicalY);
        }
        if (ActiveTool == ToolMode.BuildStop)
        {
            _engine.BuildStopAt(clickedField.LogicalX, clickedField.LogicalY);
        }
        else if (ActiveTool == ToolMode.Bulldozer)
        {
            _engine.DeleteRoadAt(clickedField.LogicalX, clickedField.LogicalY);
        }
        else if (ActiveTool == ToolMode.TrafficLight)
        {
            var field = _engine.GameMap.GetField(clickedField.LogicalX, clickedField.LogicalY);

            if (field?.Content is Road road)
            {
                if (road.TrafficLight != null)
                {
                    OpenTrafficLightEditor(road.TrafficLight);
                }
                else
                {
                    _engine.TrafficLightAt(clickedField.LogicalX, clickedField.LogicalY);
                }
            }
        }
        else if (ActiveTool == ToolMode.TerraformerUp)
        {
            _engine.TerraformingUpAt(clickedField.LogicalX, clickedField.LogicalY);
        }
        else if (ActiveTool == ToolMode.TerraformerDown)
        {
            _engine.TerraformingDownAt(clickedField.LogicalX, clickedField.LogicalY);
        }

        CurrentBalance = _engine.Economy.Balance;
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
        _previousSpeed = _engine.CurrentSpeed;
        _engine.Stop(); // pause
        IsTrafficLightEditorOpen = true;
    }

    [RelayCommand]
    private void CloseTrafficLightEditor()
    {
        IsTrafficLightEditorOpen = false;
        _engine.SetSpeed((int) _previousSpeed); // resume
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
        _engine.Stop();
        _navigator.NavigateToMenu();
    }

    [RelayCommand]
    private void SaveGame()
    {
        // TODO: A GameEngine állapotának kimentése (pl JSON)
        System.Diagnostics.Debug.WriteLine("Mentés folyamatban...");
    }

    [ObservableProperty]
    private bool _isGarageOpen = false;

    public ObservableCollection<string> FleetDisplay { get; } = new ObservableCollection<string>();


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
            var newVehicle = _engine.PlayerVehicles.BuyVehicle(model, _engine.Economy);

            if (newVehicle != null)
            {
                CurrentBalance = _engine.Economy.Balance;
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

    private void UpdateFleetDisplay()
    {
        FleetDisplay.Clear();
        foreach (var vehicle in _engine.PlayerVehicles.OwnedVehicles)
        {
            FleetDisplay.Add($"{vehicle.GetType().Name} (Kapacitás: {vehicle.Capacity})");
        }
    }

    private void Engine_GameAdvanced(object? sender, double deltaTime)
    {
        // grafikus szál
        Dispatcher.UIThread.Post(() =>
        {
            int hours = (int)_engine.InGameHours;
            int minutes = (int)((_engine.InGameHours - hours) * 60);

            GameTimeDisplay = $"{hours:D2}:{minutes:D2}";

            CurrentBalance = _engine.Economy.Balance;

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
            var fieldVm = MapFields.FirstOrDefault(f => f.LogicalX == e.GetX() && f.LogicalY == e.GetY());

            fieldVm?.UpdateImage();
        });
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
