using PropertyChanged;
using SqlSugar;

namespace DynamicMaster.Models
{
    /// <summary>
    /// 工艺
    /// </summary>
    [AddINotifyPropertyChangedInterface]
    public class Technology : BaseModel
    {
        /// <summary>
        /// 轴ID
        /// </summary>
        public long AxisId { get; set; }
        /// <summary>
        /// 标题
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public string Title { get; set; }
        /// <summary>
        /// 排序
        /// </summary>
        public int Sort { get; set; }
    }
}
