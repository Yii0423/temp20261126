using PropertyChanged;
using SqlSugar;

namespace DynamicMaster.Models
{
    /// <summary>
    /// 字典
    /// </summary>
    [AddINotifyPropertyChangedInterface]
    public class Dict : BaseModel
    {
        /// <summary>
        /// 父类ID
        /// </summary>
        public int ParentId { get; set; }
        /// <summary>
        /// 组
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public string Group { get; set; }
        /// <summary>
        /// 键
        /// </summary>
        public string Key { get; set; }
        /// <summary>
        /// 值
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public string Value { get; set; }
        /// <summary>
        /// 说明
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public string Description { get; set; }
    }
}
