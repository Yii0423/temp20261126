using PropertyChanged;
using SqlSugar;
using System;

namespace DynamicMaster.Models
{
    /// <summary>
    /// 生产数据
    /// </summary>
    [AddINotifyPropertyChangedInterface]
    public class ProductData : BaseModel
    {
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 试件编号
        /// </summary>
        public string Number { get; set; }
        /// <summary>
        /// 曲线设置
        /// </summary>
        public string CurveManageConfig { get; set; }
        /// <summary>
        /// 布局设置
        /// </summary>
        public string PlotLayoutConfig { get; set; }
        /// <summary>
        /// 步骤方案
        /// </summary>
        public string Steps { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime EndTime { get; set; } = DateTime.Now;
        /// <summary>
        /// 生产状态
        /// 未开始=0
        /// 运行中=1
        /// 已结束=2
        /// 手动停止=3
        /// 报警停止=4
        /// </summary>
        public ProductState State { get; set; }
        /// <summary>
        /// 是否选中
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public bool IsChecked { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public string Description { get; set; }
    }

    /// <summary>
    /// 生产状态
    /// 未开始=0
    /// 运行中=1
    /// 已结束=2
    /// 手动停止=3
    /// 报警停止=4
    /// </summary>
    public enum ProductState
    {
        /// <summary>
        /// 未开始
        /// </summary>
        Default = 0,
        /// <summary>
        /// 运行中
        /// </summary>
        Started = 1,
        /// <summary>
        /// 已结束
        /// </summary>
        Ended = 2,
        /// <summary>
        /// 手动停止
        /// </summary>
        HandStopped = 3,
        /// <summary>
        /// 报警停止
        /// </summary>
        ErrorStopped = 4
    }

    /// <summary>
    /// 生产采集数据
    /// </summary>
    public class ProductDataGather : BaseModel
    {
        /// <summary>
        /// 生产数据ID
        /// </summary>
        public int ProductDataId { get; set; }
        /// <summary>
        /// 轴ID
        /// </summary>
        public long AxisId { get; set; }
        /// <summary>
        /// 通道1示值
        /// </summary>
        public float Channel1Value { get; set; }
        /// <summary>
        /// 通道2示值
        /// </summary>
        public float Channel2Value { get; set; }
        /// <summary>
        /// 通道3示值
        /// </summary>
        public float Channel3Value { get; set; }
        /// <summary>
        /// 控制器数据上送时间
        /// </summary>
        public double Time { get; set; }
    }
}
