using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Ukrainify.Installer.Controls.Native;

namespace Ukrainify.Installer.Controls
{
  /// <summary>
  /// Interaction logic for PlatformList.xaml
  /// </summary>
  public partial class InstallationsList : UserControl
  {
    public InstallationsList()
    {
      InitializeComponent();
      header.Content = (string)Application.Current.Resources["searchingForGames"];
      InstallManager.InitializationCompleted += OnInitializationCompleted;
    }

    private void OnInitializationCompleted(object sender, System.EventArgs e)
    {
      DataContext = InstallManager.ViewModel;
      InstallManager.ViewModel.PropertyChanged += OnGameDirectoryChange;
      header.Content = (string)Application.Current.Resources["selectGameVersion"];;
    }

    private void OnGameDirectoryChange(object sender, PropertyChangedEventArgs e)
    {
      if (e.PropertyName != "SelectedInstallation") return;

      var installation = InstallManager.ViewModel.SelectedInstallation;

      if (installation == null)
      {
        header.Content = null;
      }
      else
      {
        header.Content = installation.Platform == null
          ? installation.Distribution.RootPath
          : installation.Platform.Name;
      }
    }

    private void Platform_Click(object sender, RoutedEventArgs e)
    {
      if (sender is InstallationButton button)
      {
        InstallManager.ViewModel.SelectedInstallation = button.Installation;
        return;
      }

      var path = NativeFolderPicker.PickFolder(
          Window.GetWindow(this),
          (string)Application.Current.Resources["selectGameFolder"]
      );

      if (!string.IsNullOrWhiteSpace(path))
      {
        var installation = InstallManager.GetCustomInstallation(path);

        if (installation != null)
        {
          header.FontFamily = new FontFamily("Consolas");
          header.Content = path;
          InstallManager.ViewModel.SelectedInstallation = installation;
        }
        else
        {
          Toaster.Show(
              Toaster.Type.Error,
              (string)Application.Current.Resources["invalidGameFolder"]
          );
        }
      }
    }

    private void Platform_MouseMove(object sender, System.Windows.Input.MouseEventArgs e)
    {
      var text = sender is InstallationButton button
          ? button.Installation.Platform.Name
          : (string)Application.Current.Resources["customGame"];

      Tooltip.Show(text, (UIElement)sender, e);
    }

    private void Platform_MouseLeave(object sender, System.Windows.Input.MouseEventArgs e)
    {
      Tooltip.Hide();
    }
  }





}
