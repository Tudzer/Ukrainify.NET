using System;
using System.Runtime.InteropServices;

namespace Ukrainify.Installer.Controls.Native
{
  [ComImport]
  [Guid(NativeDialogGuids.FileOpenDialogClassId)]
  class FileOpenDialog
  {
  }

  [ComImport]
  [Guid(NativeDialogGuids.IFileOpenDialogInterfaceId)]
  [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
  interface IFileOpenDialog : IFileDialog
  {
    void GetResults();
    void GetSelectedItems();
  }

  [ComImport]
  [Guid(NativeDialogGuids.IFileDialogInterfaceId)]
  [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
  interface IFileDialog
  {
    [PreserveSig] int Show(IntPtr parent);

    void SetFileTypes();
    void SetFileTypeIndex(uint iFileType);
    void GetFileTypeIndex(out uint piFileType);
    void Advise();
    void Unadvise(uint dwCookie);
    void SetOptions(FOS fos);
    void GetOptions(out FOS pfos);
    void SetDefaultFolder(IShellItem psi);
    void SetFolder(IShellItem psi);
    void GetFolder(out IShellItem ppsi);
    void GetCurrentSelection(out IShellItem ppsi);
    void SetFileName([MarshalAs(UnmanagedType.LPWStr)] string pszName);
    void GetFileName(out string pszName);
    void SetTitle([MarshalAs(UnmanagedType.LPWStr)] string pszTitle);
    void SetOkButtonLabel();
    void SetFileNameLabel();
    void GetResult(out IShellItem ppsi);
    void AddPlace();
    void SetDefaultExtension();
    void Close(int hr);
    void SetClientGuid();
    void ClearClientData();
    void SetFilter();
  }

  [ComImport]
  [Guid(NativeDialogGuids.IShellItemInterfaceId)]
  [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
  interface IShellItem
  {
    void BindToHandler();
    void GetParent();
    void GetDisplayName(SIGDN sigdnName, out IntPtr ppszName);
    void GetAttributes();
    void Compare();
  }

  enum SIGDN : uint
  {
    SIGDN_FILESYSPATH = 0x80058000
  }

  [Flags]
  enum FOS : uint
  {
    FOS_PICKFOLDERS = 0x00000020,
    FOS_FORCEFILESYSTEM = 0x00000040,
    FOS_PATHMUSTEXIST = 0x00000800
  }
}