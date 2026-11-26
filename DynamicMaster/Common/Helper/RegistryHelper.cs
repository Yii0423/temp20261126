using Microsoft.Win32;

namespace PressFittingMaster.Common.Helper
{
    /// <summary>
    /// 注册表辅助
    /// </summary>
    public static class RegistryHelper
    {
        private const string RunRegistryKey = "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run";

        public static bool IsAutoStartEnabled()
        {
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RunRegistryKey, false))
            {
                return key.GetValue(System.Diagnostics.Process.GetCurrentProcess().ProcessName) != null;
            }
        }

        public static void EnableAutoStart()
        {
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RunRegistryKey, true))
            {
                key.SetValue(System.Diagnostics.Process.GetCurrentProcess().ProcessName, System.Reflection.Assembly.GetEntryAssembly().Location);
            }
        }

        public static void DisableAutoStart()
        {
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RunRegistryKey, true))
            {
                key.DeleteValue(System.Diagnostics.Process.GetCurrentProcess().ProcessName, false);
            }
        }
    }
}
