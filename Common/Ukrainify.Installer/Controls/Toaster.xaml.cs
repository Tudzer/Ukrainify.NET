using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Ukrainify.Installer.Controls
{
  /// <summary>
  /// Interaction logic for Toast.xaml
  /// </summary>
  public partial class Toaster : UserControl
  {
    private static Toaster instance;

    public Toaster()
    {
      InitializeComponent();
      instance = this;
    }

    public static void Show(Type type, string content)
    {
      if (instance == null) return;

      var sb = (Storyboard)instance.Resources["ToastAnimation"];
      sb.Stop(instance);

      var color = Application.Current.Resources[type == Type.Info ? "InfoColor" : "ErrorColor"];

      instance.ToastContent.Text = content;
      instance.BgColor.Background = color as SolidColorBrush;
      instance.Visibility = Visibility.Visible;
      sb.Begin(instance, true);

    }

    public void Animation_Completed(object sender, EventArgs e)
    {
      Visibility = Visibility.Collapsed;
    }

    public enum Type
    {
      Error,
      Info
    }
  }
}
