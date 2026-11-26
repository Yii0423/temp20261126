using DryIoc;
using DynamicMaster.Common.Helper;
using DynamicMaster.Dtos;
using DynamicMaster.Models;
using DynamicMaster.Steps;
using FittingMaster.Common.Helper;
using Notifications.Wpf;
using OxyPlot;
using OxyPlot.Series;
using PressFittingMaster.Dtos;
using Prism.Commands;
using Prism.Events;
using Prism.Ioc;
using Prism.Mvvm;
using Prism.Services.Dialogs;
using SqlSugar.Extensions;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using UTMTopCS.Model;
using UTMTopCS.Model.Other;
using static DynamicMaster.Common.Helper.EventAggregatorHelper;

namespace DynamicMaster.ViewModels
{
    public class MainWindowViewModel : BindableBase
    {
        private readonly UController _uController = new UController();
        private readonly IDialogService _dialogService;
        private readonly IEventAggregator _eventAggregator;
        private readonly IContainerProvider _containerProvider;

        private Dict _plotLayoutConfig;
        private Dict _curveManageConfig;
        private Dict _defaultTechnologyConfig;

        /// <summary>
        /// 主界面展示所需的对象
        /// </summary>
        private static MainUi _mainUi = new MainUi();
        public MainUi MainUi
        {
            get { return _mainUi; }
            set { SetProperty(ref _mainUi, value); }
        }

        #region 事件

        /// <summary>
        /// 窗体加载
        /// </summary>
        public DelegateCommand<RoutedEventArgs> LoadedCommand { get; private set; }
        /// <summary>
        /// 窗体关闭
        /// </summary>
        public DelegateCommand CloseCommand { get; private set; }
        /// <summary>
        /// 窗体最小化
        /// </summary>
        public DelegateCommand MinCommand { get; private set; }
        /// <summary>
        /// 窗体拖动
        /// </summary>
        public DelegateCommand<MouseButtonEventArgs> DragMoveCommand { get; private set; }
        /// <summary>
        /// 示值窗配置
        /// </summary>
        public DelegateCommand IndicatingValueSettingCommand { get; private set; }
        /// <summary>
        /// 示值窗配置-横向滚动
        /// </summary>
        public DelegateCommand<MouseWheelEventArgs> IndicatingValueMouseWheelCommand { get; private set; }
        /// <summary>
        /// 图表配置
        /// </summary>
        public DelegateCommand PlotSettingCommand { get; private set; }
        /// <summary>
        /// 状态栏配置
        /// </summary>
        public DelegateCommand StateSettingCommand { get; private set; }
        /// <summary>
        /// 手动控制
        /// </summary>
        public DelegateCommand HandControlCommand { get; private set; }
        /// <summary>
        /// 步骤方案
        /// </summary>
        public DelegateCommand StepManageCommand { get; private set; }
        /// <summary>
        /// 历史数据
        /// </summary>
        public DelegateCommand HistoryDataCommand { get; private set; }
        /// <summary>
        /// 开始
        /// </summary>
        public DelegateCommand StartCommand { get; private set; }
        /// <summary>
        /// 停止
        /// </summary>
        public DelegateCommand StopCommand { get; private set; }
        /// <summary>
        /// 清除错误
        /// </summary>
        public DelegateCommand<long?> ClearErrorCommand { get; private set; }
        /// <summary>
        /// 图表重新回到实时刷新模式
        /// </summary>
        public DelegateCommand<string> PlotRefreshCommand { get; private set; }
        /// <summary>
        /// 账号管理
        /// </summary>
        public DelegateCommand AccountManageCommand { get; private set; }
        /// <summary>
        /// IO开关
        /// </summary>
        public DelegateCommand IOSwitchCommand { get; private set; }
        /// <summary>
        /// 错误日志
        /// </summary>
        public DelegateCommand ErrorLogCommand { get; private set; }
        /// <summary>
        /// 设备信息
        /// </summary>
        public DelegateCommand DeviceInfoCommand { get; private set; }

        #endregion

        public MainWindowViewModel(IDialogService dialogService, IEventAggregator eventAggregator)
        {
            _dialogService = dialogService;
            _eventAggregator = eventAggregator;
            _containerProvider = (Application.Current as App).Container;
            //启用则全屏时不会遮挡任务栏
            //Application.Current.MainWindow.SourceInitialized += Win32Helper.MainWindow_SourceInitialized;
            //屏幕常亮
            SystemSleepHelper.PreventForCurrentThread();
            //先关闭所有已打开的虚拟键盘
            ExtendHelper.KillKb();
            //再启动虚拟键盘
            ExtendHelper.StartKb();
            //生成版本更新日志
            RefreshLogHelper.ToTxt();
            //订阅事件-全局提示
            eventAggregator.GetEvent<GlobalHintEvent>().Subscribe((Hint hint) =>
            {
                MainConfig.NotificationManager.Show(new NotificationContent
                {
                    Title = hint.Title,
                    Message = hint.Message,
                    Type = hint.Level,
                }, "MainHintArea", hint.Duration <= 0 ? TimeSpan.MaxValue : TimeSpan.FromSeconds(hint.Duration));
            });
            //窗体加载
            LoadedCommand = new DelegateCommand<RoutedEventArgs>(Loaded);
            //窗体关闭
            CloseCommand = new DelegateCommand(() =>
            {
                dialogService.Alert("是否关闭软件？", "关闭前确认", false, () =>
                {
                    try
                    {
                        ExtendHelper.StopKb();
                        MainUi.CtsScheduledTask.Cancel();
                        MainUi.CtsScheduledTask.Dispose();
                        _uController.Disconnect();
                    }
                    finally
                    {
                        Application.Current.Shutdown();
                    }
                });
            });
            //窗体最小化
            MinCommand = new DelegateCommand(() =>
            {
                Application.Current.MainWindow.WindowState = WindowState.Minimized;
            });
            //窗体拖动
            DragMoveCommand = new DelegateCommand<MouseButtonEventArgs>((MouseButtonEventArgs e) =>
            {
                if (e.ClickCount == 2)
                {
                    var wantState = Application.Current.MainWindow.WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
                    Application.Current.MainWindow.WindowState = wantState;
                }
                else
                {
                    if (Application.Current.MainWindow.WindowState == WindowState.Maximized) return;
                    WindowInteropHelper wih = new WindowInteropHelper(Application.Current.MainWindow);
                    Win32Helper.SendMessage(wih.Handle, Win32Helper.WM_NCLBUTTONDOWN, (int)Win32Helper.HitTest.HTCAPTION, 0);
                }
            });
            //示值窗配置
            IndicatingValueSettingCommand = new DelegateCommand(IndicatingValueSetting);
            //示值窗配置-横向滚动
            IndicatingValueMouseWheelCommand = new DelegateCommand<MouseWheelEventArgs>(IndicatingValueMouseWheel);
            //图表配置
            PlotSettingCommand = new DelegateCommand(PlotSetting);
            //状态栏配置 
            StateSettingCommand = new DelegateCommand(StateSetting);
            //手动控制
            HandControlCommand = new DelegateCommand(HandControl);
            //步骤方案
            StepManageCommand = new DelegateCommand(StepManage);
            //历史数据
            HistoryDataCommand = new DelegateCommand(HistoryData);
            //开始
            StartCommand = new DelegateCommand(Start);
            //停止
            StopCommand = new DelegateCommand(Stop);
            //清除错误
            ClearErrorCommand = new DelegateCommand<long?>(ClearError);
            //图表重新回到实时刷新模式
            PlotRefreshCommand = new DelegateCommand<string>(PlotRefresh);
            //账号管理
            AccountManageCommand = new DelegateCommand(AccountManage);
            //IO开关
            IOSwitchCommand = new DelegateCommand(IOSwitch);
            //错误日志
            ErrorLogCommand = new DelegateCommand(ErrorLog);
            //设备信息
            DeviceInfoCommand = new DelegateCommand(DeviceInfo);
        }

        /// <summary>
        /// 定时处理的任务
        /// </summary>
        private async void ScheduledTask()
        {
            while (!MainUi.CtsScheduledTask.IsCancellationRequested)
            {
                #region 系统时间
                var dt = DateTime.Now;
                MainUi.SystemTime.Date = dt.ToString("yyyy-MM-dd");
                MainUi.SystemTime.Time = dt.ToString("HH:mm:ss");
                switch (dt.DayOfWeek)
                {
                    case DayOfWeek.Tuesday: MainUi.SystemTime.Week = "星期二"; break;
                    case DayOfWeek.Wednesday: MainUi.SystemTime.Week = "星期三"; break;
                    case DayOfWeek.Thursday: MainUi.SystemTime.Week = "星期四"; break;
                    case DayOfWeek.Friday: MainUi.SystemTime.Week = "星期五"; break;
                    case DayOfWeek.Saturday: MainUi.SystemTime.Week = "星期六"; break;
                    case DayOfWeek.Sunday: MainUi.SystemTime.Week = "星期日"; break;
                    default: MainUi.SystemTime.Week = "星期一"; break;
                }
                #endregion
                await Task.Delay(500);
            }
        }

        /// <summary>
        /// 加载Xml配置
        /// </summary>
        private void LoadXmlConfig()
        {
            var coreSetting = UController.ControlCoreSetting;
            var normalSetting = UController.ControlNormalSetting;
            //获取轴列表
            MainUi.Axises = new ObservableCollection<Axis>(normalSetting.AxisNormalConfigList.Select(m => new Axis
            {
                Id = m.Id,
                //Index = m.Index,
                Name = m.Name,
                Ip = m.Ip,
                HostPort = m.HostPort,
                DevicePort = m.DevicePort,
            }));
            //配置示值窗列表
            foreach (var channel in coreSetting.ChannelList)
            {
                //查找通道所属轴
                var axis = MainUi.Axises.FirstOrDefault(m => m.Id == channel.AxisId);
                if (axis is null) continue;
                //查找通道下已启用的传感器
                var sensor = normalSetting.SensorList.FirstOrDefault(m => m.ChannelId == channel.Id && m.IsUsed);
                if (sensor is null) continue;
                var iv = new IndicationValue
                {
                    Id = sensor.Id,//单个通道下仅有单个传感器被启用
                    AxisId = channel.AxisId,
                    AxisName = axis.Name,
                    ChannelIndex = channel.Index,
                    Type = sensor.Type,
                    Unit = sensor.Type1,
                    Title = $"{channel.Name}（{sensor.Name}）",
                    Sort = MainUi.IndicationValuesOptional.Count + 1,
                };
                MainUi.IndicationValuesOptional.Add(iv);
                //添加入通道列表
                MainUi.Channels.Add(new Channel
                {
                    Id = channel.Id,
                    AxisId = channel.AxisId,
                    Index = channel.Index,
                    Name = channel.Name,
                });
            }
        }

        /// <summary>
        /// 查询字典
        /// </summary>
        /// <param name="key">字典key,为空时查询所有</param>
        private async void QueryDict(string key = null)
        {
            // LOGO
            if (key is null || key == MainConfig.DICT_OEM_LOGO)
            {
                var dict = await SqlSugarHelper.Instance.Queryable<Dict>().FirstAsync(m => m.Key == MainConfig.DICT_OEM_LOGO);
                if (dict != null && !string.IsNullOrWhiteSpace(dict.Value))
                {
                    MainUi.Logo = dict.Value.ToImage();
                }
            }

            // 示值窗
            if (key is null || key == MainConfig.DICT_INDICATIONVALUECONFIG)
            {
                var dict = await SqlSugarHelper.Instance.Queryable<Dict>().FirstAsync(m => m.Key == MainConfig.DICT_INDICATIONVALUECONFIG);
                if (dict is null || string.IsNullOrWhiteSpace(dict.Value))
                {
                    MainUi.IndicationValues = MainUi.IndicationValuesOptional;
                }
                else
                {
                    var list = dict.Value.ToObject<ObservableCollection<IndicationValue>>();
                    if (list != null)
                    {
                        MainUi.IndicationValues = new ObservableCollection<IndicationValue>(
                            list.OrderBy(m => m.Sort).Where(m => m.IsChecked));
                    }
                }
            }

            // 状态栏窗
            if (key is null || key == MainConfig.DICT_STATESETTINGCONFIG)
            {
                var dict = await SqlSugarHelper.Instance.Queryable<Dict>().FirstAsync(m => m.Key == MainConfig.DICT_STATESETTINGCONFIG);
                if (dict != null && !string.IsNullOrWhiteSpace(dict.Value))
                {
                    var list = dict.Value.ToObject<ObservableCollection<IndicationValue>>();
                    if (list != null)
                    {
                        MainUi.StateValues.Clear();
                        int i = 0;
                        foreach (var item in list.Where(m => m.IsChecked1))
                        {
                            item.IsChecked2 = item.IsChecked3 = false;
                            item.Background = new SolidColorBrush(MainConfig.ColorList[i]);
                            MainUi.StateValues.Add(item);
                            i++;
                        }
                        foreach (var item in list.Where(m => m.IsChecked2))
                        {
                            item.IsChecked1 = item.IsChecked3 = false;
                            item.Background = new SolidColorBrush(MainConfig.ColorList[i]);
                            MainUi.StateValues.Add(item);
                            i++;
                        }
                        foreach (var item in list.Where(m => m.IsChecked3))
                        {
                            item.IsChecked1 = item.IsChecked2 = false;
                            item.Background = new SolidColorBrush(MainConfig.ColorList[i]);
                            MainUi.StateValues.Add(item);
                            i++;
                        }
                    }
                }
            }

            // 图表布局
            if (key is null || key == MainConfig.DICT_PLOTLAYOUTCONFIG)
            {
                #region 图表布局
                _plotLayoutConfig = await SqlSugarHelper.Instance.Queryable<Dict>().FirstAsync(m => m.Key == MainConfig.DICT_PLOTLAYOUTCONFIG);
                _curveManageConfig = await SqlSugarHelper.Instance.Queryable<Dict>().FirstAsync(m => m.Key == MainConfig.DICT_CURVEMANAGECONFIG);

                if (_plotLayoutConfig != null && !string.IsNullOrWhiteSpace(_plotLayoutConfig.Value)
                    && _curveManageConfig != null && !string.IsNullOrWhiteSpace(_curveManageConfig.Value))
                {
                    var layoutSetting = _plotLayoutConfig.Value.ToObject<CurveLayoutSetting>();
                    var curveSetting = _curveManageConfig.Value.ToObject<ObservableCollection<CurveSetting>>();

                    if (layoutSetting != null && curveSetting != null)
                    {
                        // 根据行数和列数来布局
                        if (Application.Current.MainWindow.FindChildrenByVisualTree<Grid>().FirstOrDefault(m => m.Name == "GridForPlot") is Grid grid)
                        {
                            grid.RowDefinitions.Clear();
                            for (int i = 0; i < layoutSetting.Rows; i++)
                            {
                                grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
                            }
                            grid.ColumnDefinitions.Clear();
                            for (int i = 0; i < layoutSetting.Cols; i++)
                            {
                                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                            }
                        }

                        // 清空原有图表与曲线集合，避免残留旧曲线
                        MainUi.MyPlots.Clear();
                        MainUi.LineSeries.Clear();

                        // 根据图表布局设置来生成Plot
                        foreach (var item in layoutSetting.CurveLayoutSettingItems)
                        {
                            // 图表控制
                            MyPlotController myPlotController = new MyPlotController();
                            myPlotController.Unbind(new OxyMouseDownGesture(OxyMouseButton.Left));
                            myPlotController.Unbind(new OxyMouseDownGesture(OxyMouseButton.Left, clickCount: 2));
                            myPlotController.Unbind(new OxyMouseDownGesture(OxyMouseButton.Right));
                            myPlotController.Unbind(new OxyMouseDownGesture(OxyMouseButton.Middle, clickCount: 2));
                            // 鼠标悬浮显示提示
                            myPlotController.UnbindMouseDown(OxyMouseButton.Left);
                            myPlotController.BindMouseEnter(PlotCommands.HoverSnapTrack);
                            // 左键单击拖动
                            myPlotController.Bind(new OxyMouseDownGesture(OxyMouseButton.Left), PlotCommands.PanAt);
                            // 左键双击复原
                            myPlotController.Bind(new OxyMouseDownGesture(OxyMouseButton.Left, clickCount: 2), PlotCommands.ResetAt);

                            // 图表
                            MyPlotModel myPlotModel = new MyPlotModel();
                            // 查询该图表内的所有曲线
                            var curves = curveSetting.Where(m => m.Index == item.CurveIndex && m.IsVisible).ToList();
                            if (!curves.Any()) continue;

                            // x轴
                            var xAxis = new OxyPlot.Axes.LinearAxis
                            {
                                Key = $"x{curves.First().Axis1Id}_{curves.First().Channel1Index}",
                                Title = $"{curves.First().Axis1Name}_{curves.First().Channel1Name}",
                                Position = OxyPlot.Axes.AxisPosition.Bottom,
                            };
                            myPlotModel.Axes.Add(xAxis);

                            // 构建图表对象
                            var myPlot = new MyPlot
                            {
                                Row = item.Row > 0 && item.Row <= layoutSetting.Rows ? item.Row - 1 : 0,
                                RowSpan = item.RowSpan > 0 ? item.RowSpan : 1,
                                Column = item.Column > 0 && item.Column <= layoutSetting.Cols ? item.Column - 1 : 0,
                                ColumnSpan = item.ColumnSpan > 0 ? item.ColumnSpan : 1,
                                Model = myPlotModel,
                                Controller = myPlotController,
                            };

                            // y轴分开显示
                            int axisMargin = 0;
                            // 循环曲线管理来添加y轴和曲线
                            foreach (var curve in curves)
                            {
                                var color = MainConfig.ColorList[axisMargin];
                                // y轴
                                var yAxis = new OxyPlot.Axes.LinearAxis
                                {
                                    Key = $"y{curve.Axis2Id}_{curve.Channel2Index}",
                                    Title = $"{curve.Axis2Name}_{curve.Channel2Name}",
                                    Position = OxyPlot.Axes.AxisPosition.Left,
                                    PositionTier = axisMargin,
                                    AxislineColor = OxyColor.FromRgb(color.R, color.G, color.B),
                                    TextColor = OxyColor.FromRgb(color.R, color.G, color.B),
                                    TitleColor = OxyColor.FromRgb(color.R, color.G, color.B),
                                };
                                myPlotModel.Axes.Add(yAxis);
                                axisMargin++;

                                // 曲线
                                var lineSeries = new LineSeries
                                {
                                    XAxisKey = xAxis.Key,
                                    YAxisKey = yAxis.Key,
                                    TrackerFormatString = $"{xAxis.Title}:{{2:0.000}}\n{yAxis.Title}:{{4:0.000}}",
                                    Color = yAxis.AxislineColor,
                                    Tag = myPlot.Id,
                                };
                                myPlotModel.Series.Add(lineSeries);
                                // 同步y轴颜色
                                yAxis.AxislineColor = lineSeries.Color;
                                // 加入首页图表的曲线集合
                                MainUi.LineSeries.Add(lineSeries);
                            }

                            // 监听图表刷新事件来进行图表的实时更新和查看模式之间的切换
                            myPlotModel.Updating += (s, e) =>
                            {
                                if (myPlot.UpdateCount >= 100) return;
                                myPlot.UpdateCount++;
                            };
                            MainUi.MyPlots.Add(myPlot);
                        }
                    }
                }
                #endregion
            }

            // 默认步骤方案
            if (key == MainConfig.DICT_DEFAULTTECHNOLOGYCONFIG)
            {
                _defaultTechnologyConfig = await SqlSugarHelper.Instance.Queryable<Dict>().FirstAsync(m => m.Key == MainConfig.DICT_DEFAULTTECHNOLOGYCONFIG);
                if (_defaultTechnologyConfig != null && !string.IsNullOrWhiteSpace(_defaultTechnologyConfig.Value))
                {
                    var config = _defaultTechnologyConfig.Value.ToObject<ObservableCollection<ItemChecked>>();
                    if (config is null) return;

                    // 下发步骤到轴
                    foreach (var item in config)
                    {
                        var axis = _uController.AxisList.FirstOrDefault(m => m.Id == item.Key);
                        if (axis is null) continue;
                        // 清空原步骤
                        axis.StepManager.ClearStep();
                        // 转化步骤
                        var steps = await SqlSugarHelper.Instance.Queryable<Step>().Where(m => m.TechnologyId == item.Value.ObjToInt()).ToListAsync();
                        if (!steps.Any()) continue;

                        // 下发新步骤(递归)
                        void SendStep(List<Step> lst)
                        {
                            foreach (Step step in lst.OrderBy(m => m.Sort))
                            {
                                var _class = _containerProvider.Resolve<IStep>(step.ClassName);
                                step.StepDetail = _class.ToStepDetail(step.StepDetailJson);
                                // 按步骤类型进行对应的步骤初始化
                                if (step.StepDetail is PeriodStep periodStep)
                                {
                                    if (!(MainUi.Channels.FirstOrDefault(m => m.Id == periodStep.ChannelId) is Channel channel)) continue;
                                    // 周期加载
                                    axis.StepManager.AddStep(new UStepPeriod
                                    {
                                        ID = (byte)(axis.StepManager.TagValueDic.Count + 1),
                                        LoadLevel = axis.StepManager.TagValueDic.Count == 0 ? 'I' : 'W',
                                        Composite = 0,
                                        Amplitude = periodStep.Amplitude,
                                        Count = (uint)periodStep.CirculateValue,
                                        Duty = 0,
                                        Frequency = periodStep.Frequency,
                                        Half = 0,
                                        LoadDir = 'O',
                                        LoadType = (byte)channel.Index,
                                        Phase = 0,
                                        Zero = periodStep.Origin,
                                        Wave = periodStep.Wave,
                                    });
                                }
                                if (step.StepDetail is SpeedStepBySpeed speedStep)
                                {
                                    if (!(MainUi.Channels.FirstOrDefault(m => m.Id == speedStep.ChannelId) is Channel channel)) continue;
                                    // 直线加载
                                    axis.StepManager.AddStep(new UStepSpeed
                                    {
                                        ID = (byte)(axis.StepManager.TagValueDic.Count + 1),
                                        LoadDir = 'O',
                                        LoadLevel = axis.StepManager.TagValueDic.Count == 0 ? 'I' : 'W',
                                        LoadType = (byte)channel.Index,
                                        HoldTime = (uint)speedStep.CirculateTime,
                                        HoldType = (byte)channel.Index,
                                        TargetProp = (byte)'A',
                                        TargetType = (byte)channel.Index,
                                        LoadSpeed = speedStep.Speed,
                                        TargetValue = speedStep.Target,
                                    });
                                }
                                // 子级步骤
                                var child = steps.Where(m => m.ParentId == step.Id).ToList();
                                if (child.Any())
                                {
                                    SendStep(child);
                                }
                            }
                        }
                        SendStep(steps.Where(m => m.ParentId == 0).ToList());
                    }
                }
            }
        }

        /// <summary>
        /// 登录前操作
        /// </summary>
        private void BeforeLogin()
        {
            //生成版本更新日志
            RefreshLogHelper.ToTxt();
            LoadXmlConfig();
            QueryDict();
        }

        /// <summary>
        /// 登录
        /// </summary>
        private void Login()
        {
            //获取上次登录的账号
            var lastAccountConfig = SqlSugarHelper.Instance.Queryable<Dict>().First(m => m.Key == MainConfig.DICT_LASTLOGINACCOUNT);
            if (lastAccountConfig is null || string.IsNullOrWhiteSpace(lastAccountConfig.Value)
            || !(SqlSugarHelper.Instance.Queryable<Dict>().First(m => m.Key == MainConfig.DICT_AUTOLOGINCONFIG)?.Value.ObjToBool() ?? false))
            {
                //弹窗登录
                _dialogService.ShowDialog("Login", new DialogParameters(), callback =>
                {
                    if (callback.Result == ButtonResult.OK)
                    {
                        if (callback.Parameters.GetValue<Account>("account") is Account account)
                        {
                            MainUi.CurAccount = account;
                            AfterLogin();
                        }
                    }
                    else
                    {
                        try
                        {
                            _uController?.Disconnect();
                            ExtendHelper.StopKb();
                        }
                        catch { }
                        finally
                        {
                            Application.Current.Shutdown();
                        }
                    }
                });
            }
            else
            {
                //自动登录
                //await AfterLogin(SqlSugarHelper.Instance.Queryable<Account>().First(m => m.Name == lastAccountConfig.Value));
            }
        }

        /// <summary>
        /// 登录后操作
        /// </summary>
        private void AfterLogin()
        {
            //连接控制器
            _uController.Connect();
            //获取轴列表
            var axises = _uController.AxisList;
            foreach (var axis in axises)
            {
                //赋值给Axises中的轴
                if (!(MainUi.Axises.FirstOrDefault(m => m.Id == axis.Id) is Axis axis2)) continue;
                axis2.UAxis = axis;
                //开始上送数据
                axis2.UAxis.SendStart();
                //axis.SetSendFreq(100, 100);
                //实时示值(回调)
                axis2.UAxis.OnSampleEvent += (UTMTopCS.Model.Config.UValueObj uValueOb) =>
                {
                    //将实时示值加入队列
                    MainUi.QueueIv.Enqueue(uValueOb);
                };
                //运行时回调
                axis2.UAxis.StepEvent += (UStepEnum stepEnum, int index) =>
                {
                    axis2.UStepEnum = stepEnum;
                    axis2.CurrentStepIndex = index;
                };
                axis2.UAxis.LoopEvent += async (ULoopEnum loopEnum) =>
                {
                    axis2.ULoopEnum = loopEnum;
                    //判断停止
                    if (MainUi.ProductData.State == ProductState.Started && loopEnum != ULoopEnum.Start)
                    {
                        //更新生产/试验状态
                        MainUi.ProductData.EndTime = DateTime.Now;
                        switch (loopEnum)
                        {
                            case ULoopEnum.End: //正常结束
                                if (MainUi.Axises.Where(m => m.IsChecked).All(m => m.ULoopEnum != ULoopEnum.Start))
                                {
                                    //所有轴都停止后=试验结束
                                    MainUi.ProductData.State = ProductState.Ended;
                                }
                                break;
                            case ULoopEnum.Stoped: //手动停止
                                MainUi.ProductData.State = ProductState.HandStopped;
                                _eventAggregator.GetEvent<GlobalHintEvent>().Publish(new Hint($"由[{_mainUi.CurAccount.Name}]于[{MainUi.ProductData.EndTime:yyyy-MM-dd HH:mm:ss.fff}]进行操作", NotificationType.Warning, "试验已被手动停止", 5));
                                //增加日志
                                MainUi.ProductData.Description = $"{await AddDealLog(DealLogType.手动停止, axis2.Index, MainUi.ProductData.Id)}";
                                break;
                            case ULoopEnum.Excepted: //报警停止
                                MainUi.ProductData.State = ProductState.ErrorStopped;
                                MainUi.ProductData.Description = $"{axis2.Name}：{axis2.ErrorMsg}";
                                _eventAggregator.GetEvent<GlobalHintEvent>().Publish(new Hint($"{axis2.Name}：{axis2.ErrorMsg}", NotificationType.Error, "试验已停止", 0));
                                //停止轴
                                foreach (var item in MainUi.Axises.Where(m => m.IsChecked && m.Id != axis2.Id))
                                {
                                    if (item.UAxis.IsError) continue;
                                    item.UAxis.Stop();
                                }
                                break;
                            default:
                                break;
                        }
                        SqlSugarHelper.Instance.Updateable(MainUi.ProductData).ExecuteCommand();
                    }
                };
            }
            //取出队列中的实时值
            _ = Task.Run(async () =>
            {
                //数据包集合
                var datas = new List<ProductDataGather>();
                //上一次的运行状态
                var lastRunType = UTMTopCS.Enum.URunType.Stop;
                while (!MainUi.CtsScheduledTask.IsCancellationRequested)
                {
                    //取队列中的数据
                    if (MainUi.QueueIv.IsEmpty || !MainUi.QueueIv.TryDequeue(out UTMTopCS.Model.Config.UValueObj value))
                    {
                        await Task.Delay(1);
                        continue;
                    }
                    //轴
                    if (!(MainUi.Axises.FirstOrDefault(m => m.UAxis.Id == value.AxisId) is Axis axis)) continue;
                    //轴状态
                    if (axis.UAxis.IsError)
                    {
                        axis.StateCode = -1;
                        var err = axis.UAxis.GetError();
                        axis.ErrorMsg = $"{err.Item2}({err.Item1})";
                        if (err.Item1 != axis.LastStateCode && err.Item1 != 0)
                        {
                            axis.LastStateCode = err.Item1;
                            //增加错误日志
                            await SqlSugarHelper.Instance.Insertable(new ErrorLog
                            {
                                AxisName = axis.Name,
                                Code = err.Item1.ObjToInt(),
                                Content = err.Item2,
                            }).ExecuteCommandAsync();
                        }
                    }
                    else
                    {
                        axis.ErrorMsg = "";
                        switch (axis.UAxis.RunType)
                        {
                            case UTMTopCS.Enum.URunType.Stop:
                                //空闲中
                                axis.StateCode = 0;
                                break;
                            case UTMTopCS.Enum.URunType.Steping:
                                //步骤执行中
                                axis.StateCode = 1;
                                break;
                            case UTMTopCS.Enum.URunType.OpenLooping:
                                //开环运行中
                                axis.StateCode = 2;
                                break;
                            default:
                                axis.StateCode = -1;
                                break;
                        }
                    }
                    //判断开始
                    if (MainUi.ProductData.State == ProductState.Started)
                    {
                        //累计100个数据包后插入数据库
                        if (datas.Count >= 100)
                        {
                            await SqlSugarHelper.Instance.Insertable(datas).ExecuteCommandAsync();
                            datas.Clear();
                        }
                        //生成数据包
                        var data = new ProductDataGather
                        {
                            ProductDataId = MainUi.ProductData.Id,
                            AxisId = value.AxisId,
                            Time = value.TimeStamp,
                            Channel1Value = value.ChnlIndex2ValueDic.Count > 0 ? value.ChnlIndex2ValueDic[0].ChnlValue : 0,
                            Channel2Value = value.ChnlIndex2ValueDic.Count > 1 ? value.ChnlIndex2ValueDic[1].ChnlValue : 0,
                            Channel3Value = value.ChnlIndex2ValueDic.Count > 2 ? value.ChnlIndex2ValueDic[2].ChnlValue : 0,
                        };
                        datas.Add(data);
                        //更新曲线(降频)
                        if (datas.Count % 5 == 0)
                        {
                            //x轴为时间的曲线
                            foreach (var item in MainUi.LineSeries.Where(m => m.XAxisKey.StartsWith($"x0") && m.YAxisKey.StartsWith($"y{value.AxisId}")))
                            {
                                int channel2Index = int.Parse(item.YAxisKey.Split('_')[1]);
                                item.Points.Add(new DataPoint(value.TimeStamp, value.ChnlIndex2ValueDic[channel2Index].ChnlValue));
                                //当曲线点数超过1000时，删除最早的点
                                if (item.Points.Count > 1000)
                                {
                                    item.Points.RemoveAt(0);
                                }
                                //刷新图表
                                if (MainUi.MyPlots.FirstOrDefault(m => m.Id == (item?.Tag ?? "").ToString()) is MyPlot myPlot && myPlot.UpdateCount == 1)
                                {
                                    item.PlotModel.InvalidatePlot(true);
                                    item.PlotModel.ResetAllAxes();
                                    myPlot.UpdateCount = 1;
                                }
                            }
                            //其他曲线
                            foreach (var item in MainUi.LineSeries.Where(m => m.XAxisKey.StartsWith($"x{value.AxisId}") && m.YAxisKey.StartsWith($"y{value.AxisId}")))
                            {
                                int channel1Index = int.Parse(item.XAxisKey.Split('_')[1]);
                                int channel2Index = int.Parse(item.YAxisKey.Split('_')[1]);
                                item.Points.Add(new DataPoint(value.ChnlIndex2ValueDic[channel1Index].ChnlValue, value.ChnlIndex2ValueDic[channel2Index].ChnlValue));
                                //当曲线点数超过1000时，删除最早的点
                                if (item.Points.Count > 1000)

                                {
                                    item.Points.RemoveAt(0);
                                }
                                //刷新图表
                                if (MainUi.MyPlots.FirstOrDefault(m => m.Id == (item?.Tag ?? "").ToString()) is MyPlot myPlot && myPlot.UpdateCount == 1)
                                {
                                    item.PlotModel.InvalidatePlot(true);
                                    item.PlotModel.ResetAllAxes();
                                    myPlot.UpdateCount = 1;
                                }
                            }
                        }
                    }
                    else
                    {
                        //未满100个数据包时，最后插入一次数据库再清空
                        if (datas.Any())
                        {
                            await SqlSugarHelper.Instance.Insertable(datas).ExecuteCommandAsync();
                            datas.Clear();
                        }
                    }
                    //更新运行状态
                    lastRunType = axis.UAxis.RunType;
                    //10Hz刷新
                    var lastTime = MainUi.LastIvTimes.ContainsKey(value.AxisId) ? MainUi.LastIvTimes[value.AxisId] : DateTime.MinValue;
                    if (DateTime.Now - lastTime > TimeSpan.FromMilliseconds(100))
                    {
                        //更新示值窗
                        foreach (var item in value.ChnlIndex2ValueDic)
                        {
                            var iv = MainUi.IndicationValuesOptional.FirstOrDefault(m => m.AxisId == value.AxisId && m.ChannelIndex == item.Key);
                            if (!(iv is null))
                            {
                                iv.Value = item.Value.ChnlValue;
                                iv.AbsCode = item.Value.ChnlAbsCode;
                                iv.RelCode = item.Value.ChnlRelCode;
                                iv.SpeedValue = item.Value.ChnlSpeed;
                            }
                            var iv2 = MainUi.IndicationValues.FirstOrDefault(m => m.AxisId == value.AxisId && m.ChannelIndex == item.Key);
                            if (!(iv2 is null))
                            {
                                iv2.Value = item.Value.ChnlValue;
                                iv2.AbsCode = item.Value.ChnlAbsCode;
                                iv2.RelCode = item.Value.ChnlRelCode;
                                iv2.SpeedValue = item.Value.ChnlSpeed;
                            }
                            foreach (var item2 in MainUi.StateValues.Where(m => m.AxisId == value.AxisId && m.ChannelIndex == item.Key))
                            {
                                if (item2.IsChecked1)
                                {
                                    item2.Value = item.Value.ChnlAbsCode;
                                }
                                if (item2.IsChecked2)
                                {
                                    item2.Value = item.Value.ChnlRelCode;
                                }
                                if (item2.IsChecked3)
                                {
                                    item2.Value = item.Value.ChnlSpeed;
                                }
                            }
                        }
                        //更新时间
                        if (MainUi.LastIvTimes.ContainsKey(value.AxisId))
                        {
                            MainUi.LastIvTimes[value.AxisId] = DateTime.Now;
                        }
                        else
                        {
                            MainUi.LastIvTimes.Add(value.AxisId, DateTime.Now);
                        }
                    }
                }
            });
            //下发步骤
            QueryDict(MainConfig.DICT_DEFAULTTECHNOLOGYCONFIG);
        }

        /// <summary>
        /// 窗体加载
        /// </summary>
        private void Loaded(RoutedEventArgs e)
        {
            //定时处理的任务
            _ = Task.Run(ScheduledTask);
            //登录前操作
            BeforeLogin();
            //登录
            Login();
        }

        /// <summary>
        /// 示值窗配置
        /// </summary>
        private void IndicatingValueSetting()
        {
            _dialogService.ShowDialog("IndicatingValueSetting", new DialogParameters
            {
                { "indicatingValues", MainUi.IndicationValuesOptional },
            }, callback =>
            {
                if (callback.Result == ButtonResult.OK)
                {
                    QueryDict(MainConfig.DICT_INDICATIONVALUECONFIG);
                }
            });
        }

        /// <summary>
        /// 示值窗配置-横向滚动
        /// </summary>
        private void IndicatingValueMouseWheel(MouseWheelEventArgs e)
        {
            if (!(e.Source is UIElement uIElement)
            || !(uIElement.FindParents<ScrollViewer>()?.FirstOrDefault() is ScrollViewer scrollViewer)
            || scrollViewer.VerticalScrollBarVisibility == ScrollBarVisibility.Visible) return;
            scrollViewer.ScrollToVerticalOffset(scrollViewer.HorizontalOffset + 100);
            if (e.Delta > 0)
            {
                scrollViewer.LineLeft();
                scrollViewer.LineLeft();
            }
            else
            {
                scrollViewer.LineRight();
                scrollViewer.LineRight();
            }
        }

        /// <summary>
        /// 图表配置
        /// </summary>
        private void PlotSetting()
        {
            _dialogService.ShowDialog("PlotSetting", new DialogParameters
            {
                { "axises", MainUi.Axises },
                { "channels", MainUi.Channels },
            }, callback =>
            {
                if (callback.Result == ButtonResult.OK)
                {
                    QueryDict(MainConfig.DICT_PLOTLAYOUTCONFIG);
                }
            });
        }

        /// <summary>
        /// 状态栏配置
        /// </summary>
        private void StateSetting()
        {
            _dialogService.ShowDialog("StateSetting", new DialogParameters
            {
                { "indicatingValues", MainUi.IndicationValuesOptional },
            }, callback =>
            {
                if (callback.Result == ButtonResult.OK)
                {
                    QueryDict(MainConfig.DICT_STATESETTINGCONFIG);
                }
            });
        }

        /// <summary>
        /// 手动控制
        /// </summary>
        private void HandControl()
        {
            _dialogService.ShowDialog("HandControl", new DialogParameters
            {
                { "axises", MainUi.Axises },
                { "channels", MainUi.Channels },
            }, callback =>
            {

            });
        }

        /// <summary>
        /// 步骤方案
        /// </summary>
        private void StepManage()
        {
            _dialogService.ShowDialog("StepManage", new DialogParameters
            {
                { "axises", MainUi.Axises },
                { "channels", MainUi.Channels },
            }, callback =>
            {
                QueryDict(MainConfig.DICT_DEFAULTTECHNOLOGYCONFIG);
            });
        }

        /// <summary>
        /// 历史数据
        /// </summary>
        private void HistoryData()
        {
            _dialogService.ShowDialog("HistoryData", new DialogParameters
            {
                //{ "account", CurAccount },
                //{ "baseLines", _baseLines },
                //是否开启质量判断分析
                //{ "detailEx", Modules.FirstOrDefault(m => m.Key == 5)?.IsChecked ?? false },
            }, callback =>
            {

            });
        }

        /// <summary>
        /// 账号管理
        /// </summary>
        private void AccountManage()
        {
            _dialogService.ShowDialog("AccountManage", new DialogParameters
            {
                { "account", MainUi.CurAccount },
            }, callback =>
            {

            });
        }

        /// <summary>
        /// IO开关
        /// </summary>
        private void IOSwitch()
        {
            _dialogService.ShowDialog("IOSwitch", new DialogParameters
            {
                { "uController", _uController },
            }, callback =>
            {

            });
        }

        /// <summary>
        /// 报警日志
        /// </summary>
        private void ErrorLog()
        {
            _dialogService.ShowDialog("ErrorLog", new DialogParameters
            {
                //{ "uController", _uController },
            }, callback =>
            {

            });
        }

        /// <summary>
        /// 设备信息
        /// </summary>
        private void DeviceInfo()
        {
            _dialogService.ShowDialog("DeviceInfo", new DialogParameters
            {
                { "uController", _uController },
            }, callback =>
            {

            });
        }

        /// <summary>
        /// 开始
        /// </summary>
        private void Start()
        {
            if (MainUi.ProductData?.State == ProductState.Started)
            {
                _dialogService.Alert("当前已有试验正在运行中，请先停止后再试！");
                return;
            }

            _dialogService.ShowDialog("CreateProduct", new DialogParameters
            {
                { "axises", MainUi.Axises },
            }, async callback =>
            {
                if (callback.Result != ButtonResult.OK) return;

                try
                {
                    // 校验选中轴及连接/报错状态
                    var checkedAxises = MainUi.Axises.Where(m => m.IsChecked).ToList();
                    if (!checkedAxises.Any())
                    {
                        _dialogService.Alert("请至少选择一个试验轴！");
                        return;
                    }
                    if (checkedAxises.Any(m => m.UAxis is null || m.StateCode < 0))
                    {
                        _dialogService.Alert("请先检查选中轴连接或报警状态！");
                        return;
                    }

                    if (!(callback.Parameters.GetValue<ProductData>("productData") is ProductData productData))
                    {
                        return;
                    }

                    // 校验默认步骤方案配置
                    if (_defaultTechnologyConfig is null || string.IsNullOrWhiteSpace(_defaultTechnologyConfig.Value))
                    {
                        _dialogService.Alert("未配置默认步骤方案，请先在步骤方案中进行设置！");
                        return;
                    }

                    // 备份步骤配置
                    var dictSteps = new Dictionary<long, List<Step>>();
                    var config = _defaultTechnologyConfig.Value.ToObject<ObservableCollection<ItemChecked>>();
                    if (config != null)
                    {
                        foreach (var item in config)
                        {
                            if (!(checkedAxises.FirstOrDefault(m => m.Id == item.Key) is Axis axis)) continue;
                            if (dictSteps.ContainsKey(axis.Id)) continue;

                            var steps = await SqlSugarHelper.Instance.Queryable<Step>()
                                .Where(m => m.TechnologyId == item.Value.ObjToInt())
                                .ToListAsync();
                            if (!steps.Any()) continue;

                            dictSteps.Add(axis.Id, steps);
                        }
                    }
                    if (!dictSteps.Any())
                    {
                        _dialogService.Alert("选中的轴未配置有效的步骤方案，无法启动试验！");
                        return;
                    }

                    // 备份图表与步骤相关配置（空值兜底，防止未配置图表时报错）
                    productData.PlotLayoutConfig = _plotLayoutConfig?.Value ?? string.Empty;
                    productData.CurveManageConfig = _curveManageConfig?.Value ?? string.Empty;
                    productData.Steps = dictSteps.ToJson();
                    productData.CreateTime = DateTime.Now;
                    productData.State = ProductState.Started;

                    // 先插入数据库并拿到主键，再切换 MainUi.ProductData，避免采集线程写入 ProductDataId = 0 的脏数据
                    var id = await SqlSugarHelper.Instance.Insertable(productData).ExecuteReturnIdentityAsync();
                    if (id <= 0)
                    {
                        _dialogService.Alert("试验记录写入数据库失败，无法启动试验！");
                        return;
                    }
                    productData.Id = id;

                    // 清除原曲线数据
                    foreach (var item2 in MainUi.LineSeries)
                    {
                        item2.Points.Clear();
                        item2.PlotModel?.InvalidatePlot(true);
                        if (MainUi.MyPlots.FirstOrDefault(m => m.Id == (item2?.Tag ?? "").ToString()) is MyPlot myPlot)
                        {
                            myPlot.UpdateCount = 1;
                        }
                    }

                    // 正式激活试验状态（此后后台采集线程开始落库和画点）
                    MainUi.ProductData = productData;

                    // 启动轴
                    foreach (var axis in checkedAxises)
                    {
                        axis.UAxis.Start();
                    }
                }
                catch (Exception ex)
                {
                    _dialogService.Alert($"启动试验失败：{ex.Message}");
                }
            });
        }

        /// <summary>
        /// 停止
        /// </summary>
        private void Stop()
        {
            _dialogService.Alert("是否确认停止？", "停止前确认", false, () =>
            {
                //停止轴
                foreach (var axis in MainUi.Axises.Where(m => m.IsChecked))
                {
                    axis.UAxis.Stop();
                }
            });
        }

        /// <summary>
        /// 清除错误
        /// </summary>
        /// <param name="id">轴ID</param>
        private void ClearError(long? id)
        {
            if (id is null || !(MainUi.Axises.FirstOrDefault(m => m.Id == id) is Axis axis) || !axis.UAxis.IsError) return;
            try
            {
                axis.UAxis.ClearError();
                axis.StateCode = 0;
                axis.LastStateCode = 0;
            }
            catch { }
        }

        /// <summary>
        /// 图表重新回到实时刷新模式
        /// </summary>
        /// <param name="id">图表ID</param>
        private void PlotRefresh(string id)
        {
            if (!(MainUi.MyPlots.FirstOrDefault(m => m.Id == id) is MyPlot myPlot)) return;
            myPlot.UpdateCount = 1;
        }

        /// <summary>
        /// 新增操作日志
        /// </summary>
        /// <param name="type">日志类型</param>
        /// <param name="station">工位</param>
        /// <param name="correlationId">关联数据ID</param>
        /// <param name="oldContent">旧内容</param>
        /// <param name="newContent">新内容</param>
        public static async Task<int> AddDealLog(DealLogType type, int station = 0, int correlationId = 0, string oldContent = "", string newContent = "")
        {
            return await SqlSugarHelper.Instance.Insertable(new DealLog
            {
                Type = type,
                Station = station,
                CorrelationId = correlationId,
                ContentOld = oldContent,
                ContentNew = newContent,
                User = _mainUi.CurAccount.Name
            }).ExecuteReturnIdentityAsync();
        }
    }
}
