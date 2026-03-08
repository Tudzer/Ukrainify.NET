using System.IO;
using System.IO.Compression;
using Ukrainify.Localization;

namespace Ukrainify.Game
{
  public class Installer : LocalizationInstaller
  {
    private const string ExecutableResourceName = "executable";
    private const string ArchiveResourceName = "ukr";

    public Installer(GameDistribution distribution) : base(distribution) { }

    protected override void OnInstall()
    {
      using (var executable = ResourceManager.GetLocalizationResource(distribution.Localization.Id, ExecutableResourceName))
      {
        // Create localized executable
        using (var file = File.Create(distribution.ExecutablePath))
        {
          executable.CopyTo(file);
        }
      }

      // Unzip localized data folder
      using (var archive = ResourceManager.GetResource(ArchiveResourceName))
      {
        using (var zip = new ZipArchive(archive, ZipArchiveMode.Read))
        {
          zip.ExtractToDirectory(distribution.RootPath);
        }
      }
    }
  }
}
