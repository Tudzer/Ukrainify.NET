using System.Collections.Generic;
using Ukrainify.Localization;

namespace Ukrainify.Reigns
{
  public class Metadata : IMetadata
  {
    public MetadataEntry Common { get; } = new MetadataEntry(
      executable: "Reigns.exe",
      changedFiles: new[] { 
        "Reigns_Data/resources.assets",
        "Reigns_Data/sharedassets0.assets",
        "Reigns_Data/level1",
        "Reigns_Data/Managed/Assembly-CSharp.dll"
      }
    );

    public IReadOnlyDictionary<string, MetadataEntry> PlatformSpecificLocalizations { get; }
      = new Dictionary<string, MetadataEntry>
      {
        ["steam"] = new MetadataEntry(
          markerFile: "Reigns_Data/Plugins/Steamworks.NET.txt"
        ),
        ["gog"] = new MetadataEntry(
          markerFile: "goggame-1677885333.info"
        )
      };
  }
}
