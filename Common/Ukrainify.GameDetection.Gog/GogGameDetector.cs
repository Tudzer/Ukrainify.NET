using Microsoft.Win32;
using System.Collections.Generic;
using System.IO;

namespace Ukrainify.GameDetection.Gog
{
  public sealed class GogGameDetector : IGameDetector
  {
    public string Name => "GOG";

    public IReadOnlyList<Game> FindAll()
    {
      var games = new List<Game>();

      using var gamesKey = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\GOG.com\Games")
                        ?? Registry.LocalMachine.OpenSubKey(@"SOFTWARE\GOG.com\Games");
      if (gamesKey == null) return games;

      foreach (var id in gamesKey.GetSubKeyNames())
      {
        using var key = gamesKey.OpenSubKey(id);
        if (key == null) continue;

        var path = key.GetValue("path") as string ?? key.GetValue("workingDir") as string;
        if (string.IsNullOrEmpty(path) || !Directory.Exists(path)) continue;

        var name = key.GetValue("gameName") as string ?? key.GetValue("GameName") as string ?? id;
        games.Add(new Game(name, path, $"goggalaxy://rungameid/{id}"));
      }

      return games;
    }
  }
}
