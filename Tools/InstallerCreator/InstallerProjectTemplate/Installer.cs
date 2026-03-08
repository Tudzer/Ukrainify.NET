using System.IO;
using Ukrainify.Localization;

namespace Ukrainify.Game
{
  public class Installer : LocalizationInstaller
  {
    public Installer(GameDistribution distribution) : base(distribution) { }

    protected override void OnInstall()
    {
      // Installation code goes here
    }

    protected override void OnUninstall()
    {
      // Uninstallation code goes here
    }
  }
}
