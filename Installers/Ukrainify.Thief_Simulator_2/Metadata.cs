using System.Collections.Generic;
using Ukrainify.Localization;

namespace Ukrainify.Thief_Simulator_2
{
  public class Metadata : IMetadata
  {
    public MetadataEntry Common { get; } = new MetadataEntry(
      executable: "Thief Simulator 2.exe",
      changedFiles: new[] { "Thief Simulator 2_Data/resources.assets" }
    );

    public IReadOnlyDictionary<string, MetadataEntry> PlatformSpecificLocalizations { get; }
      = new Dictionary<string, MetadataEntry>();
  }
}
