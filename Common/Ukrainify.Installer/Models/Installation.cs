using System.Diagnostics;
using System.IO;
using Ukrainify.Localization;

namespace Ukrainify.Installer.Models
{
  public class Installation
  {
    public Platform Platform { get; set; }

    public IGameDistribution Distribution { get; set; }

    private string launchCommand;
    private string launchArgs;

    public Installation(IGameDistribution distribution, Platform platform = null, string launchString = null)
    {
      Platform = platform;
      Distribution = distribution;
      
      if (launchString != null)
      {
        (launchCommand, launchArgs) = ParseLaunchString(launchString);
      }
    }

    public void Play()
    {
      if (launchCommand != null)
      {
        Process.Start(launchCommand, launchArgs);
      }
      else if (Distribution.IsLaunchable)
      {
        Process.Start(new ProcessStartInfo
        {
          FileName = Distribution.ExecutablePath,
          WorkingDirectory = Path.GetDirectoryName(Distribution.ExecutablePath),
        });
      }
    }

    private static (string, string) ParseLaunchString(string launchString)
    {
      var isLastCharSpace = false;
      char[] parmChars = launchString.ToCharArray();
      bool inQuote = false;
      for (int index = 0; index < parmChars.Length; index++)
      {
        if (parmChars[index] == '"') inQuote = !inQuote;
        if (!inQuote && parmChars[index] == ' ' && !isLastCharSpace)
        {
          var command = launchString.Substring(0, index);
          var args = launchString.Substring(index);
          return (command, args);
        }
      }

      return (launchString, null);
    }
  }
}
