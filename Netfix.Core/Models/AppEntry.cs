using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Text.Json.Serialization;
using System.Windows.Input;

namespace Netfix.Core.Models;

public class AppEntry : ObservableObject
{
    public string? Name { get; set; }
    public string? Path { get; set; }

    private bool _enabled;
    public bool Enabled
    {
        get => _enabled;
        set => SetProperty(ref _enabled, value);
    }

    [JsonIgnore]
    public Bitmap? Icon { get; set; }

    public bool IsRoutedThroughTor { get; set; }

    [JsonIgnore]
    public ICommand? RemoveCommand { get; set; }

    public AppEntry() { }

    public AppEntry(string name, string path, bool enabled)
    {
        Name = name;
        Path = path;
        Enabled = enabled;
    }
    public bool SupportsTorRouting =>
    Netfix.Core.Services.ProxySupport.SupportsProxy(
        System.IO.Path.GetFileNameWithoutExtension(Path ?? "").ToLowerInvariant());

}
