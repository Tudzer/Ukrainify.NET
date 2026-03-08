using System.Collections.Generic;
using Ukrainify.Localization;

namespace Ukrainify.Thief_Simulator
{
  public class Metadata : IMetadata
  {
    public MetadataEntry Common { get; } = new MetadataEntry(
      executable: "thief.exe",
      addedFiles: new[] { "thief_Data/StreamingAssets/SoLocalization/uk" }
    );

    public IReadOnlyDictionary<string, MetadataEntry> PlatformSpecificLocalizations { get; }
      = new Dictionary<string, MetadataEntry>();
  }
}
