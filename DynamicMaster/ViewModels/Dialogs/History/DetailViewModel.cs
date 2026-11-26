using DynamicMaster.Common.Helper;
using DynamicMaster.Dtos;
using DynamicMaster.Models;
using OxyPlot;
using OxyPlot.Series;
using Prism.Commands;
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

namespace DynamicMaster.ViewModels.Dialogs.History
{
    /// <summary>
    /// 历史数据详情
    /// </summary>
    public class DetailViewModel : BindableBase, IDialogAware
    {
        /// <summary>
        /// 标题
        /// </summary>
        private string _title = "历史数据详情";
        public string Title
        {
            get { return _title; }
            set { SetProperty(ref _title, value); }
        }

        /// <summary>
        /// 生产数据
        /// </summary>
        private ProductData _productData = new ProductData();
        public ProductData ProductData
        {
            get { return _productData; }
            set { SetProperty(ref _productData, value); }
        }

        /// <summary>
        /// 图表配置
        /// </summary>
        private ObservableCollection<MyPlot> _myPlots = new ObservableCollection<MyPlot>();
        public ObservableCollection<MyPlot> MyPlots
        {
            get { return _myPlots; }
            set { SetProperty(ref _myPlots, value); }
        }

        /// <summary>
        /// Loading
        /// </summary>
        private Visibility _isLoading = Visibility.Collapsed;
        public Visibility IsLoading
        {
            get { return _isLoading; }
            set { SetProperty(ref _isLoading, value); }
        }

        /// <summary>
        /// 窗体加载
        /// </summary>
        public DelegateCommand<RoutedEventArgs> LoadedCommand { get; private set; }
        /// <summary>
        /// 关闭
        /// </summary>
        public DelegateCommand<RoutedEventArgs> CloseCommand { get; private set; }
        /// <summary>
        /// 窗体拖动
        /// </summary>
        public DelegateCommand<MouseButtonEventArgs> DragMoveCommand { get; private set; }

        public DetailViewModel()
        {
            //窗体加载
            LoadedCommand = new DelegateCommand<RoutedEventArgs>(async e =>
            {
                if (!(e.Source is Page page)) return;
                if (!(page.FindChildrenByVisualTree<Grid>().FirstOrDefault(m => m.Name == "GridForPlot") is Grid grid)) return;
                try
                {
                    IsLoading = Visibility.Visible;
                    await Task.Run(async () =>
                    {
                        //查询采集数据
                        var datas = await SqlSugarHelper.Instance.Queryable<ProductDataGather>().Where(m => m.ProductDataId == ProductData.Id).ToListAsync();
                        if (!(datas is null) && datas.Any())
                        {
                            #region 图表布局
                            var layoutSetting = ProductData.PlotLayoutConfig.ToObject<CurveLayoutSetting>();
                            page.Dispatcher.Invoke(() =>
                            {
                                //根据行数和列数来布局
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
                                MyPlots.Clear();
                            });
                            //曲线管理
                            var curveSetting = ProductData.CurveManageConfig.ToObject<ObservableCollection<CurveSetting>>();
                            //根据图表布局设置来生成Plot
                            foreach (var item in layoutSetting.CurveLayoutSettingItems)
                            {
                                //图表控制
                                MyPlotController myPlotController = new MyPlotController();
                                myPlotController.Unbind(new OxyMouseDownGesture(OxyMouseButton.Left));
                                myPlotController.Unbind(new OxyMouseDownGesture(OxyMouseButton.Left, clickCount: 2));
                                myPlotController.Unbind(new OxyMouseDownGesture(OxyMouseButton.Right));
                                myPlotController.Unbind(new OxyMouseDownGesture(OxyMouseButton.Middle, clickCount: 2));
                                //鼠标悬浮显示提示
                                myPlotController.UnbindMouseDown(OxyMouseButton.Left);
                                myPlotController.BindMouseEnter(PlotCommands.HoverSnapTrack);
                                //左键单击拖动
                                myPlotController.Bind(new OxyMouseDownGesture(OxyMouseButton.Left), PlotCommands.PanAt);
                                //左键双击复原
                                myPlotController.Bind(new OxyMouseDownGesture(OxyMouseButton.Left, clickCount: 2), PlotCommands.ResetAt);
                                //图表
                                MyPlotModel myPlotModel = new MyPlotModel();
                                //查询该图表内的所有曲线
                                var curves = curveSetting.Where(m => m.Index == item.CurveIndex && m.IsVisible).ToList();
                                if (!curves.Any()) continue;
                                //x轴
                                var xAxis = new OxyPlot.Axes.LinearAxis
                                {
                                    Key = $"x{curves.First().Axis1Id}_{curves.First().Channel1Index}",
                                    Title = $"{curves.First().Axis1Name}_{curves.First().Channel1Name}",
                                    Position = OxyPlot.Axes.AxisPosition.Bottom,
                                    //Unit = $"{"StringDisplacementUnit".ToDictValue()}",
                                    //Minimum = 0,
                                    //Maximum = 100
                                };
                                myPlotModel.Axes.Add(xAxis);
                                //y轴分开显示
                                int axisMargin = 0;
                                //循环曲线管理来添加y轴和曲线
                                foreach (var curve in curves)
                                {
                                    var color = MainConfig.ColorList[axisMargin];
                                    //y轴
                                    var yAxis = new OxyPlot.Axes.LinearAxis
                                    {
                                        Key = $"y{curve.Axis2Id}_{curve.Channel2Index}",
                                        Title = $"{curve.Axis2Name}_{curve.Channel2Name}",
                                        Position = OxyPlot.Axes.AxisPosition.Left,
                                        PositionTier = axisMargin,
                                        //Unit = $"{"StringDisplacementUnit".ToDictValue()}",
                                        //Minimum = 0,
                                        //Maximum = 100,
                                        AxislineColor = OxyColor.FromRgb(color.R, color.G, color.B),
                                        TextColor = OxyColor.FromRgb(color.R, color.G, color.B),
                                        TitleColor = OxyColor.FromRgb(color.R, color.G, color.B),
                                    };
                                    myPlotModel.Axes.Add(yAxis);
                                    axisMargin++;
                                    //曲线
                                    var lineSeries = new LineSeries
                                    {
                                        XAxisKey = xAxis.Key,
                                        YAxisKey = yAxis.Key,
                                        TrackerFormatString = $"{xAxis.Title}:{{2:0.000}}\n{yAxis.Title}:{{4:0.000}}",
                                        Color = yAxis.AxislineColor,
                                    }; //压力-位移
                                    myPlotModel.Series.Add(lineSeries);
                                    //曲线数据点
                                    if (curves.First().Axis1Id != curve.Axis2Id && curves.First().Axis1Id != 0) continue;
                                    var dataPoints = datas.Where(m => m.AxisId == curve.Axis2Id).ToList();
                                    lineSeries.Points.AddRange(dataPoints.Select(m => new DataPoint(
                                        curves.First().Axis1Id == 0 ? m.Time : (curves.First().Channel1Index == 0 ? m.Channel1Value : (curves.First().Channel1Index == 1 ? m.Channel2Value : m.Channel3Value)),
                                        curve.Channel2Index == 0 ? m.Channel1Value : (curve.Channel2Index == 1 ? m.Channel2Value : m.Channel3Value)
                                    )));
                                }
                                page.Dispatcher.Invoke(() =>
                                {
                                    MyPlots.Add(new MyPlot
                                    {
                                        Row = item.Row > 0 && item.Row <= layoutSetting.Rows ? item.Row - 1 : 0,
                                        RowSpan = item.RowSpan > 0 ? item.RowSpan : 1,
                                        Column = item.Column > 0 && item.Column <= layoutSetting.Cols ? item.Column - 1 : 0,
                                        ColumnSpan = item.ColumnSpan > 0 ? item.ColumnSpan : 1,
                                        Model = myPlotModel,
                                        Controller = myPlotController,
                                    });
                                });
                            }
                            #endregion
                        }
                    });
                }
                catch { }
                finally
                {
                    IsLoading = Visibility.Collapsed;
                }
            });
            //关闭
            CloseCommand = new DelegateCommand<RoutedEventArgs>((RoutedEventArgs e) =>
            {
                RequestClose?.Invoke(new DialogResult(ButtonResult.No));
            });
            //窗体拖动
            DragMoveCommand = new DelegateCommand<MouseButtonEventArgs>((MouseButtonEventArgs e) =>
            {
                if (e.ClickCount != 1 || e.LeftButton != MouseButtonState.Pressed) return;
                if (!(e.Source is Border border)) return;
                List<Window> windows = border.FindParents<Window>();
                if (windows is null || !windows.Any()) return;
                windows.First().DragMove();
            });
        }

        public event Action<IDialogResult> RequestClose;

        public bool CanCloseDialog()
        {
            return true;
        }

        public void OnDialogClosed()
        {

        }

        public void OnDialogOpened(IDialogParameters parameters)
        {
            if (parameters.GetValue<ProductData>("productData") is ProductData productData)
            {
                //备注
                if (productData.State == ProductState.HandStopped)
                {
                    var dealLog = SqlSugarHelper.Instance.Queryable<DealLog>().First(m => m.Id == productData.Description.ObjToInt());
                    if (!(dealLog is null))
                    {
                        productData.Description = $"由[{dealLog.User}]于[{dealLog.CreateTime:yyyy-MM-dd HH:mm:ss.fff}]进行手动停止操作";
                    }
                }
                ProductData = productData;
            }
        }
    }
}
