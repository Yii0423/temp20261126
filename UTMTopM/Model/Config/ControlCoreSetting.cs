using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Dynamic;
using System.Reflection;
using System.Text;
using UTMTopCS.Enum;

namespace UTMTopCS.Model.Config
{
    /// <summary>
    /// 控制器核心配置
    /// </summary>
    public class ControlCoreSetting
    {      
        /// <summary>
        /// 轴列表
        /// </summary>
        [Description("轴列表")]
        public List<Axis> AxisList { get; set; }=new List<Axis>();

        /// <summary>
        /// 开关配置
        /// </summary>
        [Description("开关配置")]
        public List<IOConfig> IOConfigList { get; set; }=new List<IOConfig>();

        public List<Channel> ChannelList { get; set; } = new List<Channel>();
    }

    /// <summary>
    /// 轴
    /// </summary>
    public class Axis
    {
        public long Id { get; set; }

        [Description("机型")]
        public UTMMachineType MachineType { get; set; }
        /// <summary>
        /// 波特率
        /// </summary>
        [Description("波特率")]
        public uint Baud { get; set; }
        /// <summary>
        /// 数据上送频率
        /// </summary>
        [Description("数据上送频率")]
        public uint SendFreq { get; set; }
        /// <summary>
        /// 设备编号
        /// </summary>
        [Description("设备编号")]
        public string Serial { get; set; }
        /// <summary>
        /// Mac地址
        /// </summary>
        [Description("Mac地址")]
        public string Mac { get; set; }


        #region PWM 比例阀的参数
        /// <summary>
        /// 最大开度
        /// </summary>
        [Description("最大开度")]
        public uint PwmMax { get; set; }
        /// <summary>
        /// A相初始开度
        /// </summary>
        [Description("A相初始开度")]
        public uint PwmA { get; set; }
        /// <summary>
        /// B相初始开度					
        /// </summary>
        [Description("B相初始开度")]
        public uint PwmB { get; set; }
        /// <summary>
        /// 上升时间(s)
        /// </summary>
        [Description("上升时间(s)")]
        public float PwmUp { get; set; }
        /// <summary>
        /// 下降时间(s)
        /// </summary>
        [Description("下降时间(s)")]
        public float PwmDn { get; set; }
        /// <summary>
        /// 基础频率(Hz)
        /// </summary>
        [Description("基础频率(Hz)")]
        public float PwmBase { get; set; }
        /// <summary>
        /// 颤振频率(Hz)
        /// </summary>
        [Description("颤振频率(Hz)")]
        public float PwmFreq { get; set; }
        /// <summary>
        /// 颤振幅度(%)
        /// </summary>
        [Description("颤振幅度(%)")]
        public float PwmAmpl { get; set; }
        #endregion

        #region 控制参数
        /// <summary>
        /// 最大控制量
        /// </summary>
        [Description("最大控制量")]
        public uint CtrlMax { get; set; }
        /// <summary>
        /// 最大控制量保护
        /// </summary>
        [Description("最大控制量保护")]
        public ushort CtrlMaxCnt { get; set; }
        /// <summary>
        /// 单次最大控制量
        /// </summary>
        [Description("单次最大控制量")]
        public ushort CtrlOnceMax { get; set; }
        /// <summary>
        /// 单次最小控制量
        /// </summary>
        [Description("单次最小控制量")]
        public ushort CtrlOnceMin { get; set; }
        /// <summary>
        /// 初始控制量
        /// </summary>
        [Description("初始控制量")]
        public int CtrlOpen { get; set; }
        /// <summary>
        /// 回退控制量
        /// </summary>
        [Description("回退控制量")]
        public uint CtrlBack { get; set; }
        /// <summary>
        /// 运行方向
        /// </summary>
        [Description("运行方向")]
        public bool CtrlDir { get; set; }
        /// <summary>
        /// 中位控制量
        /// </summary>
        [Description("中位控制量")]
        public int CtrlMiddle { get; set; }
        /// <summary>
        /// 卸载延时(s)
        /// </summary>
        [Description("卸载延时(s)")]
        public uint CtrlUnloadDelay { get; set; }
        /// <summary>
        /// 丝杆卸载延时(s)
        /// </summary>
        [Description("丝杆卸载延时(s)")]
        public uint CtrlUnloadDelay2 { get; set; }
        /// <summary>
        /// 停止延时(s)
        /// </summary>
        [Description("停止延时(s)")]
        public uint CtrlStopDelay { get; set; }
        /// <summary>
        /// 伺服阀换向开度
        /// </summary>
        [Description("伺服阀换向开度")]
        public uint CtrlBack2 { get; set; }
        /// <summary>
        /// 伺服阀中位开度
        /// </summary>
        [Description("伺服阀中位开度")]
        public uint CtrlMiddle2 { get; set; }
        /// <summary>
        /// 位置限位下限
        /// </summary>
        [Description("位置限位下限")]
        public float CtrlLoPosi { get; set; }
        /// <summary>
        /// 位置限位上限
        /// </summary>
        [Description("位置限位上限")]
        public float CtrlHiPosi { get; set; }
        #endregion

        #region 特有参数
        /// <summary>
        /// 第0组手控盒快速速度
        /// </summary>
        [Description("第0组手控盒快速速度")]
        public uint SpecKbQspd0 { get; set; }
        /// <summary>
        /// 第0组手控盒慢速速度
        /// </summary>
        [Description("第0组手控盒慢速速度")]
        public uint SpecKbSspd0 { get; set; }
        /// <summary>
        /// 第1组手控盒快速速度
        /// </summary>
        [Description("第1组手控盒快速速度")]
        public uint SpecKbQspd1 { get; set; }
        /// <summary>
        /// 第1组手控盒慢速速度
        /// </summary>
        [Description("第1组手控盒慢速速度")]
        public uint SpecKbSspd1 { get; set; }
        /// <summary>
        /// 默认保护使能
        /// </summary>
        [Description("默认保护使能")]
        public ushort SpecProtect { get; set; }
        #endregion
    }

    /// <summary>
    /// 通道
    /// </summary>ss
    public class Channel
    {
        public long Id { get; set; }
        public long AxisId { get;set; }

        /// <summary>
        /// 通道在轴中的索引值
        /// </summary>
        public int Index { get; set; }
        /// <summary>
        /// 通道名称
        /// </summary>
        public string Name { get; set; }
    }


    public class IOConfig
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public List<IOActionConfig> ActionConfigList { get; set; }= new List<IOActionConfig>();
    }
    public class IOActionConfig
    {
        public long Id { get; set; }
        public string Name { get; set; }

        public List<IOActionSwitchConfig> IOActionSwitchConfigList { get; set; }= new List<IOActionSwitchConfig>();
    }

    public class IOActionSwitchConfig
    {
        public long Id { get; set; }
        /// <summary>
        /// 轴Id
        /// </summary>
        public long AxisId { get; set; }
        /// <summary>
        /// 位
        /// </summary>
        public int Bit { get; set; }

        /// <summary>
        /// 开启:1/关闭:0
        /// </summary>
        public bool Status { get; set; }
    }
}
