using System.IO;
using System.Text.Json;

namespace TubeAudioStudio;

/// <summary>
/// Persists user-created tube amplifier presets to %LocalAppData%\SpiceSharpParser\TubeAudioStudio\user-presets.json.
/// </summary>
internal static class UserPresetStore
{
    private static readonly JsonSerializerOptions JsonOpts = new() { WriteIndented = true };

    private static string StorePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "SpiceSharpParser",
        "TubeAudioStudio",
        "user-presets.json");

    public static List<StudioPreset> Load()
    {
        try
        {
            if (!File.Exists(StorePath)) return new List<StudioPreset>();
            string json = File.ReadAllText(StorePath);
            var list = JsonSerializer.Deserialize<List<StudioPreset>>(json, JsonOpts);
            return list ?? new List<StudioPreset>();
        }
        catch
        {
            return new List<StudioPreset>();
        }
    }

    public static void Save(IEnumerable<StudioPreset> userPresets)
    {
        string path = StorePath;
        string? dir = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
        string json = JsonSerializer.Serialize(userPresets.ToList(), JsonOpts);
        File.WriteAllText(path, json);
    }
}
