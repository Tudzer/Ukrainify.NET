using BsDiff;
using Microsoft.Win32;
using System.IO;
using System.Linq;
using Ukrainify.Localization;

namespace Ukrainify.Game
{
  public class Installer : LocalizationInstaller
  {
    private const string PatchResourceName = "patch";
    private const string SettingsRegistryKey = @"HKEY_CURRENT_USER\Software\poncle\Vampire Survivors";
    private const string LanguageRegistryValue = "I2 Language_h3293684300";
    private const string LastUserLanguageRegistryValue = "lastUsedGameLanguage";
    private const string EnglishLanguage = "en";
    private const string UkrainianLanguage = "uk";

    public Installer(GameDistribution distribution) : base(distribution) { }

    protected override void OnInstall()
    {
      // Patch assets file
      var assetsFilePath = ChangedFiles.First().FullPath;
      var tempFilePath = LocalizationUtils.GetTempFilePath(assetsFilePath);
      using (var originalFile = File.OpenRead(assetsFilePath))
      {
        using (var patchedFile = File.OpenWrite(tempFilePath))
        {
          BinaryPatch.Apply(originalFile, () => ResourceManager.GetResource(PatchResourceName), patchedFile);
        }
      }

      File.Delete(assetsFilePath);
      File.Move(tempFilePath, assetsFilePath);

      // Store last used language to registry
      var currentLanguage = Registry.GetValue(SettingsRegistryKey, LanguageRegistryValue, null);
      if (currentLanguage != null)
      {
        Registry.SetValue(SettingsRegistryKey, LastUserLanguageRegistryValue, currentLanguage);
      }
      Registry.SetValue(SettingsRegistryKey, LanguageRegistryValue, UkrainianLanguage);
    }

    protected override void OnUninstall()
    {
      // Restore last used language from registry
      var lastUsedLanguage = Registry.GetValue(SettingsRegistryKey, LastUserLanguageRegistryValue, null);
      Registry.SetValue(SettingsRegistryKey, LanguageRegistryValue, lastUsedLanguage == null ? EnglishLanguage : lastUsedLanguage);
    }
  }
}
