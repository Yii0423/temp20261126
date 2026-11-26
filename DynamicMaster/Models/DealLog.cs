using PropertyChanged;
using SqlSugar;

namespace DynamicMaster.Models
{
    /// <summary>
    /// 操作日志
    /// </summary>
    [AddINotifyPropertyChangedInterface]
    public class DealLog : BaseModel
    {
        /// <summary>
        /// 工位
        /// </summary>
        public int Station { get; set; }
        /// <summary>
        /// 操作
        /// </summary>
        public DealLogType Type { get; set; }
        /// <summary>
        /// 关联数据ID
        /// </summary>
        public int CorrelationId { get; set; }
        /// <summary>
        /// 修改前的内容
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public string ContentOld { get; set; }
        /// <summary>
        /// 修改后的内容
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public string ContentNew { get; set; }
        /// <summary>
        /// 操作人
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public string User { get; set; }
    }

    /// <summary>
    /// 操作日志类型
    /// </summary>
    public enum DealLogType
    {
        登录 = 0,
        重新连接 = 1,
        新增步骤方案 = 10,
        编辑步骤方案 = 11,
        删除步骤方案 = 12,
        手动停止 = 9998,
        清除报警 = 9999,
    }
}
