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
      foreach (var file in ChangedFiles)
      {
        var tempFilePath = LocalizationUtils.GetTempFilePath(file.FullPath);
        using (FileStream originalFile = File.OpenRead(file.FullPath))
        {
          using (FileStream patchedFile = File.OpenWrite(tempFilePath))
          {
            BinaryPatch.Apply(originalFile, () => ResourceManager.GetResource(file.Name, false), patchedFile);
          }
        }

        File.Delete(file.FullPath);
        File.Move(tempFilePath, file.FullPath);
      }
    }
  }
}
