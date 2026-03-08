using System.Windows;
using System.Windows.Controls;

namespace InstallerCreator.Controls
{
  public class PlaceholderTextBox : TextBox
  {
    public static readonly DependencyProperty PlaceholderProperty =
        DependencyProperty.Register(nameof(Placeholder), typeof(string), typeof(PlaceholderTextBox));

    public string Placeholder
    {
      get => (string)GetValue(PlaceholderProperty);
      set => SetValue(PlaceholderProperty, value);
    }
    protected override void OnTextChanged(TextChangedEventArgs e)
    {
      base.OnTextChanged(e);
      if (GetTemplateChild("placeholder") is TextBlock placeholder)
        placeholder.Visibility = string.IsNullOrEmpty(Text) ? Visibility.Visible : Visibility.Collapsed;
    }

    public override void OnApplyTemplate()
    {
      base.OnApplyTemplate();
      if (GetTemplateChild("placeholder") is TextBlock placeholder)
        placeholder.Visibility = string.IsNullOrEmpty(Text) ? Visibility.Visible : Visibility.Collapsed;
    }
  }
}