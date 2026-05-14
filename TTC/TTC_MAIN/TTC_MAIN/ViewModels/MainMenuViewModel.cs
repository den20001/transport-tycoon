using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.Input;
using System;
using System.IO;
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

        public bool IsGameActive => _navigator.ActiveGame != null;

        [RelayCommand]
        private void ResumeGame()
        {
            _navigator.NavigateBackToGame();
        }

        [RelayCommand]
        private async Task StartNewGameAsync()
        {
            if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop && desktop.MainWindow != null)
            {
                var storageProvider = desktop.MainWindow.StorageProvider;
                string mapsDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "Maps");

                IStorageFolder? startFolder = null;
                if (Directory.Exists(mapsDir))
                {
                    startFolder = await storageProvider.TryGetFolderFromPathAsync(mapsDir);
                }

                var files = await storageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
                {
                    Title = "Pálya kiválasztása (Új Játék)",
                    AllowMultiple = false,
                    SuggestedStartLocation = startFolder,
                    FileTypeFilter = new[] { new FilePickerFileType("Térkép fájlok") { Patterns = new[] { "*.txt" } } }
                });

                Environment.CurrentDirectory = AppDomain.CurrentDomain.BaseDirectory;

                if (files.Count > 0)
                {
                    _navigator.NavigateToGame(files[0].Path.LocalPath);
                }
            }
        }

        [RelayCommand]
        private async Task SaveGameAsync()
        {
            var activeEngine = _navigator.ActiveGame?.Engine;
            if (activeEngine == null) return;

            if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop && desktop.MainWindow != null)
            {
                var storageProvider = desktop.MainWindow.StorageProvider;

                string savesDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "Maps", "Saves");
                Directory.CreateDirectory(savesDir);

                var startFolder = await storageProvider.TryGetFolderFromPathAsync(savesDir);

                var file = await storageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
                {
                    Title = "Játék mentése",
                    SuggestedFileName = $"mentes_{DateTime.Now:yyyyMMdd_HHmm}.json",
                    DefaultExtension = "json",
                    SuggestedStartLocation = startFolder,
                    FileTypeChoices = new[] { new FilePickerFileType("JSON Mentés") { Patterns = new[] { "*.json" } } }
                });

                Environment.CurrentDirectory = AppDomain.CurrentDomain.BaseDirectory;

                if (file != null)
                {
                    try
                    {
                        SaveManager.SaveGame(activeEngine, file.Path.LocalPath);
                        System.Diagnostics.Debug.WriteLine($"Sikeres mentés: {file.Path.LocalPath}");
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Hiba mentéskor: {ex.Message}");
                    }
                }
            }
        }

        [RelayCommand]
        private async Task LoadGameAsync()
        {
            if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop && desktop.MainWindow != null)
            {
                var storageProvider = desktop.MainWindow.StorageProvider;

                string savesDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "Maps", "Saves");
                Directory.CreateDirectory(savesDir);

                var startFolder = await storageProvider.TryGetFolderFromPathAsync(savesDir);

                var files = await storageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
                {
                    Title = "Játék betöltése",
                    AllowMultiple = false,
                    SuggestedStartLocation = startFolder,
                    FileTypeFilter = new[] { new FilePickerFileType("JSON Mentés") { Patterns = new[] { "*.json" } } }
                });

                Environment.CurrentDirectory = AppDomain.CurrentDomain.BaseDirectory;

                if (files.Count > 0)
                {
                    try
                    {
                        var loadedEngine = SaveManager.LoadGame(files[0].Path.LocalPath);

                        // Csak a sikeres JSON beolvasás után cleanup a korábbi játékra
                        _navigator.ActiveGame?.Cleanup();
                        _navigator.NavigateToLoadedGame(loadedEngine);
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Hiba betöltéskor: {ex.Message}");
                    }
                }
            }
        }
    }
}