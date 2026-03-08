using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Ukrainify.Installer.ViewModels;

namespace Ukrainify.Installer.Controls
{
  /// <summary>
  /// Interaction logic for ToggleLocalizationButton.xaml
  /// </summary>
  public partial class ToggleLocalizationButton : UserControl
  {
    private readonly BackgroundWorker worker = new BackgroundWorker();

    public ToggleLocalizationButton()
    {
      InitializeComponent();
      InstallManager.InitializationCompleted += OnInitializationCompleted;
      worker.DoWork += worker_DoWork;
      worker.RunWorkerCompleted += worker_Completed;
    }

    private void OnInitializationCompleted(object sender, EventArgs e)
    {
      InstallManager.ViewModel.PropertyChanged += OnPropertyChanged;
    }

private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
{
    if (e.PropertyName != nameof(InstallationsViewModel.SelectedInstallation)) return;

    var localization = InstallManager.LocalizationInstaller;
    if (localization != null)
    {
        Visibility = Visibility.Visible;
        Toggle.Content = Application.Current.Resources[localization.Installed ? "removeLocalization" : "localize"];
    }
    else
    {
        Visibility = Visibility.Collapsed;
    }
}

    private void worker_DoWork(object sender, DoWorkEventArgs e)
    {
      e.Result = InstallManager.ToggleLocalization();
    }

    private void worker_Completed(object sender, RunWorkerCompletedEventArgs e)
    {
      InstallManager.ViewModel.IsLocalizing = false;
      var result = (LocalizationResult)e.Result;
      switch (result)
      {
        case LocalizationResult.Localized:
          Toggle.Content = Application.Current.Resources["removeLocalization"];
          Toaster.Show(Toaster.Type.Info, (string)Application.Current.Resources["localized"]);
          break;
        case LocalizationResult.LocalizationRemoved:
          Toggle.Content = Application.Current.Resources["localize"];
          Toaster.Show(Toaster.Type.Info, (string)Application.Current.Resources["localizationRemoved"]);
          break;
        case LocalizationResult.LocalizationFailed:
          Toggle.Content = Application.Current.Resources["localize"];
          Toaster.Show(Toaster.Type.Error, (string)Application.Current.Resources["localizationFailed"]);
          break;
        case LocalizationResult.LocalizationRemovalFailed:
          Toggle.Content = Application.Current.Resources["removeLocalization"];
          Toaster.Show(Toaster.Type.Error, (string)Application.Current.Resources["localizationRemovalFailed"]);
          break;
      }
      Application.Current.MainWindow.Cursor = Cursors.Arrow;
      Toggle.Cursor = Cursors.Hand;
      Toggle.IsEnabled = true;

    }

    private void Toggle_Click(object sender, RoutedEventArgs e)
    {
      Toggle.IsEnabled = false;
      Toggle.Content = Application.Current.Resources["pleaseWait"];
      Application.Current.MainWindow.Cursor = Toggle.Cursor = Cursors.Wait;
      System.Diagnostics.Debug.WriteLine("Setting IsLocalizing = true");
      InstallManager.ViewModel.IsLocalizing = true;
      worker.RunWorkerAsync();
    }
  }
}
