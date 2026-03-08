using Ukrainify.GameDetection;
using Ukrainify.GameDetection.Steam;
using System;
using System.Collections.Generic;
using System.Windows;
using Ukrainify.Installer;

namespace Ukrainify.Game
{
  internal class App : Application
  {
    private const string gameTitle = "Stick Fight: The Game";
    private static readonly string[] gameIdentifiers = { "Stick Fight: The Game" };

    public App()
    {
      ResourceDictionary resources = new ResourceDictionary();
      resources.Source = new Uri("/Ukrainify.Installer;component/SharedResources.xaml", UriKind.RelativeOrAbsolute);
      Current.Resources.MergedDictionaries.Add(resources);
    }

    [STAThread]
    public static void Main()
    {
      var detectors = new List<IGameDetector>
      {
        new SteamGameDetector(),
      };
      new App().Run(new InstallerWindow(gameTitle, gameIdentifiers, detectors));
    }
  }
}
