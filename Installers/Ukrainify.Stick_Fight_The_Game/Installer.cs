using BsDiff;
using System.IO;
using System.Linq;
using Ukrainify.Localization;

namespace Ukrainify.Game
{
  public class Installer : LocalizationInstaller
  {
    private const string TermsFileName = "terms";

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
            BinaryPatch.Apply(originalFile, () => ResourceManager.GetResource(file.Name, decompress: false), patchedFile);
          }
        }

        File.Delete(file.FullPath);
        File.Move(tempFilePath, file.FullPath);
      }

      // Add terms file
      var termsFile = AddedFiles.First(entry => entry.Name == TermsFileName);
      using (var termsResource = ResourceManager.GetResource(TermsFileName, false))
      {
        Directory.CreateDirectory(Path.GetDirectoryName(termsFile.FullPath));

        using (var file = File.OpenWrite(termsFile.FullPath))
        {
          termsResource.CopyTo(file);
          termsResource.Close();
        }
      }
    }
  }
}
