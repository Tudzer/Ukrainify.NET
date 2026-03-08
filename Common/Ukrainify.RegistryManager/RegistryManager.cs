using Microsoft.Win32;
using System.Security.AccessControl;

namespace Ukrainify.RegistryExtensions
{
  public static class RegistryExtensions
  {
    public static object GetRegistryValue(RegistryHive hive, RegistryView view, string keyName, string valueName)
    {
      using (var baseKey = RegistryKey.OpenBaseKey(hive, view))
      {
        using (var subKey = baseKey.OpenSubKey(keyName, RegistryKeyPermissionCheck.ReadSubTree, RegistryRights.ReadKey))
        {
          if (subKey != null)
          {
            var value = subKey.GetValue(valueName);
            return value;
          }
        }
      }
      return null;
    }

    public static bool SetRegistryValue(RegistryHive hive, RegistryView view, string keyName, string valueName, object value)
    {
      using (var baseKey = RegistryKey.OpenBaseKey(hive, view))
      {
        using (var subKey = baseKey.OpenSubKey(keyName, RegistryKeyPermissionCheck.ReadSubTree, RegistryRights.ReadKey))
        {
          if (subKey != null)
          {
            subKey.SetValue(valueName, value);
            return true;
          }
        }
      }
      return false;
    }
  }
}
