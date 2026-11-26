using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using UTMTopCS.Enum;
using UTMTopCS.Helper;

namespace UTMTopCS.Model.Config
{
    /// <summary>
    /// 控制器一般配置
    /// </summary>
    public class ControlNormalSetting
    {
        public List<Formula> FormulaList { get; set; } = new List<Formula>();
        public List<Sensor> SensorList { get; set; } = new List<Sensor>();

        public List<AxisNormalConfig> AxisNormalConfigList { get; set; }=new List<AxisNormalConfig>();

        /// <summary>
        /// 采样数据配置
        /// </summary>
        [Description("采样数据配置")]
        public List<SampleConfig> SampleConfigList { get; set; } = new List<SampleConfig>();

        public void Save()
        {
            XmlHelper.SerializeToXml<ControlNormalSetting>(this,"");
        }
    }

    public class AxisNormalConfig
    {
        public long Id { get; set; }
        /// <summary>
        /// 设备名称
        /// </summary>
        [Description("设备名称")]
        public string Name { get; set; }
        /// <summary>
        /// Ip地址
        /// </summary>
        [Description("Ip地址")]
        public string Ip { get; set; }
        public uint HostPort { get; set; }
        public uint DevicePort { get; set; }
        public string ConnectStr { get{ return $"[Connect]Dll = EthernetLow.dll;Type=Host;IP={Ip};HostPort={HostPort};DevicePort={DevicePort};pbNewData=1;"; } }


    }

    public class Formula
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public List<Tag> Tags { get; set; }
        public List<ControlStep> ControlSteps { get; set; }
    }
    public class Tag
    {
        public long Id { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 符号
        /// </summary>
        public string Symbol { get; set; }
        /// <summary>
        /// 单位
        /// </summary>
        public string Unit { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        public string Description { get; set; }
    }

    /// <summary>
    /// 控制步骤
    /// </summary>
    public class ControlStep
    {

        public long Id { get; set; }
        public string No { get; set; }
        public long AxisId { get; set; }
        /// <summary>
        /// 用于记录循环子对象的父Id
        /// </summary>
        public long? ParentId { get; set; }

        public ControlMode Mode { get; set; }
        /// <summary>
        /// 是否同步
        /// </summary>
        public bool LoadLevel { get; set; }

        public ControlStepDetail StepDetail { get; set; }

        public string Description { get; set; }
    }
    public class ControlStepDetail
    {

        /// <summary>
        /// 控制方式-通道Id-（通道跟随步骤、目标跟随步骤、周期加载步骤、速度加载步骤）
        /// </summary>
        public long ChannelId { get; set; }

        /// <summary>
        /// 离合参数值-（通道跟随步骤、目标跟随步骤）
        /// </summary>
        public float ClutchValue { get; set; }

        /// <summary>
        /// 离合类型-（通道跟随步骤、目标跟随步骤）
        /// </summary>
        public uint ClutchType { get; set; }

        /// <summary>
        /// 跟随基数-（通道跟随步骤、目标跟随步骤）
        /// </summary>
        public float Base { get; set; }

        /// <summary>
        /// 跟随比例-（通道跟随步骤、目标跟随步骤）
        /// </summary>
        public float Ratio { get; set; }

        /// <summary>
        /// 跟随的通道id-（通道跟随步骤）
        /// </summary>
        public long FollowChannelId { get; set; }

        /// <summary>
        /// 零点或速度均值-（周期加载步骤）
        /// </summary>
        public float Zero { get; set; }

        /// <summary>
        /// 频率和振幅过渡系数 0:不启用  1~255：过度系数值，由下位机自行解释-（周期加载步骤、速度加载步骤）
        /// </summary>
        public uint SmoothValue { get; set; }

        /// <summary>
        /// 周期数-（周期加载步骤、循环步骤）
        /// </summary>
        public uint Count { get; set; }

        /// <summary>
        /// 相位角-（周期加载步骤）
        /// </summary>
        public uint Phase { get; set; }

        /// <summary>
        /// 频率-（周期加载步骤）
        /// </summary>
        public float Frequency { get; set; }

        /// <summary>
        /// 半波类型 0:不启用 1：启用半波  2：启用连续半波-（周期加载步骤）
        /// </summary>
        public uint Half { get; set; }

        /// <summary>
        /// 占空比-（周期加载步骤）
        /// </summary>
        public uint Duty { get; set; }

        /// <summary>
        /// 振幅-（周期加载步骤）
        /// </summary>
        public float Amplitude { get; set; }

        /// <summary>
        /// 控制波形-（周期加载步骤）
        /// </summary>
        public ControlWave Wave { get; set; }

        /// <summary>
        /// 保持时间-（速度加载步骤）
        /// </summary>
        public uint HoldTime { get; set; }

        /// <summary>
        /// 保持通道ID-(速度加载步骤）
        /// </summary>
        public long HoldChannelId { get; set; }

        /// <summary>
        /// 目标值-（速度加载步骤）
        /// </summary>
        public float TargetValue { get; set; }

        /// <summary>
        /// 目标属性-（速度加载步骤）
        /// </summary>
        public uint TargetProp { get; set; }

        /// <summary>
        /// 目标通道-(速度加载步骤)
        /// </summary>
        public long TargetChannelId { get; set; }

        /// <summary>
        /// 控制速度-（速度加载步骤）
        /// </summary>
        public float LoadSpeed { get; set; }

        /// <summary>
        /// 控制方向 0：'O'，1：'P'，2：'N'-（速度加载步骤）
        /// </summary>
        public uint LoadDir { get; set; }
    }

    /// <summary>
    /// 传感器
    /// </summary>
    public class Sensor
    {
        public bool IsUsed { get; set; }
        public long ChannelId { get; set; }
        
        public long Id { get; set; }
        public string Name { get; set; }

        #region 杂项参数
        /// <summary>
        /// 电器分类
        /// </summary>
        [Description("电气分类")]
        public ushort Type { get; set; }
        /// <summary>
        /// 物理分类
        /// </summary>
        [Description("物理分类")]
        public ushort Type1 { get; set; }
        /// <summary>
        /// (正向)控制入口
        /// </summary>
        [Description("(正向)控制入口")]
        public float CtrlEntry { get; set; }
        /// <summary>
        /// (负向)控制入口
        /// </summary>
        [Description("(负向)控制入口")]
        public float CtrlEntry2 { get; set; }
        /// <summary>
        /// 正向满量程
        /// </summary>
        [Description("正向满量程")]
        public float PostFull { get; set; }
        /// <summary>
        /// 反向满量程
        /// </summary>
        [Description("反向满量程")]
        public float NegFull { get; set; }
        /// <summary>
        /// 保持提前系数
        /// </summary>
        [Description("保持提前系数")]
        public float HoldPrf { get; set; }
        /// <summary>
        /// 保持速度系数
        /// </summary>
        [Description("保持速度系数")]
        public float HoldSpeed { get; set; }
        /// <summary>
        /// 保持制动系数
        /// </summary>
        [Description("保持制动系数")]
        public float HoldBrake { get; set; }
        /// <summary>
        /// 开环安全阈值
        /// </summary>
        [Description("开环安全阈值")]
        public float IdleThreshold { get; set; }
        /// <summary>
        /// 加载过程过速阈值
        /// </summary>
        [Description("加载过程过速阈值")]
        public float SpeedThreshold { get; set; }
        /// <summary>
        /// 卸载延时(s)
        /// </summary>
        [Description("卸载延时(s)")]
        public ushort UnloadDelayTime { get; set; }
        /// <summary>
        /// 卸载码
        /// </summary>
        [Description("卸载码")]
        public uint UnloadDelayCode { get; set; }
        /// <summary>
        /// 默认刚度系数
        /// </summary>
        [Description("默认刚度系数")]
        public float Modulus { get; set; }
        /// <summary>
        /// 通道映射值
        /// </summary>
        public int ChannelMap { get; set; }
        #endregion

        #region PID参数
        [Description("分段数")]
        public ushort Segs { get; set; }
        /// <summary>
        /// PID集合（集合长度不能超过5）
        /// </summary>
        public List<PID> PIDList { get; set; } = new List<PID>();
        #endregion

        #region 校准表参数
        [Description("默认校准表零点")]
        public int Tare { get; set; }
        [Description("校准表项数")]
        public ushort CaliSegs { get; set; }

        /// <summary>
        /// 正方向校准点集合（集合长度在  2~16）
        /// </summary>
        public List<CaliTable> PositiveCaliTableList { get; set; } = new List<CaliTable>();
        /// <summary>
        /// 正方向校准点集合（集合长度在  2~16）
        /// </summary>
        public List<CaliTable> OppositeCaliTableList { get; set; } = new List<CaliTable>();
        #endregion

    }
    public class PID
    {
        public long Id { get; set; }
        public float Value { get; set; }
        public ushort KP { get; set; }
        public ushort KI { get; set; }
        public ushort KD { get; set; }
    }
    /// <summary>
    /// 校准点
    /// </summary>
    public class CaliTable
    {
        public long Id { get; set; }
        public float Value { get; set; }
        public int Code { get; set; }
    }

    public class SampleConfig
    {
        public string Name { get; set; }
        public long ChannelId { get; set; }
    }
}
