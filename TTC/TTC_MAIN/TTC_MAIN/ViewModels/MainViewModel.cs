using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using TTC;

namespace TTC_MAIN.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    public ObservableCollection<VehicleViewModel> Vehicles { get; }
    public ObservableCollection<FieldViewModel> MapFields { get; }
    private readonly GameEngine _engine;
    private const int CellSize = 40; // px

    
    [ObservableProperty]
    private double _mapWidth;

    [ObservableProperty]
    private double _mapHeight;

    // Ebből publikus CurrentBalance propertyt generál a fordító
    [ObservableProperty]
    private double _currentBalance;

    public MainViewModel()
    {
        Vehicles = new ObservableCollection<VehicleViewModel>();
        MapFields = new ObservableCollection<FieldViewModel>();

        _engine = new GameEngine("Assets/Maps/map1.txt");
        CurrentBalance = _engine.Economy.Balance;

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
        }
    }

    [RelayCommand]
    private void BuildRoad(FieldViewModel clickedField)
    {
        if (clickedField == null) return;

        _engine.BuildRoadAt(clickedField.LogicalX, clickedField.LogicalY);

        foreach (var fieldVm in MapFields)
        {
            fieldVm.UpdateImage();
        }
    }
}
