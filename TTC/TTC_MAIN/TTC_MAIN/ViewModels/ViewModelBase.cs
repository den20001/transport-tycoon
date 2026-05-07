using CommunityToolkit.Mvvm.ComponentModel;
using TTC;

namespace TTC_MAIN.ViewModels;

public class ViewModelBase : ObservableObject
{
    private static GameEngine? _engine;
    protected static GameEngine? Engine => _engine;
}