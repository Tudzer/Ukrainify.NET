using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Ukrainify.Installer.Controls
{
  /// <summary>
  /// Interaction logic for PlayButton.xaml
  /// </summary>
  public partial class PlayButton : UserControl
  {
    public PlayButton()
    {
      InitializeComponent();
      InstallManager.InitializationCompleted += OnInitializationCompleted;
    }

    private void OnInitializationCompleted(object sender, System.EventArgs e)
    {
      DataContext = InstallManager.ViewModel;
    }

    private void Play_MouseMove(object sender, MouseEventArgs e)
    {
      var text = (string)Application.Current.Resources["play"];
      Tooltip.Show(text, (Button)sender, e);
    }

    private void Play_MouseLeave(object sender, MouseEventArgs e)
    {
      Tooltip.Hide();
    }

    private void Play_Click(object sender, RoutedEventArgs e)
    {
      InstallManager.ViewModel.SelectedInstallation.Play();
    }
  }
}
