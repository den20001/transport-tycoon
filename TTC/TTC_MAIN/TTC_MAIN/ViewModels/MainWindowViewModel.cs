using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TTC;

namespace TTC_MAIN.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        private MainViewModel? _activeGame;
        public MainViewModel? ActiveGame => _activeGame;
        public GameEngine? LastActiveEngine { get; set; }

        [ObservableProperty]
        private ViewModelBase _currentView = null!;

        public MainWindowViewModel()
        {
            // Az elején automatikusan a map1 töltődik be
            NavigateToGame("Assets/Maps/map1.txt");
        }

        public void NavigateToGame(string mapPath)
        {
            _activeGame = new MainViewModel(mapPath, this);
            CurrentView = _activeGame;
        }

        public void NavigateBackToGame()
        {
            if (_activeGame != null)
            {
                CurrentView = _activeGame;
            }
        }

        public void NavigateToMenu()
        {
            CurrentView = new MainMenuViewModel(this);
        }

        public void NavigateToLoadedGame(GameEngine loadedEngine)
        {
            _activeGame = new MainViewModel(loadedEngine, this);
            CurrentView = _activeGame;
        }
    }
}
