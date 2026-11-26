using PropertyChanged;
using UTMTopCS.Enum;

namespace DynamicMaster.Models
{
    /// <summary>
    /// 步骤详情
    /// </summary>
    public class StepDetail
    {
        /// <summary>
        /// 通道ID
        /// </summary>
        public long ChannelId { get; set; }
        /// <summary>
        /// 步骤循环类型
        /// </summary>
        public StepCirculateType CirculateType { get; set; }
        /// <summary>
        /// 步骤循环值(次数)
        /// </summary>
        public int CirculateValue { get; set; } = 1;
        /// <summary>
        /// 步骤循环值(时间s)
        /// </summary>
        public float CirculateTime { get; set; }
        /// <summary>
        /// 步骤循环进度
        /// </summary>
        public float CirculateSchedule { get; set; }
    }

    /// <summary>
    /// 步骤循环类型
    /// </summary>
    public enum StepCirculateType
    {
        /// <summary>
        /// 按周期
        /// </summary>
        ByCycle = 0,
        /// <summary>
        /// 按时间(s)
        /// </summary>
        ByTime = 1
    }

    /// <summary>
    /// 周期加载步骤
    /// </summary>
    [AddINotifyPropertyChangedInterface]
    public class PeriodStep : StepDetail
    {
        /// <summary>
        /// 波形
        /// </summary>
        public UStepWave Wave { get; set; }
        /// <summary>
        /// 起点
        /// </summary>
        public float Origin { get; set; }
        /// <summary>
        /// 振幅
        /// </summary>
        public float Amplitude { get; set; }
        /// <summary>
        /// 频率
        /// </summary>
        public float Frequency { get; set; }
    }

    /// <summary>
    /// 直线加载步骤(按时间)
    /// </summary>
    [AddINotifyPropertyChangedInterface]
    public class SpeedStepByTime : StepDetail
    {
        /// <summary>
        /// 目标
        /// </summary>
        public float Target { get; set; }
        /// <summary>
        /// 时间(s)
        /// </summary>
        public float Time { get; set; }
    }

    /// <summary>
    /// 直线加载步骤(按速度)
    /// </summary>
    [AddINotifyPropertyChangedInterface]
    public class SpeedStepBySpeed : StepDetail
    {
        /// <summary>
        /// 目标
        /// </summary>
        public float Target { get; set; }
        /// <summary>
        /// 速度
        /// </summary>
        public float Speed { get; set; }
        /// <summary>
        /// 加速度
        /// </summary>
        public float Acceleration { get; set; }
    }
}
