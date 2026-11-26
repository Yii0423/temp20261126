using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using DynamicMaster.Dtos;

namespace FittingMaster.Common.Helper
{
    /// <summary>
    /// 软件更新日志
    /// </summary>
    public class RefreshLogHelper
    {
        /// <summary>
        /// 版本更新日志
        /// </summary>
        public static readonly List<RefreshLog> Logs = new List<RefreshLog>
        {
            new RefreshLog
            {
                Version = "v1.0.0.0",
                ReleaseTime = new DateTime(2025, 3, 1, 8, 30, 0),
                VersionDescriptions = new List<string>
                {
                    "1.初始版本",
                }
            }
        };
        /// <summary>
        /// 当前版本号
        /// </summary>
        public static string Version = Logs.First().Version;
        /// <summary>
        /// 生成版本更新日志文件
        /// </summary>
        public static void ToTxt()
        {
            StringBuilder sb = new StringBuilder();
            foreach (var log in Logs)
            {
                sb.AppendLine($"[{log.Version}] {log.ReleaseTime:yyyy-MM-dd}");
                foreach (string item in log.VersionDescriptions)
                {
                    sb.AppendLine(item);
                }
                sb.AppendLine();
            }
            File.WriteAllText($"{AppDomain.CurrentDomain.BaseDirectory}更新日志.txt", sb.ToString());
        }
    }
}
