using AssetsTools.NET;
using AssetsTools.NET.Extra;
using System.IO;
using System.Linq;

namespace Ukrainify.Unity
{
  public class FontPatcher : INamedAssetBinaryPatcher
  {
    private AssetsFileContext context;
    private Stream fontData;

    public FontPatcher(AssetsFileContext context, Stream fontData)
    {
      this.context = context;
      this.fontData = fontData;
    }

    public void Patch(string assetName)
    {
      var font = context.GetAsset(AssetClassID.Font, assetName);
      if (font == null) throw new AssetNotFountException(context.AssetsFileName, assetName);

      var fontTemplate = context.GetAssetTemplate(font);
      var fontDataTemplate = fontTemplate.Children.FirstOrDefault(field => field.Name == "m_FontData");
      if (fontDataTemplate == null) throw new AssetNotFountException(context.AssetsFileName, assetName);

      var fontDataArrayTemplate = fontDataTemplate.Children[0];
      fontDataArrayTemplate.ValueType = AssetValueType.ByteArray;
      fontDataArrayTemplate.Type = "TypelessData";

      var fontContent = context.GetAssetContent(font, fontTemplate);

      using (var fontReader = new BinaryReader(fontData))
      {
        var fontBytes = fontReader.ReadBytes((int)fontData.Length);
        fontContent["m_FontData.Array"].AsByteArray = fontBytes;
      }

      font.SetNewData(fontContent);
    }
  }
}
