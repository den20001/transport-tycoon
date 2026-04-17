using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TTC_MAIN.ViewModels
{
    public partial class MainMenuViewModel : ViewModelBase
    {
        private readonly MainWindowViewModel _navigator;

        public MainMenuViewModel(MainWindowViewModel navigator)
        {
            _navigator = navigator;
        }

        [RelayCommand]
        private void StartMap1()
        {
            _navigator.NavigateToGame("Assets/Maps/map1.txt");
        }

        [RelayCommand]
        private void StartMap2()
        {
            _navigator.NavigateToGame("Assets/Maps/map2.txt");
        }

        [RelayCommand]
        private void LoadGame()
        {
            // TODO: Megnyitni egy fájlválasztó ablakot, vagy betölteni a savegame.json-t
            System.Diagnostics.Debug.WriteLine("Betöltés gomb megnyomva!");
        }
    }
}
