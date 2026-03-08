using System.Collections.Generic;
using Ukrainify.Localization;

namespace Ukrainify.Postal_Brain_Damaged
{
  public class Metadata : IMetadata
  {
    public MetadataEntry Common { get; } = new MetadataEntry(
      executable: "POSTAL Brain Damaged.exe",
      changedFiles: new[] { 
        "POSTAL Brain Damaged_Data/resources.assets",
        "POSTAL Brain Damaged_Data/sharedassets0.assets",
        "POSTAL Brain Damaged_Data/sharedassets12.assets",
        "POSTAL Brain Damaged_Data/sharedassets13.assets",
        "POSTAL Brain Damaged_Data/sharedassets15.assets"
      }
    );

    public IReadOnlyDictionary<string, MetadataEntry> PlatformSpecificLocalizations { get; }
      = new Dictionary<string, MetadataEntry>
      {
        ["steam"] = new MetadataEntry(
          markerFile: "POSTAL Brain Damaged_Data/Plugins/Steamworks.NET.txt",
          changedFiles: new[] { "POSTAL Brain Damaged_Data/sharedassets14.assets" }
        ),
        ["gog"] = new MetadataEntry(
          markerFile: "goggame-1747379624.info"
        )
      };
  }
}
