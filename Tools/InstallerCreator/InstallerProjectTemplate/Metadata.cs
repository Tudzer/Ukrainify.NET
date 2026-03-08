using System.Collections.Generic;
using Ukrainify.Localization;

namespace Ukrainify.Postal
{
  public class Metadata : IMetadata
  {
    public MetadataEntry Common { get; } = new MetadataEntry(
      executable: "<Executable name with .exe>",
      markerFile: "<Marker file path>",
      changedFiles: new string[] { /* List of files that will be modified */ },
      addedFiles: new string[] { /* List of files that will be added */ }
    );

    public IReadOnlyDictionary<string, MetadataEntry> PlatformSpecificLocalizations { get; }
      = new Dictionary<string, MetadataEntry>
      {
        ["steam"] = new MetadataEntry(
          executable: "<Executable name with .exe>",
          markerFile: "<Marker file path>",
          changedFiles: new string[] { /* List of files that will be modified */ },
          addedFiles: new string[] { /* List of files that will be added */ }
        ),
        ["gog"] = new MetadataEntry(
          executable: "<Executable name with .exe>",
          markerFile: "<Marker file path>",
          changedFiles: new string[] { /* List of files that will be modified */ },
          addedFiles: new string[] { /* List of files that will be added */ }
        ),
        ["epic"] = new MetadataEntry(
          executable: "<Executable name with .exe>",
          markerFile: "<Marker file path>",
          changedFiles: new string[] { /* List of files that will be modified */ },
          addedFiles: new string[] { /* List of files that will be added */ }
        )
      };
  }
}
