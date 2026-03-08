using System.Collections.ObjectModel;
using System.ComponentModel;
using Ukrainify.Installer.Models;

namespace Ukrainify.Installer.ViewModels
{
  public class InstallationsViewModel : INotifyPropertyChanged
  {
    private ObservableCollection<Installation> installations = new ObservableCollection<Installation>();
    private Installation selectedInstallation;
    private bool isLocalizing = false;

    public ObservableCollection<Installation> Installations
    {
      get { return installations; }
      set
      {
        installations = value;
        OnPropertyChanged(nameof(Installations));
        OnPropertyChanged(nameof(CanPlay));
      }
    }

    public Installation SelectedInstallation
    {
      get { return selectedInstallation; }
      set
      {
        selectedInstallation = value;
        OnPropertyChanged(nameof(SelectedInstallation));
        OnPropertyChanged(nameof(CanPlay));
        OnPropertyChanged(nameof(CanShowPlayButton));
      }
    }

    public bool IsLocalizing
    {
      get { return isLocalizing; }
      set
      {
        if (isLocalizing == value) return; // Only proceed if value actually changes
        
        isLocalizing = value;
        System.Diagnostics.Debug.WriteLine($"IsLocalizing changed to: {value}");
        OnPropertyChanged(nameof(IsLocalizing));
        OnPropertyChanged(nameof(IsNotLocalizing));
        OnPropertyChanged(nameof(CanPlay));
        OnPropertyChanged(nameof(CanShowPlayButton));
      }
    }
    public bool IsNotLocalizing => !IsLocalizing;

    public bool CanShowPlayButton => SelectedInstallation != null && IsNotLocalizing;

    public bool CanPlay => SelectedInstallation != null && !IsLocalizing && 
    (SelectedInstallation.Platform != null || SelectedInstallation.Distribution.IsLaunchable);

    public event PropertyChangedEventHandler PropertyChanged;

    protected virtual void OnPropertyChanged(string propertyName)
    {
      PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
  }
}
