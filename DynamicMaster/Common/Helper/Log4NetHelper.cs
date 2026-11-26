using log4net;
using log4net.Config;
using System;
using System.IO;

namespace DynamicMaster.Common.Helper
{
    public class Log4NetHelper
    {
        /// <summary>
        /// Log4Net辅助器实例(单例)
        /// </summary>
        public static ILog Instance => Lazy.Value;
        private static readonly Lazy<ILog> Lazy = new Lazy<ILog>(Init);

        private Log4NetHelper() { }

        public static ILog Init()
        {
            XmlConfigurator.Configure(LogManager.CreateRepository("NETCoreRepository"), new FileInfo("log4net.config"));
            return LogManager.GetLogger("NETCoreRepository", "");
        }

        public static void Info(string msg)
        {
            Instance.Info(msg + "\n");
        }

        public static void Warn(string msg)
        {
            Instance.Warn(msg + "\n");
        }

        public static void Error(string msg)
        {
            Instance.Error(msg + "\n");
        }
    }
}
