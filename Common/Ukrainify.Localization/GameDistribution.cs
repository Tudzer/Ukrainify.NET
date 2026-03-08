using System.IO;
using System.Linq;

namespace Ukrainify.Localization
{
  public class GameDistribution : IGameDistribution
  {
    public string RootPath { get; }

    public string ExecutablePath => Localization?.ExecutablePath;

    public virtual bool IsLocalizable => Localization?.ChangedFiles.All(entry => entry.Exists) ?? false;

    public Localization Localization { get; }

    public GameDistribution(string rootPath, IMetadata metadata)
    {
      RootPath = rootPath;
      Localization = Localization.GetCompatibleLocalization(rootPath, metadata);
    }

    public bool IsLaunchable => !string.IsNullOrEmpty(ExecutablePath) && File.Exists(ExecutablePath);
  }
}
