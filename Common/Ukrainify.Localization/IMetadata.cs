using System.Collections.Generic;

namespace Ukrainify.Localization
{
  public interface IMetadata
  {
    MetadataEntry Common { get; }

    IReadOnlyDictionary<string, MetadataEntry> PlatformSpecificLocalizations { get; }
  }
}
