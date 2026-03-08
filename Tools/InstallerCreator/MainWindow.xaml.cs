using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace InstallerCreator
{
  /// <summary>
  /// Interaction logic for MainWindow.xaml
  /// </summary>
  public partial class MainWindow : Window
  {
    private InstallerConfig config;

    public MainWindow()
    {
      InitializeComponent();
      GameTitle.TextChanged += GameTitle_TextChanged;
      
      // Load config and set initial values
      config = ConfigManager.Load();
      TargetPath.Value = config.TargetDirectory;
      
      // Subscribe to directory changes for auto-save
      TargetPath.ValueChanged += (s, e) => {
        config.TargetDirectory = TargetPath.Value;
        ConfigManager.Save(config);
      };
    }

    private void GameTitle_TextChanged(object sender, TextChangedEventArgs e)
    {
      if (GameIdentifiers == null || AssemblyName == null || ProjectName == null) return;

      if (string.IsNullOrEmpty(GameTitle.Text))
      {
        GameIdentifiers.Text = string.Empty;
        AssemblyName.Text = string.Empty;
        ProjectName.Text = string.Empty;
      }
      else
      {
        var escapedName = Regex.Replace(GameTitle.Text, "[^a-zA-Z0-9 ]", string.Empty);
        GameIdentifiers.Text = GameTitle.Text;
        AssemblyName.Text = escapedName;
        ProjectName.Text = ToProjectName(escapedName);
      }
    }
    public static string ToProjectName(string input)
    {
      if (string.IsNullOrEmpty(input))
        return input;

      var words = input.Split([' ', '_']);
      var capitalizedWords = words.Where(word => word.Length > 0).Select(word => char.ToUpper(word[0]) + word[1..].ToLower());
      return string.Join("_", capitalizedWords);
    }

    private void Button_Click(object sender, RoutedEventArgs e)
    {
      var platforms = new List<string>();
      if (PlatformSteam.IsChecked == true) platforms.Add("Steam");
      if (PlatformGog.IsChecked == true) platforms.Add("GOG");
      if (PlatformEpic.IsChecked == true) platforms.Add("Epic Games Store");

      var values = new[] { GameTitle.Text, GameIdentifiers.Text, AssemblyName.Text, ProjectName.Text, Hero.Value, Logo.Value, TargetPath.Value };
      if (values.Any(value => string.IsNullOrEmpty(value)) || platforms.Count == 0)
      {
        StatusText.Text = platforms.Count == 0 ? "Please select at least one platform." : "Please fill in all fields.";
        StatusText.Foreground = new SolidColorBrush(Colors.Red);
        return;
      }

      try
      {
        ProjectCreator.Create(ProjectName.Text, AssemblyName.Text, GameTitle.Text, GameIdentifiers.Text, Hero.Value, Logo.Value, TargetPath.Value, platforms);
        StatusText.Text = "Project created successfully!";
        StatusText.Foreground = new SolidColorBrush(Colors.Green);
      }
      catch (Exception ex)
      {
        StatusText.Text = $"Error: {ex.Message}";
        StatusText.Foreground = new SolidColorBrush(Colors.Red);
        return;
      }
    }
  }
}
