using System.IO;
using System.Linq;
using Ukrainify.Localization;

namespace Ukrainify.Game
{
  public class Installer : LocalizationInstaller
  {
    private const string LocalizationResourceName = "localization";

    public Installer(GameDistribution distribution) : base(distribution) { }

    protected override void OnInstall()
    {
      using (var localizationResource = ResourceManager.GetResource(LocalizationResourceName))
      {
        using (var localizationFile = File.Create(AddedFiles.First().FullPath))
        {
          localizationResource.CopyTo(localizationFile);
        }
      }
    }
  }
}
