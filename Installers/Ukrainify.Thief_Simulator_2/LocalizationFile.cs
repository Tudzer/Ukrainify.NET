namespace Ukrainify.Game
{
  internal class LocalizationFile
  {
    public Term[] AllText { get; set; }
  }

  internal class Term
  {
    public string ID { get; set; }

    public int EnumID { get; set; }

    public Translation[] Translations { get; set; }
  }

  internal class Translation
  {
    public byte Language { get; set; }

    public string Word { get; set; }
  }
}
