using System.Collections.Generic;
using Ukrainify.Localization;

namespace Ukrainify.Postal
{
  public class Metadata : IMetadata
  {
    public MetadataEntry Common { get; } = new MetadataEntry(
      addedFiles: new[] { "ukr/0", "ukr/1", "ukr/2", "ukr/3", "ukr/4", "ukr/5", "ukr/6", "ukr/7" }
    );

    public IReadOnlyDictionary<string, MetadataEntry> PlatformSpecificLocalizations { get; }
      = new Dictionary<string, MetadataEntry>
      {
        ["steam"] = new MetadataEntry(
          executable: "Postal Plus.exe",
          markerFile: "steam_api.dll",
          changedFiles: new[] { "Postal Plus.exe" }
        ),
        ["gog"] = new MetadataEntry(
          executable: "Postal.exe",
          markerFile: "goggame-1207658754.info",
          changedFiles: new[] { "Postal.exe" }
        )
      };
  }
}
