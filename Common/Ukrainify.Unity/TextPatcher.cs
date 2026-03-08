using AssetsTools.NET.Extra;
using System.IO;
using System.Linq;

namespace Ukrainify.Unity
{
  public class TextPatcher : INamedAssetBinaryPatcher
  {
    private AssetsFileContext context;
    private Stream textData;

    public TextPatcher(AssetsFileContext context, Stream textData)
    {
      this.context = context;
      this.textData = textData;
    }

    public void Patch(string assetName)
    {
      var text = context.GetAsset(AssetClassID.TextAsset, assetName);
      if (text == null) throw new AssetNotFountException(context.AssetsFileName, assetName);

      var textTemplate = context.GetAssetTemplate(text);
      var textScriptTemplate = textTemplate.Children.FirstOrDefault(field => field.Name == "m_Script");
      if (textScriptTemplate == null) throw new AssetNotFountException(context.AssetsFileName, assetName);

      var textContent = context.GetAssetContent(text, textTemplate);

      using (var textReader = new StreamReader(textData))
      {
        textContent["m_Script"].AsString = textReader.ReadToEnd();
      }

      text.SetNewData(textContent);
    }
  }
}
