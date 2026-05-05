using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TTC_MAIN.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        [ObservableProperty]
        private ViewModelBase _currentView;

        public MainWindowViewModel()
        {
            // Az elején automatikusan a map1 töltődik be
            //NavigateToGame("Assets/Maps/map1.txt");
            CurrentView = new MainMenuViewModel(this);
        }

        public void NavigateToGame(string mapPath)
        {
            CurrentView = new MainViewModel(mapPath, this);
        }

        public void NavigateToMenu()
        {
            CurrentView = new MainMenuViewModel(this);
        }
    }
}
