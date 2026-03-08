using System.Collections.Generic;
using Ukrainify.Localization;

namespace Ukrainify.Ruiner
{
  public class Metadata : IMetadata
  {
    public MetadataEntry Common { get; } = new MetadataEntry(
      executable: "Ruiner.exe",
      addedFiles: new[] { "Ruiner/Content/Paks/Ruiner-WindowsNoEditor_ukr.pak" }
    );

    public IReadOnlyDictionary<string, MetadataEntry> PlatformSpecificLocalizations { get; }
      = new Dictionary<string, MetadataEntry>();
  }
}
