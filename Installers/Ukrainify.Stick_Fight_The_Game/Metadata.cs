using System.Collections.Generic;
using Ukrainify.Localization;

namespace Ukrainify.Stick_Fight_The_Game
{
  public class Metadata : IMetadata
  {
    public MetadataEntry Common { get; } = new MetadataEntry(
      executable: "StickFight.exe",
      changedFiles: new[] { 
        "StickFight_Data/sharedassets0.assets",
        "StickFight_Data/level0",
        "StickFight_Data/level102",
        "StickFight_Data/level103",
        "StickFight_Data/Managed/Assembly-CSharp.dll",
        "StickFight_Data/Managed/TextMeshPro-1.0.55.56.0b9.dll"
      },
      addedFiles: new[] { "StickFight_Data/StreamingAssets/terms" }
    );

    public IReadOnlyDictionary<string, MetadataEntry> PlatformSpecificLocalizations { get; }
      = new Dictionary<string, MetadataEntry>();
  }
}
