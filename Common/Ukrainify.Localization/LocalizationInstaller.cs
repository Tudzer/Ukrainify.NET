using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Ukrainify.Localization
{
  public abstract class LocalizationInstaller : ILocalizationInstaller
  {
    private const string BackupFolderName = ".ukrainify-backup";

    private string BackupFolderPath => Path.Combine(distribution.RootPath, BackupFolderName);

    protected IEnumerable<GameFile> ChangedFiles => distribution.Localization.ChangedFiles;

    protected IEnumerable<GameFile> AddedFiles => distribution.Localization.AddedFiles;

    public virtual bool Installed => Directory.Exists(BackupFolderPath) || AddedFiles.Any() && AddedFiles.All(file => file.Exists);

    protected readonly GameDistribution distribution;

    protected abstract void OnInstall();

    protected virtual void OnUninstall() { }

    protected LocalizationInstaller(GameDistribution distribution)
    {
      this.distribution = distribution;
    }

    public void Install()
    {
      if (Installed) return;

      try
      {
        CreateBackup();
        OnInstall();
      }
      catch
      {
        RestoreBackup();
        throw;
      }
    }

    public void Uninstall()
    {
      if (!Installed) return;

      try
      {
        OnUninstall();
      }
      finally
      {
        RemoveAddedFiles();
        RestoreBackup();
      }
    }

    protected void CreateBackup()
    {
      // Backup original files
      foreach (var file in ChangedFiles)
      {
        if (!file.Exists)
        {
          // Skip optional files/folders that don't exist in some versions of the game
          continue;
        }

        var backupFilePath = Path.Combine(BackupFolderPath, file.RelativePath);
        Directory.CreateDirectory(Path.GetDirectoryName(backupFilePath));
        File.Copy(file.FullPath, backupFilePath, overwrite: true);
      }
    }

    private void RestoreBackup()
    {
      // Restore original files
      foreach (var file in ChangedFiles)
      {
        var backupFilePath = Path.Combine(BackupFolderPath, file.RelativePath);
        var backupExists = File.Exists(backupFilePath);

        if (!backupExists) continue;
        
        // Backup exists, restore it
        File.Copy(backupFilePath, file.FullPath, overwrite: true);
      }

      // Delete backup folder
      if (Directory.Exists(BackupFolderPath))
      {
        Directory.Delete(BackupFolderPath, recursive: true);
      }
    }

    private void RemoveAddedFiles()
    {
      foreach (var file in AddedFiles)
      {
        if (file.Exists)
        {
          File.Delete(file.FullPath);

          // If the deleted file's directory is empty after deletion, delete it as well
          var directoryPath = Path.GetDirectoryName(file.FullPath);
          if (DirectoryEx.Empty(directoryPath))
          {
            Directory.Delete(directoryPath);
          }
        }
      }
    }
  }
}
