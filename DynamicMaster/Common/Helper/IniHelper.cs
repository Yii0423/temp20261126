using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace DynamicMaster.Common.Helper
{
    /// <summary>
    /// Ini文件读取辅助类
    /// </summary>
    public class IniHelper
    {
        #region IniHelper

        /// <summary>
        /// 文件路径
        /// </summary>
        private string _path;

        /// <summary>
        /// 构造函数
        /// </summary>
        public IniHelper(string path)
        {
            _path = path;
            if (!File.Exists(path)) File.Create(path);
        }

        #endregion

        #region 读写INI文件相关

        [DllImport("kernel32.dll", EntryPoint = "WritePrivateProfileString", CharSet = CharSet.Ansi)]
        private static extern long WritePrivateProfileString(string section, string key, string val, string filePath);

        [DllImport("kernel32.dll", EntryPoint = "GetPrivateProfileString", CharSet = CharSet.Ansi)]
        private static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retVal, int size, string filePath);

        #endregion

        #region 读写操作（字符串）

        /// <summary>
        /// 写值
        /// </summary>
        /// <param name="section">配置节</param>
        /// <param name="key">键名</param>
        /// <param name="value">键值</param>
        public string WriteValue(string section, string key, string value)
        {
            try
            {
                WritePrivateProfileString(section, key, value, _path);
                return "success";
            }
            catch (Exception ex) { return "error:" + ex.Message; }
        }

        /// <summary>
        /// 读值
        /// </summary>
        /// <param name="section">配置节</param>
        /// <param name="key">键名</param>
        /// <returns></returns>
        public string ReadValue(string section, string key)
        {
            try
            {
                var temp = new StringBuilder(255);
                GetPrivateProfileString(section, key, "", temp, 255, _path);
                return temp.ToString();
            }
            catch (Exception ex) { return "error:" + ex.Message; }
        }

        #endregion
    }
}
