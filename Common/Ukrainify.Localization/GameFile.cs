using System.IO;

namespace Ukrainify.Localization
{
  public class GameFile
  {
    public string Name { get; }

    public string FullPath { get; }

    public string RelativePath { get; }

    public GameFile(string gameDir, string relativePath)
    {
      Name = Path.GetFileName(relativePath);
      FullPath = Path.Combine(gameDir, relativePath);
      RelativePath = relativePath;
    }

    public bool Exists => File.Exists(FullPath);
  }
}
