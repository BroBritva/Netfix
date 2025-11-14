using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.Input;
using Netfix.Core.Models;
using Netfix.Core.Services;
using Netfix.Core.Storage;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Netfix.ViewModels;

public class MainViewModel : ViewModelBase
{
    public ObservableCollection<AppEntry> Applications { get; } = new();
    public string TorStatusText
    {
        get
        {
            if (!TorManager.Instance.IsRunning)
                return "🔴 Включите сеть";

            if (!TorManager.CheckTorStatus())
                return "🟠 Сеть включена, но порт недоступен";

            return "🟢 Сеть активна";
        }
    }

    private readonly JsonStore store = new();

    public ICommand ToggleTorCommand => new RelayCommand(ToggleTor);
    public ICommand AddAppCommand => new AsyncRelayCommand(AddAppAsync);
    public ICommand LaunchSelectedCommand => new RelayCommand(LaunchSelected);
    public ICommand RemoveAppCommand => new RelayCommand<AppEntry>(RemoveApp);
    public ICommand ExitCommand => new RelayCommand(() =>
    {
        TorManager.Instance.StopTor();   // закрываем процесс Tor
        Environment.Exit(0);             // завершаем приложение
    });

    public MainViewModel()
    {
        

        foreach (var app in store.Load())
        {
            app.Icon = LoadIcon(app.Path);
            app.RemoveCommand = new RelayCommand(() => RemoveApp(app));
            Applications.Add(app);
        }
    }

    private void ToggleTor()
    {
        if (TorManager.Instance.IsRunning)
            TorManager.Instance.StopTor();
        else
            TorManager.Instance.StartTor();

        OnPropertyChanged(nameof(TorStatusText));
    }

    private async Task AddAppAsync()
    {
        var window = Avalonia.Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop
            ? desktop.MainWindow
            : null;

        if (window is null || window.StorageProvider is null)
            return;

        var files = await window.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Выбери приложение",
            AllowMultiple = false
        });

        if (files is { Count: > 0 })
        {
            var file = files[0];
            var name = Path.GetFileNameWithoutExtension(file.Name);

            var entry = new AppEntry(name, file.Path.LocalPath, true);
            entry.Icon = LoadIcon(file.Path.LocalPath);
            entry.IsRoutedThroughTor = false;
            entry.RemoveCommand = new RelayCommand(() => RemoveApp(entry));

            Applications.Add(entry);
            store.Save(Applications.ToList());
        }
    }

    private Bitmap? LoadIcon(string? path)
    {
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            return null;

        try
        {
            using var icon = System.Drawing.Icon.ExtractAssociatedIcon(path);
            if (icon == null)
                return null;

            using var bmp = icon.ToBitmap();
            using var ms = new MemoryStream();
            bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
            ms.Seek(0, SeekOrigin.Begin);

            return new Bitmap(ms);
        }
        catch
        {
            return null;
        }
    }

    private void LaunchSelected()
    {
        foreach (var app in Applications.Where(a => a.Enabled))
        {
            try
            {
                if (string.IsNullOrWhiteSpace(app.Path) || !File.Exists(app.Path))
                    continue;

                var exeName = Path.GetFileNameWithoutExtension(app.Path).ToLowerInvariant();

                var psi = new ProcessStartInfo
                {
                    FileName = app.Path,
                    UseShellExecute = true
                };

                if (app.IsRoutedThroughTor)
                {
                    if (exeName == "chrome")
                    {
                        psi.Arguments = "--proxy-server=\"socks5://127.0.0.1:9050\"";
                    }
                    else if (ProxySupport.SupportsProxy(exeName))
                    {
                        psi.Arguments = ProxySupport.GetProxyArgument(exeName);
                    }
                    else
                    {
                        Console.WriteLine($"⚠️ Приложение {exeName} не поддерживает аргументы прокси. Требуется Tallow или Proxifier.");
                        // Process.Start("tallow.exe", $"--run \"{app.Path}\"");
                        continue; // не запускаем напрямую
                    }
                }

                Process.Start(psi);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка запуска {app.Name}: {ex.Message}");
            }
        }
    }


    private void RemoveApp(AppEntry? app)
    {
        if (app is null) return;
        Applications.Remove(app);
        store.Save(Applications.ToList());
    }
}
