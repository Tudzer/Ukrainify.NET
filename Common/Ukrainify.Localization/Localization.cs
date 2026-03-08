using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Ukrainify.Localization
{
  public class Localization
  {
    public string Id { get; }

    public string ExecutablePath { get; }

    public string MarkerFilePath { get; }

    public IEnumerable<GameFile> ChangedFiles { get; }

    public IEnumerable<GameFile> AddedFiles { get; }

    public Localization(string id, string executablePath, string markerFilePath, IEnumerable<GameFile> changedFiles, IEnumerable<GameFile> addedFiles)
    {
      Id = id;
      ExecutablePath = executablePath;
      MarkerFilePath = markerFilePath;
      ChangedFiles = changedFiles;
      AddedFiles = addedFiles;
    }

    public static Localization GetCompatibleLocalization(string rootPath, IMetadata metadata)
    {
      var localizations = ResolveLocalizations(rootPath, metadata);

      // If there are multiple localizations, try to find the one with the marker file first
      if (localizations.Count() > 1)
      {
        foreach (var localization in localizations)
        {
          if (File.Exists(localization.MarkerFilePath)) return localization;
        }
      }

      // Otherwise, return the first localization that has correct executable all changed files present
      foreach (var localization in localizations)
      {
        if (!File.Exists(localization.ExecutablePath)) continue;
        if (localization.ChangedFiles.Any(file => !File.Exists(file.FullPath))) continue;

        return localization;
      }

      return null;
    }

    private static IEnumerable<Localization> ResolveLocalizations(string rootPath, IMetadata metadata)
    {
      if (metadata.PlatformSpecificLocalizations.Count == 0)
      {
        var executablePath = Path.Combine(rootPath, metadata.Common.Executable);
        var changedFiles = metadata.Common.ChangedFiles.Select(filePath => new GameFile(rootPath, filePath));
        var addedFiles = metadata.Common.AddedFiles.Select(filePath => new GameFile(rootPath, filePath));
        var localization = new Localization(null, executablePath, null, changedFiles, addedFiles);

        return new[] { localization };
      }

      var localizations = metadata.PlatformSpecificLocalizations.Select(entry =>
      {
        var localizationId = entry.Key;
        var localizationMetadata = entry.Value;
        var executablePath = Path.Combine(rootPath, localizationMetadata.Executable ?? metadata.Common.Executable);
        var markerFilePath = Path.Combine(rootPath, localizationMetadata.MarkerFile);

        var changedFiles = metadata.Common.ChangedFiles
          .Concat(localizationMetadata.ChangedFiles)
          .Select(filePath => new GameFile(rootPath, filePath));
          
        var addedFiles = metadata.Common.AddedFiles
          .Concat(localizationMetadata.AddedFiles)
          .Select(filePath => new GameFile(rootPath, filePath));

        return new Localization(localizationId, executablePath, markerFilePath, changedFiles, addedFiles);
      });

      return localizations;
    }
  }
}