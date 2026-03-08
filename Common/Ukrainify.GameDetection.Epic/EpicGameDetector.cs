using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

namespace Ukrainify.GameDetection.Epic
{
  public sealed class EpicGameDetector : IGameDetector
  {
    public string Name => "Epic Games Store";

    private static readonly string ManifestsPath = Path.Combine(
      System.Environment.GetFolderPath(System.Environment.SpecialFolder.CommonApplicationData),
      "Epic", "EpicGamesLauncher", "Data", "Manifests");

    public IReadOnlyList<Game> FindAll()
    {
      var games = new List<Game>();
      if (!Directory.Exists(ManifestsPath)) return games;

      foreach (var file in Directory.GetFiles(ManifestsPath, "*.item"))
      {
        try
        {
          var content = File.ReadAllText(file);
          var installLocation = GetValue(content, "InstallLocation");
          var appName = GetValue(content, "AppName");

          if (installLocation == null || appName == null || !Directory.Exists(installLocation)) continue;

          var name = GetValue(content, "DisplayName") ?? appName;
          games.Add(new Game(name, installLocation, $"com.epicgames.launcher://apps/{appName}?action=launch&silent=true"));
        }
        catch { }
      }

      return games;
    }

    private static string GetValue(string json, string key)
    {
      var m = Regex.Match(json, $"\"(?:{Regex.Escape(key)})\"\\s*:\\s*\"((?:[^\\\\\"]|\\\\.)*)\"");
      return m.Success ? m.Groups[1].Value : null;
    }
  }
}
