using AssetsTools.NET;
using AssetsTools.NET.Extra;
using System.IO;
using System.Reflection;
using Ukrainify.Localization;

namespace Ukrainify.Unity
{
  public class AssetsFileContext
  {
    private const string GameDataDirSuffix = "_Data";
    private const string TypeTreeResourceName = "typetree";
    private const string ManagedDirName = "Managed";

    private readonly AssetsManager manager = new AssetsManager();
    private readonly AssetsFileInstance instance;

    public string AssetsFileName => instance.name;

    public AssetsFileContext(GameDistribution distribution, string assetsFileName)
    {
      var executableName = Path.GetFileNameWithoutExtension(distribution.ExecutablePath);
      var gameDataDir = executableName + GameDataDirSuffix;
      var gameDataPath = Path.Combine(distribution.RootPath, gameDataDir);

      instance = manager.LoadAssetsFile(Path.Combine(gameDataPath, assetsFileName), false);

      using (var typeTree = ResourceManager.GetResource(TypeTreeResourceName, sourceAssembly: Assembly.GetExecutingAssembly()))
      {
        var managedPath = Path.Combine(gameDataPath, ManagedDirName);
        manager.LoadClassPackage(typeTree);
        manager.LoadClassDatabaseFromPackage(instance.file.Metadata.UnityVersion);
        manager.MonoTempGenerator = new MonoCecilTempGenerator(managedPath);
      }
    }

    public AssetFileInfo GetAsset(int pathID)
    {
      return instance.file.GetAssetInfo(pathID);
    }

    public AssetFileInfo GetAsset(AssetClassID assetTypeId, string assetName)
    {
      var assets = instance.file.GetAssetsOfType(assetTypeId);
      foreach (var asset in assets)
      {
        var content = GetAssetContent(asset);
        if (content == null) continue;
        var name = content["m_Name"].AsString;
        if (name == assetName)
        {
          return asset;
        }
      }
      return null;
    }

    public AssetTypeValueField GetAssetContent(AssetFileInfo asset)
    {
      try
      {
        return manager.GetBaseField(instance, asset);
      }
      catch { return null; }
    }

    public AssetTypeValueField GetAssetContent(AssetFileInfo asset, AssetTypeTemplateField template)
    {
      return template.MakeValue(instance.file.Reader, asset.GetAbsoluteByteOffset(instance.file));
    }

    public AssetTypeTemplateField GetAssetTemplate(AssetFileInfo asset)
    {
      return manager.GetTemplateBaseField(instance, asset);
    }

    public void SaveAndDispose()
    {
      var assetFilePath = instance.path;
      var tempFilePath = LocalizationUtils.GetTempFilePath(assetFilePath);

      using (var writer = new AssetsFileWriter(tempFilePath))
      {
        instance.file.Write(writer);
        instance.file.Close();
      }

      File.Delete(assetFilePath);
      File.Move(tempFilePath, assetFilePath);
    }
  }
}
