using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Ukrainify.Installer.Controls
{
  /// <summary>
  /// Interaction logic for TitleBar.xaml
  /// </summary>
  public partial class TitleBar : UserControl
  {
    private readonly Window _parent = Application.Current.MainWindow;

    public TitleBar()
    {
      InitializeComponent();
      if (!string.IsNullOrEmpty(InstallManager.GameTitle))
      {
        gameTitle.Text = $"{Application.Current.Resources["localization"]} {InstallManager.GameTitle}";
      }
      else
      {
        InstallManager.InitializationCompleted += (s, e) =>
            gameTitle.Text = $"{Application.Current.Resources["localization"]} {InstallManager.GameTitle}";
      }
    }

    private void Title_MouseDown(object sender, MouseButtonEventArgs e)
    {
      if (e.LeftButton == MouseButtonState.Pressed)
      {
        _parent.DragMove();
      }
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
      Application.Current.Shutdown();
    }

    private void Minimize_Click(object sender, RoutedEventArgs e)
    {
      _parent.WindowState = WindowState.Minimized;
    }
  }
}
