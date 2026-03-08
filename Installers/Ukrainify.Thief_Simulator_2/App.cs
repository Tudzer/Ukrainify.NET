using Ukrainify.GameDetection;
using Ukrainify.GameDetection.Steam;
using Ukrainify.GameDetection.Gog;
using System;
using System.Collections.Generic;
using System.Windows;
using Ukrainify.Installer;

namespace Ukrainify.Game
{
  internal class App : Application
  {
    private const string gameTitle = "Thief Simulator 2";
    private static readonly string[] gameIdentifiers = { "Thief Simulator 2" };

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
