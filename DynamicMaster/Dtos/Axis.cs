using Newtonsoft.Json;
using PropertyChanged;
using System;
using System.Collections.ObjectModel;
using UTMTopCS.Model;
using UTMTopCS.Model.Other;

namespace DynamicMaster.Dtos
{
    /// <summary>
    /// 轴
    /// </summary>
    [AddINotifyPropertyChangedInterface]
    public class Axis
    {
        /// <summary>
        /// 轴ID
        /// </summary>
        public long Id { get; set; }
        /// <summary>
        /// 轴索引
        /// </summary>
        public int Index { get; set; }
        /// <summary>
        /// 轴名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// IP
        /// </summary>
        public string Ip { get; set; }
        /// <summary>
        /// HostPort
        /// </summary>
        public uint HostPort { get; set; }
        /// <summary>
        /// DevicePort
        /// </summary>
        public uint DevicePort { get; set; }
        /// <summary>
        /// 真实轴
        /// </summary>
        [JsonIgnore]
        public UAxis UAxis { get; set; }
        /// <summary>
        /// 通道列表
        /// </summary>
        [JsonIgnore]
        public ObservableCollection<Channel> Channels { get; set; } = new ObservableCollection<Channel>();
        /// <summary>
        /// 是否选中
        /// </summary>
        [JsonIgnore]
        public bool IsChecked { get; set; }
        /// <summary>
        /// Step状态
        /// </summary>
        [JsonIgnore]
        public UStepEnum UStepEnum { get; set; }
        /// <summary>
        /// 当前正在执行的步骤索引
        /// </summary>
        [JsonIgnore]
        public int CurrentStepIndex { get; set; }
        /// <summary>
        /// Loop状态
        /// </summary>
        [JsonIgnore]
        public ULoopEnum ULoopEnum { get; set; }
        /// <summary>
        /// 轴状态码
        /// </summary>
        [JsonIgnore]
        public int StateCode { get; set; }
        /// <summary>
        /// 轴状态码(上一次)
        /// </summary>
        [JsonIgnore]
        public uint LastStateCode { get; set; }
        /// <summary>
        /// 轴错误描述
        /// </summary>
        [JsonIgnore]
        public string ErrorMsg { get; set; }
    }

    /// <summary>
    /// 轴实时数据
    /// </summary>
    [AddINotifyPropertyChangedInterface]
    public class IndicatingValue
    {
        /// <summary>
        /// 压力、扭矩
        /// </summary>
        public double Load { get; set; }
        /// <summary>
        /// 压力、扭矩 小数位精度
        /// </summary>
        public int LoadDigits { get; set; } = 3;
        /// <summary>
        /// 压力、扭矩 峰值
        /// </summary>
        public double MaxLoad { get; set; }
        /// <summary>
        /// 压力、扭矩(公式校准后)
        /// </summary>
        public double LoadCorrection { get; set; }
        /// <summary>
        /// 位置、角度
        /// </summary>
        public double Posi { get; set; }
        /// <summary>
        /// 位置、角度 小数位精度
        /// </summary>
        public int PosiDigits { get; set; } = 3;
        /// <summary>
        /// 拧紧位置、角度
        /// </summary>
        public double PosiTm { get; set; }
        /// <summary>
        /// 压力、扭矩 绝对码
        /// </summary>
        public int LoadAbsCode { get; set; }
        /// <summary>
        /// 位置、角度 绝对码
        /// </summary>
        public int PosiAbsCode { get; set; }
        /// <summary>
        /// 压力、扭矩 相对码
        /// </summary>
        public int LoadRelCode { get; set; }
        /// <summary>
        /// 位置、角度 相对码
        /// </summary>
        public int PosiRelCode { get; set; }
        /// <summary>
        /// 压力、扭矩 实时速度
        /// </summary>
        public double LoadSpeed { get; set; }
        /// <summary>
        /// 位置、角度 实时速度
        /// </summary>
        public double PosiSpeed { get; set; }
        /// <summary>
        /// 控制量
        /// </summary>
        public int Control { get; set; }
        /// <summary>
        /// 时间(ms)
        /// </summary>
        public ulong Time { get; set; }
        /// <summary>
        /// 运行状态(位)
        /// <para>0=机械寻零(0=寻零未完成,1=寻零完成)</para>
        /// <para>1=原点状态(0=未在原点,1=在原点)</para>
        /// <para>2=压装就绪(0=未就绪,1=已就绪)</para>
        /// <para>3=压装中(0=未在压装中,1=压装中)</para>
        /// <para>4=到达预压位(0=未在预压位,1=预压位)</para>
        /// <para>5=到达最终位(0=未在最终位,1=最终位)</para>
        /// <para>6=压装保持中(0=未保持,1=保持中)</para>
        /// </summary>
        //public PRMARunStatus ResetStatus { get; set; }
        /// <summary>
        /// 本次压装运行时间(ms)=试验时长
        /// </summary>
        public double PressTime { get; set; }
        /// <summary>
        /// 本次压装运行时间转换(s)
        /// </summary>
        public double PressTimeS => PressTime / 1000;
        /// <summary>
        /// 轴状态(0=空闲,1=运行中,2=报警,3=复位中,4=位移速度较准中)
        /// </summary>
        public int Status { get; set; } = -1;
        /// <summary>
        /// 警告和提示码
        /// </summary>
        public int WarnCode { get; set; }
        /// <summary>
        /// 当前执行步骤号
        /// </summary>
        public int CurrStepIndex { get; set; }
        /// <summary>
        /// 轴运行模式
        /// </summary>
        //public eRunMode RunMode { get; set; }
        /// <summary>
        /// 载荷单位
        /// </summary>
        public string LoadUnit { get; set; } = "N";
        /// <summary>
        /// 压装开始时间
        /// </summary>
        public DateTime PressStartTime { get; set; }
        /// <summary>
        /// 压装结果
        /// </summary>
        //public PRMAResult PressResult { get; set; }
        /// <summary>
        /// 压装保持时间
        /// </summary>
        public int PressHoldTime { get; set; }
    }
}
