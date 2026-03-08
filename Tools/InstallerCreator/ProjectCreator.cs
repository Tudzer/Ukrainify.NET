using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace InstallerCreator
{
  internal class ProjectCreator
  {
    private static readonly Dictionary<string, (string Using, string Instance, string CsprojRef)> PlatformMap =
      new Dictionary<string, (string, string, string)>
      {
        ["Steam"] = (
          "using Ukrainify.GameDetection.Steam;\r\n",
          "        new SteamGameDetector(),\r\n",
          "    <ProjectReference Include=\"..\\..\\Common\\Ukrainify.GameDetection.Steam\\Ukrainify.GameDetection.Steam.csproj\">\r\n" +
          "      <Project>{C2A2B3C4-D5E6-F7A8-B9C0-D1E2F3A4B5C6}</Project>\r\n" +
          "      <Name>Ukrainify.GameDetection.Steam</Name>\r\n" +
          "    </ProjectReference>"
        ),
        ["GOG"] = (
          "using Ukrainify.GameDetection.Gog;\r\n",
          "        new GogGameDetector(),\r\n",
          "    <ProjectReference Include=\"..\\..\\Common\\Ukrainify.GameDetection.Gog\\Ukrainify.GameDetection.Gog.csproj\">\r\n" +
          "      <Project>{C3A2B3C4-D5E6-F7A8-B9C0-D1E2F3A4B5C6}</Project>\r\n" +
          "      <Name>Ukrainify.GameDetection.Gog</Name>\r\n" +
          "    </ProjectReference>"
        ),
        ["Epic Games Store"] = (
          "using Ukrainify.GameDetection.Epic;\r\n",
          "        new EpicGameDetector(),\r\n",
          "    <ProjectReference Include=\"..\\..\\Common\\Ukrainify.GameDetection.Epic\\Ukrainify.GameDetection.Epic.csproj\">\r\n" +
          "      <Project>{C4A2B3C4-D5E6-F7A8-B9C0-D1E2F3A4B5C6}</Project>\r\n" +
          "      <Name>Ukrainify.GameDetection.Epic</Name>\r\n" +
          "    </ProjectReference>"
        ),
      };

    public static void Create(string projectName, string assemblyName, string gameTitle, string gameIdentifiers, string heroPath, string logoPath, string targetPath, IList<string> platforms)
    {
      var sourcePath = "InstallerProjectTemplate";
      var fullTargetPath = Path.Combine(targetPath, $"Ukrainify.{projectName}");

      // Create directories
      foreach (string dirPath in Directory.GetDirectories(sourcePath, "*", SearchOption.AllDirectories))
      {
        Directory.CreateDirectory(fullTargetPath + dirPath[sourcePath.Length..]);
      }
      Directory.CreateDirectory(Path.Combine(fullTargetPath, "Resources"));

      // Create files
      foreach (string newPath in Directory.GetFiles(sourcePath, "*.*", SearchOption.AllDirectories))
      {
        File.Copy(newPath, (fullTargetPath + newPath[sourcePath.Length..]).Replace("{ProjectName}", projectName), true);
      }

      // Parse game identifiers
      string identifiers = string.Join(", ", gameIdentifiers.Split(';').Select(id => $"\"{id.Trim()}\""));

      // Fill variables in files
      ReplaceInFile(Path.Combine(fullTargetPath, $"Ukrainify.{projectName}.csproj"), new()
      {
        ["{AssemblyName}"] = assemblyName,
        ["{ProjectGuid}"] = Guid.NewGuid().ToString()
      });
      ReplaceInFile(Path.Combine(fullTargetPath, "Properties/AssemblyInfo.cs"), "{GameTitle}", gameTitle);
      var selectedPlatforms = platforms.Where(p => PlatformMap.ContainsKey(p)).ToList();
      var detectorUsings = string.Concat(selectedPlatforms.Select(p => PlatformMap[p].Using));
      var detectorInstances = string.Concat(selectedPlatforms.Select(p => PlatformMap[p].Instance));
      var coreRef =
          "    <ProjectReference Include=\"..\\..\\Common\\Ukrainify.GameDetection\\Ukrainify.GameDetection.csproj\">\r\n" +
          "      <Project>{C1A2B3C4-D5E6-F7A8-B9C0-D1E2F3A4B5C6}</Project>\r\n" +
          "      <Name>Ukrainify.GameDetection</Name>\r\n" +
          "    </ProjectReference>";
      var detectorRefs = coreRef + "\r\n" + string.Join("\r\n", selectedPlatforms.Select(p => PlatformMap[p].CsprojRef));

      ReplaceInFile(Path.Combine(fullTargetPath, "App.cs"), new()
      {
          ["{GameTitle}"] = gameTitle,
          ["{GameIdentifiers}"] = identifiers,
          ["{DetectorUsings}"] = detectorUsings,
          ["{DetectorInstances}"] = detectorInstances
      });
      ReplaceInFile(Path.Combine(fullTargetPath, $"Ukrainify.{projectName}.csproj"), "{DetectorProjectReferences}", detectorRefs);
      ReplaceInFile(Path.Combine(fullTargetPath, "Properties/AssemblyInfo.cs"), "{Year}", DateTime.Now.Year.ToString());

      // Add images
      var brandingFolder = Path.Combine(fullTargetPath, "Branding");
      Directory.CreateDirectory(brandingFolder);
      File.Copy(heroPath, Path.Combine(brandingFolder, "hero.png"));
      File.Copy(logoPath, Path.Combine(brandingFolder, "logo.png"));
    }

    private static void ReplaceInFile(string filePath, string key, string replacement)
    {
      var text = File.ReadAllText(filePath);
      File.WriteAllText(filePath, text.Replace(key, replacement));
    }

    private static void ReplaceInFile(string filePath, Dictionary<string, string> replacements)
    {
      var text = File.ReadAllText(filePath);
      foreach (var (key, value) in replacements)
      {
        text = text.Replace(key, value);
      }
      File.WriteAllText(filePath, text);
    }
  }
}
