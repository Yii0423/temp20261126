using Newtonsoft.Json;
using PropertyChanged;
using System.Windows.Media;
using UTMTopCS.Model.Config;

namespace PressFittingMaster.Dtos
{
    /// <summary>
    /// 示值项
    /// </summary>
    [AddINotifyPropertyChangedInterface]
    public class IndicationValue
    {
        /// <summary>
        /// ID
        /// </summary>
        public long Id { get; set; }
        /// <summary>
        /// 轴ID
        /// </summary>
        public long AxisId { get; set; }
        /// <summary>
        /// 通道索引
        /// </summary>
        public int ChannelIndex { get; set; }
        /// <summary>
        /// 轴名称
        /// </summary>
        public string AxisName { get; set; }
        /// <summary>
        /// 电气参数
        /// </summary>
        public ushort Type { get; set; }
        /// <summary>
        /// 电气参数(文本)
        /// </summary>
        [JsonIgnore]
        public string TypeTxt => UGlobalData.SensorTypeDic.ContainsKey(Type) ? UGlobalData.SensorTypeDic[Type] : "";
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 实时值
        /// </summary>
        [JsonIgnore]
        public double Value { get; set; }
        /// <summary>
        /// 绝对码
        /// </summary>
        [JsonIgnore]
        public double AbsCode { get; set; }
        /// <summary>
        /// 相对码
        /// </summary>
        [JsonIgnore]
        public double RelCode { get; set; }
        /// <summary>
        /// 速度值
        /// </summary>
        [JsonIgnore]
        public double SpeedValue { get; set; }
        /// <summary>
        /// 单位
        /// </summary>
        public ushort Unit { get; set; }
        /// <summary>
        /// 单位(文本)
        /// </summary>
        [JsonIgnore]
        public string UnitTxt => UGlobalData.SensorType1Dic.ContainsKey(Unit) ? UGlobalData.SensorType1Dic[Unit] : "";
        /// <summary>
        /// 小数位精度
        /// </summary>
        public int Digits { get; set; } = 3;
        /// <summary>
        /// 排序
        /// </summary>
        public int Sort { get; set; }
        /// <summary>
        /// 是否选中-值
        /// </summary>
        public bool IsChecked { get; set; }
        /// <summary>
        /// 是否选中-绝对码
        /// </summary>
        public bool IsChecked1 { get; set; }
        /// <summary>
        /// 是否选中-相对码
        /// </summary>
        public bool IsChecked2 { get; set; }
        /// <summary>
        /// 是否选中-速度值
        /// </summary>
        public bool IsChecked3 { get; set; }
        /// <summary>
        /// 是否显示清零
        /// </summary>
        public bool ShowClear { get; set; }
        /// <summary>
        /// 背景色
        /// </summary>
        public Brush Background { get; set; }
    }
}
