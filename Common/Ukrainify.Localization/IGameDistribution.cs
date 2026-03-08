namespace Ukrainify.Localization
{
  public interface IGameDistribution
  {
    string RootPath { get; }

    string ExecutablePath { get; }

    bool IsLocalizable { get; }

    bool IsLaunchable { get; }

    Localization Localization { get; }
  }
}
