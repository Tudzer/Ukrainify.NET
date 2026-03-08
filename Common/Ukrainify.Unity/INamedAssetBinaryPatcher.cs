using System.IO;

namespace Ukrainify.Unity
{
  internal interface INamedAssetBinaryPatcher
  {
    void Patch(string assetName);
  }
}
