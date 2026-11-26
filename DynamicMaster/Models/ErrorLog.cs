using PropertyChanged;
using SqlSugar;

namespace DynamicMaster.Models
{
    /// <summary>
    /// 错误日志
    /// </summary>
    [AddINotifyPropertyChangedInterface]
    public class ErrorLog : BaseModel
    {
        /// <summary>
        /// 轴
        /// </summary>
        public string AxisName { get; set; }
        /// <summary>
        /// 代码
        /// </summary>
        public int Code { get; set; }
        /// <summary>
        /// 内容
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public string Content { get; set; }
    }
}
