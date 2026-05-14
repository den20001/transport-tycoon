using CommunityToolkit.Mvvm.ComponentModel;
using System;
using TTC;

namespace TTC_MAIN.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        [ObservableProperty]
        private ViewModelBase _currentView = null!;

        public MainViewModel? ActiveGame { get; set; }

        public MainWindowViewModel()
        {
            NavigateToMenu();
        }

        public void NavigateToGame(string mapPath)
        {
            // Előző futó játék és UI mezőinek teljes leiratkoztatása
            ActiveGame?.Cleanup();

            ActiveGame = new MainViewModel(mapPath, this);
            CurrentView = ActiveGame;
        }

        public void NavigateBackToGame()
        {
            if (ActiveGame != null)
            {
                CurrentView = ActiveGame;
            }
        }

        public void NavigateToLoadedGame(GameEngine loadedEngine)
        {
            // Előző futó játék és UI mezőinek teljes leiratkoztatása
            ActiveGame?.Cleanup();

            ActiveGame = new MainViewModel(loadedEngine, this);
            CurrentView = ActiveGame;
        }

        public void NavigateToMenu()
        {
            CurrentView = new MainMenuViewModel(this);
        }
    }
}