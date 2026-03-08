using System.Collections.Generic;
using Ukrainify.Localization;

namespace Ukrainify.Journey
{
  public class Metadata : IMetadata
  {
    public MetadataEntry Common { get; } = new MetadataEntry(
      executable: "Journey.exe",
      changedFiles: new[] { 
        "Data/Textures/Bin/Font2Font2.dds.D3D11x64",
        "font2.fnt",
        "Strings.xme"
      }
    );

    public IReadOnlyDictionary<string, MetadataEntry> PlatformSpecificLocalizations { get; }
      = new Dictionary<string, MetadataEntry>();
  }
}
