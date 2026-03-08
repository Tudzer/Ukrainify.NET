using Microsoft.Win32;
using System.IO;
using System.Linq;
using Ukrainify.Localization;

namespace Ukrainify.Game
{
  public class Installer : LocalizationInstaller
  {
    private const string LocalizationResourceName = "localization";
    private const string SettingsRegistryKey = @"HKEY_CURRENT_USER\Software\Noble Muffins\Thief Simulator";
    private const string LanguageRegistryValue = "gameLanguageNew17cz_h1106343866";
    private const string LastUserLanguageRegistryValue = "lastUsedGameLanguage";
    private const int EnglishLanguage = 0;
    private const int UkrainianLanguage = 13;

    public Installer(GameDistribution distribution) : base(distribution) { }

    protected override void OnInstall()
    {
      // Add localization file
      using (var localizationResource = ResourceManager.GetResource(LocalizationResourceName))
      {
        using (var localizationFile = File.Create(AddedFiles.First().FullPath))
        {
          localizationResource.CopyTo(localizationFile);
        }
      }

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
      Registry.SetValue(SettingsRegistryKey, LanguageRegistryValue, lastUsedLanguage ?? EnglishLanguage);
    }
  }
}
