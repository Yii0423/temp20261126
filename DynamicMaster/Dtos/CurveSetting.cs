using PropertyChanged;
using System.Collections.ObjectModel;

namespace DynamicMaster.Dtos
{
    /// <summary>
    /// 曲线设置
    /// </summary>
    [AddINotifyPropertyChangedInterface]
    public class CurveSetting
    {
        /// <summary>
        /// 序号
        /// </summary>
        public int Index { get; set; }
        /// <summary>
        /// 轴1ID
        /// </summary>
        public long Axis1Id { get; set; }
        /// <summary>
        /// 轴1名称
        /// </summary>
        public string Axis1Name { get; set; }
        /// <summary>
        /// 通道1索引
        /// </summary>
        public int Channel1Index { get; set; }
        /// <summary>
        /// 通道1
        /// </summary>
        public string Channel1Name { get; set; }
        /// <summary>
        /// 坐标下限1
        /// </summary>
        public double Min1 { get; set; }
        /// <summary>
        /// 坐标上限1
        /// </summary>
        public double Max1 { get; set; } = 100;
        /// <summary>
        /// 单位1
        /// </summary>
        public string Unit1 { get; set; }
        /// <summary>
        /// 轴2ID
        /// </summary>
        public long Axis2Id { get; set; }
        /// <summary>
        /// 轴2名称
        /// </summary>
        public string Axis2Name { get; set; }
        /// <summary>
        /// 通道2索引
        /// </summary>
        public int Channel2Index { get; set; }
        /// <summary>
        /// 通道2
        /// </summary>
        public string Channel2Name { get; set; }
        /// <summary>
        /// 坐标下限2
        /// </summary>
        public double Min2 { get; set; }
        /// <summary>
        /// 坐标上限2
        /// </summary>
        public double Max2 { get; set; } = 100;
        /// <summary>
        /// 单位2
        /// </summary>
        public string Unit2 { get; set; }
        /// <summary>
        /// 是否显示
        /// </summary>
        public bool IsVisible { get; set; } = true;
    }

    /// <summary>
    /// 曲线布局设置
    /// </summary>
    [AddINotifyPropertyChangedInterface]
    public class CurveLayoutSetting
    {
        /// <summary>
        /// 行数
        /// </summary>
        public int Rows { get; set; } = 1;
        /// <summary>
        /// 列数
        /// </summary>
        public int Cols { get; set; } = 1;
        /// <summary>
        /// 曲线布局设置项
        /// </summary>
        public ObservableCollection<CurveLayoutSettingItem> CurveLayoutSettingItems { get; set; } = new ObservableCollection<CurveLayoutSettingItem>();
    }

    /// <summary>
    /// 曲线布局设置项
    /// </summary>
    [AddINotifyPropertyChangedInterface]
    public class CurveLayoutSettingItem
    {
        /// <summary>
        /// 曲线序号
        /// </summary>
        public int CurveIndex { get; set; }
        /// <summary>
        /// 曲线名称
        /// </summary>
        public string CurveName { get; set; }
        /// <summary>
        /// 行
        /// </summary>
        public int Row { get; set; } = 1;
        /// <summary>
        /// 跨行数
        /// </summary>
        public int RowSpan { get; set; } = 1;
        /// <summary>
        /// 列
        /// </summary>
        public int Column { get; set; } = 1;
        /// <summary>
        /// 跨列数
        /// </summary>
        public int ColumnSpan { get; set; } = 1;
    }
}
