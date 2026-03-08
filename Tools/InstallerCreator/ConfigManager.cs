using System.IO;
using System.Text.Json;

namespace InstallerCreator
{
  internal static class ConfigManager
  {
    private static readonly string ConfigPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings.json");

    public static InstallerConfig Load()
    {
      if (!File.Exists(ConfigPath))
        return new InstallerConfig();

      try
      {
        var json = File.ReadAllText(ConfigPath);
        return JsonSerializer.Deserialize<InstallerConfig>(json) ?? new InstallerConfig();
      }
      catch
      {
        return new InstallerConfig();
      }
    }

    public static void Save(InstallerConfig config)
    {
      try
      {
        var json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(ConfigPath, json);
      }
      catch
      {
        // Silently fail if we can't save config
      }
    }
  }

  internal class InstallerConfig
  {
    public string TargetDirectory { get; set; } = string.Empty;
  }
}
