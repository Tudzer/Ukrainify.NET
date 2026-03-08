using Microsoft.Win32;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

namespace Ukrainify.GameDetection.Steam
{
  public sealed class SteamGameDetector : IGameDetector
  {
    public string Name => "Steam";

    public IReadOnlyList<Game> FindAll()
    {
      var steamPath = FindSteamPath();
      if (steamPath == null) return new List<Game>();

      var games = new List<Game>();
      foreach (var folder in GetLibraryFolders(steamPath))
        games.AddRange(ScanLibrary(folder));
      return games;
    }

    private static string FindSteamPath()
    {
      var path = Registry.GetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\WOW6432Node\Valve\Steam", "InstallPath", null) as string
              ?? Registry.GetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Valve\Steam", "InstallPath", null) as string;

      return path != null && Directory.Exists(path) ? path : null;
    }

    private static IEnumerable<string> GetLibraryFolders(string steamPath)
    {
      var defaultLib = Path.Combine(steamPath, "steamapps");
      yield return defaultLib;

      var vdfPath = Path.Combine(steamPath, "steamapps", "libraryfolders.vdf");
      if (!File.Exists(vdfPath)) yield break;

      var content = File.ReadAllText(vdfPath);
      foreach (Match m in Regex.Matches(content, "\"path\"\\s+\"([^\"]+)\"", RegexOptions.IgnoreCase))
      {
        var libPath = Path.Combine(m.Groups[1].Value.Replace("\\\\", "\\"), "steamapps");
        if (Directory.Exists(libPath) && libPath != defaultLib)
          yield return libPath;
      }
    }

    private static IEnumerable<Game> ScanLibrary(string steamappsPath)
    {
      if (!Directory.Exists(steamappsPath)) yield break;

      foreach (var acf in Directory.GetFiles(steamappsPath, "appmanifest_*.acf"))
      {
        var content = File.ReadAllText(acf);
        var appId = GetValue(content, "appid");
        var name = GetValue(content, "name");
        var installDir = GetValue(content, "installdir");

        if (appId == null || installDir == null) continue;

        var fullPath = Path.Combine(steamappsPath, "common", installDir);
        if (!Directory.Exists(fullPath)) continue;

        yield return new Game(name ?? installDir, fullPath, $"steam://rungameid/{appId}");
      }
    }

    private static string GetValue(string content, string key)
    {
      var m = Regex.Match(content, $"\"(?:{Regex.Escape(key)})\"\\s+\"([^\"]*)\"", RegexOptions.IgnoreCase);
      return m.Success ? m.Groups[1].Value : null;
    }
  }
}
