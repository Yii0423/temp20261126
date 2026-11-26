using SqlSugar;
using System;

namespace DynamicMaster.Common.Helper
{
    /// <summary>
    /// SqlSugar辅助器实例(单例)
    /// </summary>
    public class SqlSugarHelper
    {
        /// <summary>
        /// SqlSugar辅助器实例(单例)
        /// </summary>
        public static SqlSugarClient Instance => Init();
        private static readonly Lazy<SqlSugarClient> Lazy = new Lazy<SqlSugarClient>(Init);

        private SqlSugarHelper() { }

        /// <summary>
        /// 初始化
        /// </summary>
        /// <returns></returns>
        private static SqlSugarClient Init()
        {
            string dbPath = $"{AppDomain.CurrentDomain.BaseDirectory}DynamicMaster.db";
            SqlSugarClient sqlSugarScope = new SqlSugarClient(new ConnectionConfig
            {
                ConnectionString = $"Data Source={dbPath};",
                DbType = DbType.Sqlite,
                IsAutoCloseConnection = true
            });
            //按需开启日志
            if (true)
            {
                //sqlSugarScope.Aop.OnLogExecuting = (sql, param) =>
                //{
                //    param.Aggregate(sql, (current, sugarParameter) => current.Replace(sugarParameter.ParameterName, sugarParameter.Value1.ToStringEx())).ToCwBeautify();
                //    Log4NetHelper.Error(sql);
                //};
            }
            return sqlSugarScope;
        }

        /// <summary>
        /// 创建表
        /// </summary>
        /// <param name="backup">是否为备份操作</param>
        /// <param name="stringDefaultLength">字符串默认长度</param>
        /// <param name="types">表对应类</param>

        public static void CreateTable(bool backup = false, int stringDefaultLength = 100, params Type[] types)
        {
            Instance.CodeFirst.SetStringDefaultLength(stringDefaultLength);
            Instance.DbMaintenance.CreateDatabase();
            if (backup)
            {
                Instance.CodeFirst.BackupTable().InitTables(types);
            }
            else
            {
                Instance.CodeFirst.InitTables(types);
            }
        }
    }
}
