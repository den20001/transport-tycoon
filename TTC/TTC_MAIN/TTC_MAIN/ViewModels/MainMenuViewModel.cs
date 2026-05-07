using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TTC;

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
            if (_navigator.ActiveGame != null)
            {
                _navigator.NavigateBackToGame();
            }
            else
            {
                _navigator.NavigateToGame("Assets/Maps/map1.txt");
            }
        }

        [RelayCommand]
        private void StartMap2()
        {
            _navigator.NavigateToGame("Assets/Maps/map2.txt");
        }

        [RelayCommand]
        private void SaveGame()
        {
            var engine = _navigator.ActiveGame?.Engine;
            if (engine != null)
            {
                try
                {
                    SaveManager.SaveGame(engine, "savegame.json");
                    System.Diagnostics.Debug.WriteLine("Sikeres mentés!");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Hiba: " + ex.Message);
                }
            }
        }

        [RelayCommand]
        private void LoadGame()
        {
            try
            {
                var loadedEngine = SaveManager.LoadGame("savegame.json");
                _navigator.NavigateToLoadedGame(loadedEngine);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Hiba: " + ex.Message);
            }
        }
    }
}
