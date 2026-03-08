using System.Collections.Generic;
using Ukrainify.Localization;

namespace Ukrainify.A_Short_Hike
{
  public class Metadata : IMetadata
  {
    public MetadataEntry Common { get; } = new MetadataEntry(
      executable: "AShortHike.exe",
      addedFiles: new[] { "AShortHike_Data/LANG_Ukrainian.yarn_lines.csv" }
    );

    public IReadOnlyDictionary<string, MetadataEntry> PlatformSpecificLocalizations { get; }
      = new Dictionary<string, MetadataEntry>();
  }
}
