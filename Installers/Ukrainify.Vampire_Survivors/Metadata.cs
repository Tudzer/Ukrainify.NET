using System.Collections.Generic;
using Ukrainify.Localization;

namespace Ukrainify.Vampire_Survivors
{
  public class Metadata : IMetadata
  {
    public MetadataEntry Common { get; } = new MetadataEntry(
      executable: "VampireSurvivors.exe",
      changedFiles: new[] { "VampireSurvivors_Data/resources.assets" }
    );

    public IReadOnlyDictionary<string, MetadataEntry> PlatformSpecificLocalizations { get; }
      = new Dictionary<string, MetadataEntry>();
  }
}
