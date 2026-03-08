using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using Ukrainify.GameDetection;
using Ukrainify.Installer.Models;
using Ukrainify.Installer.ViewModels;
using Ukrainify.Localization;

namespace Ukrainify.Installer
{
  public static class InstallManager
  {
    public static InstallationsViewModel ViewModel { get; private set; }

    public static IMetadata Metadata { get; } = ReflectionUtils.CreateInstance<IMetadata>();

    public static ILocalizationInstaller LocalizationInstaller => ViewModel.SelectedInstallation?.Distribution.IsLocalizable ?? false
        ? ReflectionUtils.CreateInstance<ILocalizationInstaller>(ViewModel.SelectedInstallation.Distribution)
        : null;

    public static event EventHandler InitializationCompleted;


    private static string gameTitle;

    public static void Initialize(InstallationsViewModel viewModel, string gameTitle, string[] gameIdentifiers, IList<IGameDetector> detectors)
    {
      ViewModel = viewModel;
      InstallManager.gameTitle = gameTitle;

      var installations = new List<Installation>();

      foreach (var detector in detectors)
      {
        var game = detector.FindAll().FirstOrDefault(g => gameIdentifiers.Any(identifier => identifier == g.Name));
        if (game != null)
        {
          var platform = new Platform(detector.Name);
          var distribution = new GameDistribution(game.InstallDir, Metadata);
          if (distribution.IsLocalizable)
          {
            var installation = new Installation(distribution, platform, game.LaunchString);
            installations.Add(installation);
          }
        }
      }
      var sortedInstallations = installations.OrderBy(x => x.Platform.Type);
      foreach (var installation in sortedInstallations)
      {
        viewModel.Installations.Add(installation);
      }

      Application.Current.Dispatcher.Invoke(() => InitializationCompleted?.Invoke(null, EventArgs.Empty));
    }

    public static Installation GetCustomInstallation(string path)
    {
      var distribution = new GameDistribution(path, Metadata);
      return distribution.IsLocalizable ? new Installation(distribution) : null;
    }

    public static LocalizationResult ToggleLocalization()
    {
      if (ViewModel.SelectedInstallation == null) return LocalizationResult.NoTarget;

      var installer = ReflectionUtils.CreateInstance<ILocalizationInstaller>(ViewModel.SelectedInstallation.Distribution);
      if (installer.Installed)
      {
        try
        {
          installer.Uninstall();
          return LocalizationResult.LocalizationRemoved;
        }
        catch
        {
          return LocalizationResult.LocalizationRemovalFailed;
        }
      }
      else
      {
        try
        {
          installer.Install();
          return LocalizationResult.Localized;
        }
        catch
        {
          return LocalizationResult.LocalizationFailed;
        }
      }
    }

    public static string GameTitle => gameTitle;
  }
}
