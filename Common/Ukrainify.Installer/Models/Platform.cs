using System.Collections.Generic;
using System.Windows;

namespace Ukrainify.Installer.Models
{
  public class Platform
  {
    public const string Steam = "Steam";
    public const string Gog = "GOG";
    public const string Epic = "Epic Games Store";

    private readonly static IReadOnlyDictionary<PlatformType, object> Icons = new Dictionary<PlatformType, object>()
        {
            { PlatformType.Steam, Application.Current.Resources["steam_icon"] },
            { PlatformType.Gog, Application.Current.Resources["gog_icon"] },
            { PlatformType.Epic, Application.Current.Resources["epic_icon"] },
            { PlatformType.Custom, Application.Current.Resources["folder_icon"] },
        };
    public string Name { get; set; }

    public PlatformType Type { get; set; }

    public object Icon => Icons[Type];

    public Platform(string name)
    {
      Name = name;
      Type = GetPlatformType(name);
    }

    private static PlatformType GetPlatformType(string name)
    {
      switch (name)
      {
        case Steam: return PlatformType.Steam;
        case Gog: return PlatformType.Gog;
        case Epic: return PlatformType.Epic;
        default: return PlatformType.Custom;
      }
    }
  }
}
