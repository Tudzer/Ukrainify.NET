using System.IO;

namespace Ukrainify.Localization
{
  public static class LocalizationUtils
  {
    
    public static bool IsInstalled(string originalFilePath, string backupFilePath)
    {
      if (!File.Exists(backupFilePath)) return false;

      var originalModifiedAt = File.GetLastWriteTimeUtc(originalFilePath);
      var backupModifiedAt = File.GetLastWriteTimeUtc(backupFilePath);
      var originalChanged = (backupModifiedAt - originalModifiedAt).Ticks < 0;

      return !originalChanged;
    }

    static void CopyDirectory(string sourceDir, string destDir, bool overwrite = true)
    {
      Directory.CreateDirectory(destDir);

      foreach (var file in Directory.GetFiles(sourceDir))
      {
        var destFile = Path.Combine(destDir, Path.GetFileName(file));
        File.Copy(file, destFile, overwrite);
      }

      foreach (var dir in Directory.GetDirectories(sourceDir))
      {
        var destSubDir = Path.Combine(destDir, Path.GetFileName(dir));
        CopyDirectory(dir, destSubDir, overwrite);
      }
    }

    public static string GetTempFilePath(string originalFilePath)
    {
      return originalFilePath + ".tmp";
    }
  }
}
