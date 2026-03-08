using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using Ukrainify.GameDetection;
using Ukrainify.Installer.ViewModels;

namespace Ukrainify.Installer
{
  /// <summary>
  /// Interaction logic for MainWindow.xaml
  /// </summary>
  public partial class InstallerWindow : Window
  {

    public InstallerWindow(string gameTitle, string[] gameIdentifiers, IList<IGameDetector> detectors)
    {
      var viewModel = new InstallationsViewModel();

      InitializeComponent();

      // Start the initialization asynchronously after the window is shown
      Loaded += async (sender, e) => await InitializeAsync(viewModel, gameTitle, gameIdentifiers, detectors);
    }

    private async Task InitializeAsync(InstallationsViewModel viewModel, string gameTitle, string[] gameIdentifiers, IList<IGameDetector> detectors)
    {
      await Task.Run(() =>
      {
        // Run the heavy initialization on a background thread
        InstallManager.Initialize(viewModel, gameTitle, gameIdentifiers, detectors);
      });
    }
  }
}
