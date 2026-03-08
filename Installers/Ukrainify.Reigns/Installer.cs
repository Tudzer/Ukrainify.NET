using System.IO;
using System.Linq;
using Ukrainify.Localization;
using Ukrainify.Unity;

namespace Ukrainify.Game
{
  public class Installer : LocalizationInstaller
  {
    private const string GogLocalizationId = "gog";
    private const string FontAssetName = "OCRAStd";
    private const string SourceTextAssetName = "source";
    private readonly string[] TextAssetNames = { "achieve_i18n", "all_i18n", "cards_i18n", "effects_i18n", "objectives_i18n", "source", "cards" };
    private const int TargetFontSize = 60;
    private const int SteamLabelAssetPathId = 3522;
    private const int GogLabelAssetPathId = 3567;

    public Installer(GameDistribution distribution) : base(distribution) { }

    private GameFile GetFile(GameFileId fileId) => ChangedFiles.ElementAt((int)fileId);

    protected override void OnInstall()
    {
      var isGogVersion = distribution.Localization.Id == GogLocalizationId;

      // Patch font
      var fontFile = GetFile(GameFileId.Font);
      var fontContext = new AssetsFileContext(distribution, fontFile.FullPath);
      using (var font = ResourceManager.GetResource(FontAssetName))
      {
        var fontPatcher = new FontPatcher(fontContext, font);
        fontPatcher.Patch(FontAssetName);
        fontContext.SaveAndDispose();
      }

      // Patch text
      var textFile = GetFile(GameFileId.Text);
      var textContext = new AssetsFileContext(distribution, textFile.FullPath);
      foreach (var textAssetName in TextAssetNames)
      {
        if (isGogVersion && textAssetName == SourceTextAssetName) continue; // Skip source file for GOG version as it doesn't exist there
        using (var text = ResourceManager.GetResource(textAssetName))
        {
          var patcher = new TextPatcher(textContext, text);
          patcher.Patch(textAssetName);
        }
      }
      textContext.SaveAndDispose();

      // Patch interface label font size
      var interfaceFile = GetFile(GameFileId.Interface);
      var interfaceContext = new AssetsFileContext(distribution, interfaceFile.FullPath);
      var interfacePatcher = new UiTextSizePatcher(interfaceContext, TargetFontSize);
      var labelAssetPathId = isGogVersion ? GogLabelAssetPathId : SteamLabelAssetPathId;
      interfacePatcher.Patch(labelAssetPathId);
      interfaceContext.SaveAndDispose();

      // Replace assembly
      var assemblyFile = GetFile(GameFileId.Assembly);
      using (var assemblyResource = ResourceManager.GetLocalizationResource(distribution.Localization.Id, assemblyFile.Name))
      {
        using (var file = File.Create(assemblyFile.FullPath))
        {
          assemblyResource.CopyTo(file);
        }
      }
    }
  }
}
