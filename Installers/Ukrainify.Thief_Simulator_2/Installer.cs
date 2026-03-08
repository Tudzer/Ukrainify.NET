using AssetsTools.NET.Extra;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Ukrainify.Localization;
using Ukrainify.Unity;

namespace Ukrainify.Game
{
  public class Installer : LocalizationInstaller
  {
    private const string LocalizationFile = "LocalizationFile";
    private const string ScriptFieldName = "m_Script";
    private const string Ukrainian = "Українська";
    private const string LocalizationResourceName = "localization";

    public Installer(GameDistribution distribution) : base(distribution) { }

    protected override void OnInstall()
    {
      var context = new AssetsFileContext(distribution, ChangedFiles.First().FullPath);

      var assetFile = context.GetAsset(AssetClassID.TextAsset, LocalizationFile);
      var assetContent = context.GetAssetContent(assetFile);
      var localizationScript = assetContent[ScriptFieldName];
      var json = localizationScript.AsString;
      var localization = JsonConvert.DeserializeObject<LocalizationFile>(json);

      // Find target language ID
      byte languageId = 0;
      foreach (var term in localization.AllText)
      {
        var translation = term.Translations.FirstOrDefault(x => x.Word == Ukrainian);
        if (translation != null)
        {
          languageId = translation.Language;
          break;
        }
      }

      // Load translations from resource and apply them to localization file
      using (var localizationStream = ResourceManager.GetResource(LocalizationResourceName))
      {
        Dictionary<string, string> uaTerms;

        using (StreamReader reader = new StreamReader(localizationStream))
        {
          var translation = reader.ReadToEnd();
          uaTerms = JsonConvert.DeserializeObject<Dictionary<string, string>>(translation);
        }

        foreach (var term in localization.AllText)
        {
          var translation = term.Translations.First(x => x.Language == languageId);
          if (uaTerms.ContainsKey(term.ID))
          {
            translation.Word = uaTerms[term.ID];
          }
        }

        // Save modified localization file back to asset
        localizationScript.AsString = JsonConvert.SerializeObject(
          localization,
          new JsonSerializerSettings { ContractResolver = new CamelCasePropertyNamesContractResolver() }
        );
        assetFile.SetNewData(assetContent);

        context.SaveAndDispose();
      }
    }
  }
}
