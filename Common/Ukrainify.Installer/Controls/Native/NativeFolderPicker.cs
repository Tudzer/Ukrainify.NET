using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace Ukrainify.Installer.Controls.Native
{
  public static class NativeFolderPicker
  {
    public static string PickFolder(Window owner, string title = null)
    {
      var dialog = (IFileOpenDialog)new FileOpenDialog();

      dialog.GetOptions(out var options);
      dialog.SetOptions(options | FOS.FOS_PICKFOLDERS | FOS.FOS_FORCEFILESYSTEM | FOS.FOS_PATHMUSTEXIST);

      if (!string.IsNullOrEmpty(title))
        dialog.SetTitle(title);

      var hwnd = new WindowInteropHelper(owner).Handle;

      if (dialog.Show(hwnd) != 0)
        return null;

      dialog.GetResult(out IShellItem item);

      item.GetDisplayName(SIGDN.SIGDN_FILESYSPATH, out IntPtr ptr);

      var path = Marshal.PtrToStringUni(ptr);
      Marshal.FreeCoTaskMem(ptr);

      return path;
    }
  }
}
