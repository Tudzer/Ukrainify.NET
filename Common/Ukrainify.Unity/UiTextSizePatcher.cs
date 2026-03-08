using System.Linq;

namespace Ukrainify.Unity
{
  public class UiTextSizePatcher : IAssetBinaryPatcher
  {
    private AssetsFileContext context;
    private int size;

    public UiTextSizePatcher(AssetsFileContext context, int size)
    {
      this.context = context;
      this.size = size;
    }

    public void Patch(int assetPathId)
    {
      var asset = context.GetAsset(assetPathId);
      if (asset == null) throw new AssetNotFountException(context.AssetsFileName, assetPathId);

      var content = context.GetAssetContent(asset);
      content["m_FontData"]["m_FontSize"].AsInt = size;

      asset.SetNewData(content);
    }
  }
}
