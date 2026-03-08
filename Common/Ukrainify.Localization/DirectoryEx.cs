using System.IO;
using System.Linq;

namespace Ukrainify.Localization
{
  public static class DirectoryEx
  {
    public static bool Empty(string path)
    {
      return !Directory.EnumerateFileSystemEntries(path).Any();
    }
  }
}
