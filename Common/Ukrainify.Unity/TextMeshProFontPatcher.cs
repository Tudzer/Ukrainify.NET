using AssetsTools.NET.Extra;
using System.IO;

namespace Ukrainify.Unity
{
  public class TextMeshProFontPatcher : INamedAssetBinaryPatcher
  {
    private AssetsFileContext context;
    private Stream fontData;
    private Stream atlasData;

    public TextMeshProFontPatcher(AssetsFileContext context, Stream fontData, Stream atlasData)
    {
      this.context = context;
      this.fontData = fontData;
      this.atlasData = atlasData;
    }

    public void Patch(string assetName)
    {
      var font = context.GetAsset(AssetClassID.MonoBehaviour, assetName);
      if (font == null) throw new AssetNotFountException(context.AssetsFileName, assetName);

      var fontContent = context.GetAssetContent(font);
      var atlasPathID = fontContent["m_AtlasTextures.Array"][0]["m_PathID"].AsInt;
      var atlas = context.GetAsset(atlasPathID);

      using (var fontReader = new BinaryReader(fontData))
      {
        var fontBytes = fontReader.ReadBytes((int)fontData.Length);
        font.SetNewData(fontBytes);
      }

      using (var atlasReader = new BinaryReader(atlasData))
      {
        var atlasBytes = atlasReader.ReadBytes((int)atlasData.Length);
        atlas.SetNewData(atlasBytes);
      }
    }
  }
}
