namespace Ukrainify.Game
{
  internal class LocalizationFile
  {
    public TermEntry[] mTerms { get; set; }
    public LanguageEntry[] mLanguages { get; set; }
  }

  internal class TermEntry
  {
    public string Term { get; set; }

    public string[] Languages { get; set; }
  }

  internal class LanguageEntry
  {
    public string Name { get; set; }

    public string Code { get; set; }

    public int Flags { get; set; }
  }
}
