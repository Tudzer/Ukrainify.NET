using System.Windows;
using System.Windows.Controls;
using Ukrainify.Installer.Models;

namespace Ukrainify.Installer.Controls
{
  public class InstallationButton : Button
  {
    public Installation Installation
    {
      get
      {
        return (Installation)GetValue(InstallationProperty);
      }
      set
      {
        SetValue(InstallationProperty, value);
      }
    }

    public static readonly DependencyProperty InstallationProperty =
        DependencyProperty.Register(
            "Installation",
            typeof(Installation),
            typeof(InstallationButton),
            new PropertyMetadata(default(Installation)));
  }
}
