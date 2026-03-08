using System.Diagnostics;

namespace Ukrainify.GameDetection
{
  public sealed class Game
  {
    public string Name { get; }
    public string InstallDir { get; }
    public string LaunchString { get; }

    public Game(string name, string installDir, string launchString)
    {
      Name = name;
      InstallDir = installDir;
      LaunchString = launchString;
    }

    public void Launch() => Process.Start(new ProcessStartInfo(LaunchString) { UseShellExecute = true });
  }
}
