using Newtonsoft.Json;
using PropertyChanged;

namespace DynamicMaster.Dtos
{
    /// <summary>
    /// 通道
    /// </summary>
    [AddINotifyPropertyChangedInterface]
    public class Channel
    {
        /// <summary>
        /// 通道ID
        /// </summary>
        public long Id { get; set; }
        /// <summary>
        /// 所属轴ID
        /// </summary>
        public long AxisId { get; set; }
        /// <summary>
        /// 通道索引
        /// </summary>
        public int Index { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 控制量
        /// </summary>
        [JsonIgnore]
        public int Control { get; set; }
    }
}
