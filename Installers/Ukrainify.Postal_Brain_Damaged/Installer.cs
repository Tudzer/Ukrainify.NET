using BsDiff;
using System.IO;
using Ukrainify.Localization;

namespace Ukrainify.Game
{
  public class Installer : LocalizationInstaller
  {
    public Installer(GameDistribution distribution) : base(distribution) { }

    protected override void OnInstall()
    {
      // Patch files
      foreach (var file in ChangedFiles)
      {
        var tempFilePath = LocalizationUtils.GetTempFilePath(file.FullPath);

        using (var originalFile = File.OpenRead(file.FullPath))
        {
          using (var patchedFile = File.OpenWrite(tempFilePath))
          {
            BinaryPatch.Apply(originalFile, () => ResourceManager.GetLocalizationResource(distribution.Localization.Id, file.Name, decompress: false), patchedFile);
          }
        }

        File.Delete(file.FullPath);
        File.Move(tempFilePath, file.FullPath);
      }
    }
  }
}
