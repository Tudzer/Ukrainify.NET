using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace InstallerCreator.Controls
{
  /// <summary>
  /// Interaction logic for DirectoryPicker.xaml
  /// </summary>
  public partial class DirectoryPicker : UserControl
  {
    public event EventHandler? ValueChanged;
    private DispatcherTimer _debounceTimer;

    public string Caption
    {
      get { return (string)GetValue(CaptionProperty); }
      set { SetValue(CaptionProperty, value); }
    }

    public string Value 
    { 
      get => Input.Text; 
      set => Input.Text = value; 
    }

    public DirectoryPicker()
    {
      InitializeComponent();
      
      _debounceTimer = new DispatcherTimer
      {
        Interval = TimeSpan.FromMilliseconds(500)
      };
      _debounceTimer.Tick += (s, e) => {
        _debounceTimer.Stop();
        ValueChanged?.Invoke(this, EventArgs.Empty);
      };
      
      Input.TextChanged += (s, e) => {
        _debounceTimer.Stop();
        _debounceTimer.Start();
      };
    }

    public static readonly DependencyProperty CaptionProperty =
      DependencyProperty.Register(
        "Caption",
        typeof(string),
        typeof(DirectoryPicker),
        new PropertyMetadata(string.Empty)
      );

    private void BrowseButton_Click(object sender, RoutedEventArgs e)
    {
      var dialog = new System.Windows.Forms.FolderBrowserDialog();
      dialog.Description = Caption;
      dialog.ShowNewFolderButton = true;
      
      if (!string.IsNullOrEmpty(Input.Text))
      {
        dialog.SelectedPath = Input.Text;
      }

      var result = dialog.ShowDialog();
      if (result == System.Windows.Forms.DialogResult.OK)
      {
        Input.Text = dialog.SelectedPath;

        _debounceTimer.Stop();
        ValueChanged?.Invoke(this, EventArgs.Empty);
      }
    }
  }
}
