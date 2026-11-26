using DynamicMaster.Models;
using FittingMaster.Common.Helper;
using OxyPlot.Series;
using PressFittingMaster.Dtos;
using PropertyChanged;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading;
using System.Windows.Media;
using UTMTopCS.Model.Config;

namespace DynamicMaster.Dtos
{
    /// <summary>
    /// 主界面展示所需的对象
    /// </summary>
    [AddINotifyPropertyChangedInterface]
    public class MainUi
    {
        /// <summary>
        /// 软件标题
        /// </summary>
        public string Title { get; set; } = RefreshLogHelper.Version;
        /// <summary>
        /// 取消令牌 - 定时处理的任务
        /// </summary>
        public readonly CancellationTokenSource CtsScheduledTask = new CancellationTokenSource();
        /// <summary>
        /// LOGO
        /// </summary>
        public ImageSource Logo { get; set; }
        /// <summary>
        /// 系统时间
        /// </summary>
        public SystemTime SystemTime { get; set; } = new SystemTime();
        /// <summary>
        /// 实时数据
        /// </summary>
        public Dictionary<string, float> IndicatingValue { get; set; } = new Dictionary<string, float>();
        /// <summary>
        /// 示值窗可选列表
        /// </summary>
        public ObservableCollection<IndicationValue> IndicationValuesOptional { get; set; } = new ObservableCollection<IndicationValue>();
        /// <summary>
        /// 示值窗
        /// </summary>
        public ObservableCollection<IndicationValue> IndicationValues { get; set; } = new ObservableCollection<IndicationValue>();
        /// <summary>
        /// 状态栏窗
        /// </summary>
        public ObservableCollection<IndicationValue> StateValues { get; set; } = new ObservableCollection<IndicationValue>();
        /// <summary>
        /// 图表
        /// </summary>
        public ObservableCollection<MyPlot> MyPlots { get; set; } = new ObservableCollection<MyPlot>();
        /// <summary>
        /// 曲线
        /// </summary>
        public List<LineSeries> LineSeries { get; set; } = new List<LineSeries>();
        /// <summary>
        /// 轴
        /// </summary>
        public ObservableCollection<Axis> Axises { get; set; } = new ObservableCollection<Axis>();
        /// <summary>
        /// 通道
        /// </summary>
        public ObservableCollection<DynamicMaster.Dtos.Channel> Channels { get; set; } = new ObservableCollection<DynamicMaster.Dtos.Channel>();
        /// <summary>
        /// 实时数据队列
        /// </summary>
        public ConcurrentQueue<UValueObj> QueueIv { get; set; } = new ConcurrentQueue<UValueObj>();
        /// <summary>
        /// 上一次获取实时示值的时间
        /// </summary>
        public Dictionary<long, DateTime> LastIvTimes { get; set; } = new Dictionary<long, DateTime>();
        /// <summary>
        /// 当前试验/生产数据
        /// </summary>
        public ProductData ProductData { get; set; } = new ProductData();
        /// <summary>
        /// 当前账号
        /// </summary>
        public Account CurAccount = new Account();
    }
}
