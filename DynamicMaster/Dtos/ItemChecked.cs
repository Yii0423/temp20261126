using PropertyChanged;

namespace DynamicMaster.Dtos
{
    /// <summary>
    /// 通用的带选中效果的列表项(步骤方案)
    /// </summary>
    [AddINotifyPropertyChangedInterface]
    public class ItemChecked
    {
        /// <summary>
        /// 键
        /// </summary>
        public long Key { get; set; }
        /// <summary>
        /// 值1
        /// </summary>
        public string Value { get; set; }
        /// <summary>
        /// 值2
        /// </summary>
        public object Value2 { get; set; }
        /// <summary>
        /// 值3
        /// </summary>
        public object Value3 { get; set; }
        /// <summary>
        /// 是否选中
        /// </summary>
        public bool IsChecked { get; set; }
        /// <summary>
        /// 排序
        /// </summary>
        public int Sort { get; set; }
    }
}
