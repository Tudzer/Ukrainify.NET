namespace Ukrainify.Localization
{
  public interface ILocalizationInstaller
  {
    bool Installed { get; }

    void Install();

    void Uninstall();
  }
}