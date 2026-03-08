using System;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace InstallerCreator.Controls
{
  /// <summary>
  /// Interaction logic for FilePicker.xaml
  /// </summary>
  public partial class FilePicker : UserControl
  {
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

    public FilePicker()
    {
      InitializeComponent();
    }

    public static readonly DependencyProperty CaptionProperty =
      DependencyProperty.Register(
        "Caption",
        typeof(string),
        typeof(FilePicker)
      );

    private void Input_PreviewDragOver(object sender, DragEventArgs e)
    {
      e.Effects = GetSinglePngFile(e) != null ? DragDropEffects.Copy : DragDropEffects.None;
      e.Handled = true;
    }

    private void Input_PreviewDrop(object sender, DragEventArgs e)
    {
      Input.Text = GetSinglePngFile(e);
    }

    private void BrowseButton_Click(object sender, RoutedEventArgs e)
    {
      var dialog = new OpenFileDialog
      {
        Title = "Select Image File",
        Filter = "PNG Files (*.png)|*.png|All Files (*.*)|*.*",
        CheckFileExists = true,
        CheckPathExists = true
      };

      if (dialog.ShowDialog() == true)
      {
        Input.Text = dialog.FileName;
      }
    }

    private string? GetSinglePngFile(DragEventArgs e)
    {
      if (e.Data.GetDataPresent(DataFormats.FileDrop))
      {
        var files = e.Data.GetData(DataFormats.FileDrop) as string[];
        if (files != null && files.Length == 1)
        {
          var file = files[0];
          if (file.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
          {
            return file;
          }
        }
      }

      return null;
    }
  }
}
