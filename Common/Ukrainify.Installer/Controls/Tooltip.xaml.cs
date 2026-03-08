using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Ukrainify.Installer.Controls
{
  /// <summary>
  /// Interaction logic for Tooltip.xaml
  /// </summary>
  public partial class Tooltip : UserControl
  {
    private static Tooltip instance;

    public Tooltip()
    {
      InitializeComponent();
      instance = this;
    }

    public static void Show(string text, UIElement target, MouseEventArgs e)
    {
      instance.tipText.Text = text;

      if (!instance.tip.IsOpen) instance.tip.IsOpen = true;

      var currentPos = e.GetPosition(target);

      instance.tip.PlacementTarget = target;
      instance.tip.HorizontalOffset = currentPos.X + 20;
      instance.tip.VerticalOffset = currentPos.Y;
    }

    public static void Hide()
    {
      instance.tip.IsOpen = false;
    }
  }
}
