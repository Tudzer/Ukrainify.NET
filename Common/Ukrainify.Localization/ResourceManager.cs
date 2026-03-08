using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;

namespace Ukrainify.Localization
{
  public class ResourceManager
  {
    private static Stream ReadResource(string resourceName, Assembly sourceAssembly = null)
    {
      var assembly = sourceAssembly ?? Assembly.GetEntryAssembly();
      var assemblyName = assembly.GetName().Name;
      var identifier = $"Resources.{resourceName}";
      var fullName = assembly.GetManifestResourceNames().Single(name => name.EndsWith(identifier));
      var resource = assembly.GetManifestResourceStream(fullName);
      if (resource == null) throw new Exception($"Resource {resourceName} not found.");
      return resource;
    }

    public static Stream GetLocalizationResource(string localizationId, string resourceName, bool decompress = true)
    {
      return GetResource($"{localizationId}.{resourceName}", decompress);
    }

    public static Stream GetResource(string resourceName, bool decompress = true, Assembly sourceAssembly = null)
    {
      var resource = ReadResource(resourceName, sourceAssembly);
      if (!decompress) return resource;

      using (var inflate = new DeflateStream(resource, CompressionMode.Decompress))
      {
        var memoryStream = new MemoryStream();
        inflate.CopyTo(memoryStream);
        memoryStream.Seek(0, SeekOrigin.Begin);
        return memoryStream;
      }
    }
  }
}
