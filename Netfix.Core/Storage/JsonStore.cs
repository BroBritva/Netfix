using Netfix.Core.Models;
using System.Text.Json;

namespace Netfix.Core.Storage;

public class JsonStore
{
    private const string FilePath = "apps.json";

    public List<AppEntry> Load()
    {
        if (!File.Exists(FilePath)) return new();
        var json = File.ReadAllText(FilePath);
        return JsonSerializer.Deserialize<List<AppEntry>>(json) ?? new();
    }

    public void Save(List<AppEntry> apps)
    {
        var json = JsonSerializer.Serialize(apps, new JsonSerializerOptions
        {
            WriteIndented = true
        });
        File.WriteAllText(FilePath, json);
    }
}
