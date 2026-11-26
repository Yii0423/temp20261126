using DynamicMaster.Common.Helper;
using DynamicMaster.Dtos;
using DynamicMaster.Models;
using Prism.Commands;
using Prism.Mvvm;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace DynamicMaster.ViewModels.Dialogs
{
    /// <summary>
    /// 图表配置
    /// </summary>
    public class PlotSettingViewModel : BindableBase, IDialogAware
    {
        /// <summary>
        /// 字典-曲线管理
        /// </summary>
        private Dict _curveManageConfig;

        /// <summary>
        /// 字典-图表布局
        /// </summary>
        private Dict _plotLayoutConfig;

        /// <summary>
        /// 实时布局预览
        /// </summary>
        private Grid _grid;

        private ObservableCollection<Axis> _axises;
        private ObservableCollection<Channel> _channels;

        /// <summary>
        /// 标题
        /// </summary>
        private string _title = "图表配置";
        public string Title
        {
            get { return _title; }
            set { SetProperty(ref _title, value); }
        }

        /// <summary>
        /// Tab控件选中索引
        /// </summary>
        private int _tabSelectedIndex;
        public int TabSelectedIndex
        {
            get { return _tabSelectedIndex; }
            set
            {
                SetProperty(ref _tabSelectedIndex, value);
                if (value == 1)
                {
                    if (CurveLayoutSetting.CurveLayoutSettingItems.Any())
                    {
                        foreach (var item in CurveSettings)
                        {
                            //查询所有的y轴
                            var yAxisNames = new List<string>();
                            foreach (var yAxis in CurveSettings.Where(m => m.Index == item.Index && m.IsVisible))
                            {
                                yAxisNames.Add($"{yAxis.Axis2Name}_{yAxis.Channel2Name}");
                            }
                            if (item.IsVisible)
                            {
                                //新增显示的曲线
                                if (CurveLayoutSetting.CurveLayoutSettingItems.FirstOrDefault(m => m.CurveIndex == item.Index) is CurveLayoutSettingItem curveLayoutSettingItem)
                                {
                                    curveLayoutSettingItem.CurveName = $"x：{item.Axis1Name}_{item.Channel1Name}{Environment.NewLine}" +
                                                                       $"y：{string.Join(",", yAxisNames)}";
                                }
                                else
                                {
                                    CurveLayoutSetting.CurveLayoutSettingItems.Add(new CurveLayoutSettingItem
                                    {
                                        CurveIndex = item.Index,
                                        CurveName = $"x：{item.Axis1Name}_{item.Channel1Name}{Environment.NewLine}" +
                                                    $"y：{string.Join(",", yAxisNames)}",
                                    });
                                }
                            }
                            else
                            {
                                //删除隐藏的曲线
                                if (!(CurveLayoutSetting.CurveLayoutSettingItems.FirstOrDefault(m => m.CurveIndex == item.Index) is CurveLayoutSettingItem curveLayoutSettingItem)) continue;
                                if (CurveSettings.Any(m => m.Index == item.Index && m.IsVisible))
                                {
                                    curveLayoutSettingItem.CurveName = $"x：{item.Axis1Name}_{item.Channel1Name}{Environment.NewLine}" +
                                                                       $"y：{string.Join(",", yAxisNames)}";
                                }
                                else
                                {
                                    CurveLayoutSetting.CurveLayoutSettingItems.Remove(curveLayoutSettingItem);
                                }
                            }
                        }
                    }
                    else
                    {
                        //加载曲线
                        string lastAxis = "";
                        foreach (var item in CurveSettings)
                        {
                            var newAxis = $"{item.Axis1Id}_{item.Channel1Index}";
                            if (newAxis == lastAxis || !item.IsVisible) continue;
                            lastAxis = newAxis;
                            //查询所有的y轴
                            var yAxisNames = new List<string>();
                            foreach (var yAxis in CurveSettings.Where(m => m.Axis1Id == item.Axis1Id && m.Channel1Index == item.Channel1Index && m.IsVisible))
                            {
                                yAxisNames.Add($"{yAxis.Axis2Name}_{yAxis.Channel2Name}");
                            }
                            CurveLayoutSetting.CurveLayoutSettingItems.Add(new CurveLayoutSettingItem
                            {
                                CurveIndex = item.Index,
                                CurveName = $"x：{item.Axis1Name}_{item.Channel1Name}{Environment.NewLine}" +
                                            $"y：{string.Join(",", yAxisNames)}",
                            });
                        }
                    }
                    RefreshLayoutCommand.Execute();
                }
            }
        }

        /// <summary>
        /// 曲线管理
        /// </summary>
        private ObservableCollection<CurveSetting> _curveSettings = new ObservableCollection<CurveSetting>();
        public ObservableCollection<CurveSetting> CurveSettings
        {
            get { return _curveSettings; }
            set { SetProperty(ref _curveSettings, value); }
        }

        /// <summary>
        /// 曲线布局设置
        /// </summary>
        private CurveLayoutSetting _curveLayoutSetting = new CurveLayoutSetting();
        public CurveLayoutSetting CurveLayoutSetting
        {
            get { return _curveLayoutSetting; }
            set { SetProperty(ref _curveLayoutSetting, value); }
        }

        #region 事件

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
        /// <summary>
        /// 新增曲线
        /// </summary>
        public DelegateCommand AddCurveCommand { get; private set; }
        /// <summary>
        /// 显示/隐藏曲线
        /// </summary>
        public DelegateCommand<CurveSetting> ChangeVisibleCommand { get; private set; }
        /// <summary>
        /// 刷新实时布局预览
        /// </summary>s
        public DelegateCommand RefreshLayoutCommand { get; private set; }
        /// <summary>
        /// 保存
        /// </summary>s
        public DelegateCommand SaveCommand { get; private set; }

        #endregion

        public PlotSettingViewModel(IDialogService dialogService)
        {
            //窗体加载
            LoadedCommand = new DelegateCommand<RoutedEventArgs>((RoutedEventArgs e) =>
            {
                if (!(e.Source is Page page)) return;
                if (!(page.FindChildrenByLogicalTree<Grid>().FirstOrDefault(m => m.Name == "GridForPreview") is Grid grid)) return;
                _grid = grid;
                RefreshLayoutCommand.Execute();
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
            //新增曲线
            AddCurveCommand = new DelegateCommand(() =>
            {
                dialogService.ShowDialog("EditCurveSetting", new DialogParameters
                {
                    { "axises", _axises },
                    { "channels", _channels },
                }, callback =>
                {
                    if (callback.Result == ButtonResult.OK)
                    {
                        if (callback.Parameters.GetValue<CurveSetting>("curveSetting") is CurveSetting curveSetting)
                        {
                            CurveSettings.Add(curveSetting);
                            //排序曲线
                            CurveSettings = new ObservableCollection<CurveSetting>(CurveSettings.OrderBy(m => m.Axis1Id).ThenBy(m => m.Channel1Index));
                            //序号赋值
                            int index = 1;
                            string lastAxis = "";
                            foreach (var item in CurveSettings)
                            {
                                var newAxis = $"{item.Axis1Id}_{item.Channel1Index}";
                                if (newAxis != lastAxis && !string.IsNullOrWhiteSpace(lastAxis)) index++;
                                item.Index = index;
                                lastAxis = newAxis;
                            }
                        }
                    }
                });
            });
            //显示/隐藏时间曲线
            ChangeVisibleCommand = new DelegateCommand<CurveSetting>((CurveSetting curve) =>
            {
                curve.IsVisible = !curve.IsVisible;
            });
            //刷新实时布局预览
            RefreshLayoutCommand = new DelegateCommand(() =>
            {
                if (_grid is null) return;
                //清空原布局
                _grid.RowDefinitions.Clear();
                _grid.ColumnDefinitions.Clear();
                _grid.Children.Clear();
                //根据行数和列数来布局
                for (int i = 0; i < CurveLayoutSetting.Rows; i++)
                {
                    _grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
                }
                for (int i = 0; i < CurveLayoutSetting.Cols; i++)
                {
                    _grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                }
                //根据布局设置曲线
                for (int i = 0; i < CurveLayoutSetting.CurveLayoutSettingItems.Count; i++)
                {
                    CurveLayoutSettingItem item = CurveLayoutSetting.CurveLayoutSettingItems[i];
                    //生成模拟块来标识曲线区域
                    Border border = new Border
                    {
                        Background = new SolidColorBrush
                        {
                            Color = MainConfig.ColorList[i],
                            Opacity = 0.6,
                        },
                        Child = new TextBlock
                        {
                            Text = item.CurveName,
                            Foreground = Brushes.White,
                            HorizontalAlignment = HorizontalAlignment.Center,
                            VerticalAlignment = VerticalAlignment.Center
                        }
                    };
                    _grid.Children.Add(border);
                    Grid.SetRow(border, item.Row > 0 && item.Row <= CurveLayoutSetting.Rows ? item.Row - 1 : 0);
                    Grid.SetColumn(border, item.Column > 0 && item.Column <= CurveLayoutSetting.Cols ? item.Column - 1 : 0);
                    Grid.SetRowSpan(border, item.RowSpan > 0 ? item.RowSpan : 1);
                    Grid.SetColumnSpan(border, item.ColumnSpan > 0 ? item.ColumnSpan : 1);
                }
            });
            //保存
            SaveCommand = new DelegateCommand(async () =>
            {
                //曲线管理
                int result;
                if (_curveManageConfig is null)
                {
                    _curveManageConfig = new Dict { Key = MainConfig.DICT_CURVEMANAGECONFIG };
                }
                _curveManageConfig.Value = CurveSettings.ToJson();
                if (_curveManageConfig.Id > 0)
                {
                    result = await SqlSugarHelper.Instance.Updateable(_curveManageConfig).ExecuteCommandAsync();
                }
                else
                {
                    _curveManageConfig.Id = result = await SqlSugarHelper.Instance.Insertable(_curveManageConfig).ExecuteReturnIdentityAsync();
                }
                if (result == 0)
                {
                    dialogService.Alert("曲线管理保存失败");
                    return;
                }
                //图表布局
                result = 0;
                if (_plotLayoutConfig is null)
                {
                    _plotLayoutConfig = new Dict { Key = MainConfig.DICT_PLOTLAYOUTCONFIG };
                }
                _plotLayoutConfig.Value = CurveLayoutSetting.ToJson();
                if (_plotLayoutConfig.Id > 0)
                {
                    result = await SqlSugarHelper.Instance.Updateable(_plotLayoutConfig).ExecuteCommandAsync();
                }
                else
                {
                    _plotLayoutConfig.Id = result = await SqlSugarHelper.Instance.Insertable(_plotLayoutConfig).ExecuteReturnIdentityAsync();
                }
                if (result == 0)
                {
                    dialogService.Alert("图表布局保存失败");
                    return;
                }
                RequestClose?.Invoke(new DialogResult(ButtonResult.OK));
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
            //查询字典-曲线管理
            _curveManageConfig = SqlSugarHelper.Instance.Queryable<Dict>().First(m => m.Key == MainConfig.DICT_CURVEMANAGECONFIG);
            if (_curveManageConfig != null && !string.IsNullOrWhiteSpace(_curveManageConfig.Value))
            {
                CurveSettings = _curveManageConfig.Value.ToObject<ObservableCollection<CurveSetting>>();
            }
            //查询字典-图表布局
            _plotLayoutConfig = SqlSugarHelper.Instance.Queryable<Dict>().First(m => m.Key == MainConfig.DICT_PLOTLAYOUTCONFIG);
            if (_plotLayoutConfig != null && !string.IsNullOrWhiteSpace(_plotLayoutConfig.Value))
            {
                CurveLayoutSetting = _plotLayoutConfig.Value.ToObject<CurveLayoutSetting>();
            }
            if (parameters.GetValue<ObservableCollection<Axis>>("axises") is ObservableCollection<Axis> axises)
            {
                _axises = axises;
            }
            if (parameters.GetValue<ObservableCollection<Channel>>("channels") is ObservableCollection<Channel> channels)
            {
                _channels = channels;
            }
        }
    }
}
