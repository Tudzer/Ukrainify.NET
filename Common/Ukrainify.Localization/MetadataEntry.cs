using System;

namespace Ukrainify.Localization
{
  public class MetadataEntry
  {
    public string Executable { get; }

    public string MarkerFile { get; }

    public string[] ChangedFiles { get; private set; }

    public string[] AddedFiles { get; private set; }

    public MetadataEntry(string executable = null, string markerFile = null, string[] changedFiles = null, string[] addedFiles = null)
    {
      Executable = executable;
      MarkerFile = markerFile;
      ChangedFiles = changedFiles ?? Array.Empty<string>();
      AddedFiles = addedFiles ?? Array.Empty<string>();
    }
  }
}
