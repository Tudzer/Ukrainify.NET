using System.Collections.Generic;
using Ukrainify.Localization;

namespace Ukrainify.The_Room
{
  public class Metadata : IMetadata
  {
    public MetadataEntry Common { get; } = new MetadataEntry(
      executable: "TheRoom.exe",
      changedFiles: new[] { 
        "TheRoom_Data/resources.assets",
        "TheRoom_Data/sharedassets0.assets",
        "TheRoom_Data/sharedassets1.assets",
        "TheRoom_Data/sharedassets2.assets",
        "TheRoom_Data/sharedassets3.assets",
        "TheRoom_Data/sharedassets4.assets",
        "TheRoom_Data/sharedassets5.assets"
      }
    );

    public IReadOnlyDictionary<string, MetadataEntry> PlatformSpecificLocalizations { get; }
      = new Dictionary<string, MetadataEntry>();
  }
}
