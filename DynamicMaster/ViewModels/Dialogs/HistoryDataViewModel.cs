using DynamicMaster.Common.Helper;
using DynamicMaster.Dtos;
using DynamicMaster.Models;
using DynamicMaster.ViewModels.Dialogs.History;
using Prism.Commands;
using Prism.Mvvm;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using DataGrid = System.Windows.Controls.DataGrid;

namespace DynamicMaster.ViewModels.Dialogs
{
    /// <summary>
    /// 历史数据
    /// </summary>
    public class HistoryDataViewModel : BindableBase, IDialogAware
    {
        private Dict _colVisConfig;
        private ObservableCollection<ItemChecked> _colVis = ConfigViewModel._colVis;
        private List<ProductDataGather>[] _baseLines = new List<ProductDataGather>[2];
        private DataGrid _dgMain;
        private string _deviceNo;

        /// <summary>
        /// 标题
        /// </summary>
        private string _title = "历史数据";
        public string Title
        {
            get { return _title; }
            set { SetProperty(ref _title, value); }
        }

        /// <summary>
        /// 是否显示工位切换
        /// </summary>
        public Visibility ShowStation => 1 == 1 ? Visibility.Collapsed : Visibility.Visible;

        /// <summary>
        /// 当前登录账户
        /// </summary>
        private Models.Account _curAccount = new Models.Account();
        public Models.Account CurAccount
        {
            get { return _curAccount; }
            set { SetProperty(ref _curAccount, value); }
        }

        /// <summary>
        /// 是否正在加载
        /// </summary>
        private Visibility _isLoading = Visibility.Collapsed;
        public Visibility IsLoading
        {
            get { return _isLoading; }
            set { SetProperty(ref _isLoading, value); }
        }

        /// <summary>
        /// 导出进度
        /// </summary>
        private string _exportSchedule;
        public string ExportSchedule
        {
            get { return _exportSchedule; }
            set { SetProperty(ref _exportSchedule, value); }
        }

        #region 筛选条件

        /// <summary>
        /// 试验名称
        /// </summary>
        private string _name;
        public string Name
        {
            get { return _name; }
            set { SetProperty(ref _name, value); }
        }

        /// <summary>
        /// 试件编号
        /// </summary>
        private string _number;
        public string Number
        {
            get { return _number; }
            set { SetProperty(ref _number, value); }
        }

        /// <summary>
        /// 开始日期
        /// </summary>
        private DateTime _dateBegin = DateTime.Now.AddHours(-1);
        public DateTime DateBegin
        {
            get { return _dateBegin; }
            set { SetProperty(ref _dateBegin, value); }
        }
        /// <summary>
        /// 开始时间
        /// </summary>
        private DateTime _timeBegin = DateTime.Now.AddHours(-1);
        public DateTime TimeBegin
        {
            get { return _timeBegin; }
            set { SetProperty(ref _timeBegin, value); }
        }

        /// <summary>
        /// 结束日期
        /// </summary>
        private DateTime _dateEnd = DateTime.Now;
        public DateTime DateEnd
        {
            get { return _dateEnd; }
            set { SetProperty(ref _dateEnd, value); }
        }
        /// <summary>
        /// 结束时间
        /// </summary>
        private DateTime _timeEnd = DateTime.Now;
        public DateTime TimeEnd
        {
            get { return _timeEnd; }
            set { SetProperty(ref _timeEnd, value); }
        }

        /// <summary>
        /// 状态
        /// </summary>
        private int _state;
        public int State
        {
            get { return _state; }
            set { SetProperty(ref _state, value); }
        }

        #endregion

        /// <summary>
        /// 生产数据
        /// </summary>
        private ObservableCollection<ProductData> _productDatas = new ObservableCollection<ProductData>();
        public ObservableCollection<ProductData> ProductDatas
        {
            get { return _productDatas; }
            set { SetProperty(ref _productDatas, value); }
        }

        /// <summary>
        /// 选中数量
        /// </summary>
        public int CheckedCount { get; set; }

        /// <summary>
        /// 是否全选
        /// </summary>
        private bool _checkedAll;
        public bool CheckedAll
        {
            get { return _checkedAll; }
            set { SetProperty(ref _checkedAll, value); }
        }

        /// <summary>
        /// 是否开启质量判断分析
        /// </summary>
        private bool _openDetailEx;
        public bool OpenDetailEx
        {
            get { return _openDetailEx; }
            set { SetProperty(ref _openDetailEx, value); }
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
        /// 查询
        /// </summary>
        public DelegateCommand SearchCommand { get; private set; }
        /// <summary>
        /// 数据对比
        /// </summary>
        public DelegateCommand ChartCompareCommand { get; private set; }
        /// <summary>
        /// 质量判断分析
        /// </summary>
        public DelegateCommand InspectionAnalysisCommand { get; private set; }
        /// <summary>
        /// 导出Csv
        /// </summary>
        public DelegateCommand ExportCsvCommand { get; private set; }
        /// <summary>
        /// 导出Excel
        /// </summary>
        public DelegateCommand ExportExcelCommand { get; private set; }
        /// <summary>
        /// 删除
        /// </summary>
        public DelegateCommand<int?> DeleteCommand { get; private set; }
        /// <summary>
        /// 查看详情
        /// </summary>
        public DelegateCommand<int?> DetailCommand { get; private set; }
        /// <summary>
        /// 单击行切换选中
        /// </summary>
        public DelegateCommand<int?> CheckItemCommand { get; private set; }
        /// <summary>
        /// 设置列显示
        /// </summary>
        public DelegateCommand SetColVisCommand { get; private set; }
        /// <summary>
        /// 设置列显示
        /// </summary>
        public DelegateCommand ExportCommand { get; private set; }

        #endregion

        public HistoryDataViewModel(IDialogService dialogService)
        {
            //窗体加载
            LoadedCommand = new DelegateCommand<RoutedEventArgs>((RoutedEventArgs e) =>
            {
                if (!(e.Source is Page page)) return;
                if (!(page.FindChildrenByVisualTree<DataGrid>().FirstOrDefault(m => m.Name == "DgMain") is DataGrid dgMain)) return;
                _dgMain = dgMain;
                RefreshColVis();
            });
            //关闭
            CloseCommand = new DelegateCommand<RoutedEventArgs>((RoutedEventArgs e) =>
            {
                RequestClose?.Invoke(new Prism.Services.Dialogs.DialogResult(ButtonResult.No));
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
            //查询
            SearchCommand = new DelegateCommand(async () =>
            {
                //开始时间/结束时间
                DateTime.TryParse($"{DateBegin:yyyy-MM-dd} {TimeBegin:HH:mm:ss.000}", out DateTime begin);
                DateTime.TryParse($"{DateEnd:yyyy-MM-dd} {TimeEnd:HH:mm:ss.999}", out DateTime end);
                var datas = await SqlSugarHelper.Instance.Queryable<ProductData>()
                .Where(m => !m.IsDel && m.CreateTime >= begin && m.CreateTime <= end)
                .WhereIF(!string.IsNullOrWhiteSpace(Name), m => m.Name.Contains(Name))
                .WhereIF(!string.IsNullOrWhiteSpace(Number), m => m.Number.Contains(Number))
                .WhereIF(State > 0, m => (int)m.State == State - 1)
                .OrderBy("createTime desc")
                .ToListAsync();
                ProductDatas = new ObservableCollection<ProductData>(datas);
                CheckedCount = 0;
                CheckedAll = false;
            });
            //数据对比
            ChartCompareCommand = new DelegateCommand(async () =>
            {
                //获取选中数据
                //var checkDatas = ProductDatas.Where(m => m.IsChecked).ToList();
                //if (checkDatas.Count <= 1)
                //{
                //    dialogService.Alert("请至少选中2条曲线进行对比");
                //    return;
                //}
                //if (checkDatas.Count > 10)
                //{
                //    dialogService.Alert("最多可同时对比10条曲线数据");
                //    return;
                //}
                //查询选中曲线
                //var ids = checkDatas.Select(m => m.Id).ToList();
                //var total = await SqlSugarHelper.Instance.Queryable<ProductDataGather>().Where(m => ids.Contains(m.ProductDataId)).ToListAsync();
                //曲线集合
                var datas = new Dictionary<ProductData, List<ProductDataGather>>();
                //foreach (var item in checkDatas)
                {
                    //查询曲线数据
                    //datas.Add(item, total.Where(m => m.ProductDataId == item.Id).ToList());
                }
                dialogService.ShowDialog("HistoryDetail", new DialogParameters {
                    //{ "productData", checkDatas.First() },
                    { "gather", datas }
                }, callback =>
                {
                    if (callback.Result == ButtonResult.OK)
                    {

                    }
                });
            });
            //质量判断分析
            InspectionAnalysisCommand = new DelegateCommand(async () =>
            {
                //获取选中数据
                //var checkDatas = ProductDatas.Where(m => m.IsChecked).ToList();
                //if (checkDatas.Count <= 1)
                //{
                //    dialogService.Alert("请至少选中2条曲线进行质量判断分析");
                //    return;
                //}
                //if (checkDatas.Count > 1000)
                //{
                //    dialogService.Alert("最多可同时选中1000条曲线");
                //    return;
                //}
                //查询选中曲线
                //var ids = checkDatas.Select(m => m.Id).ToList();
                //var total = await SqlSugarHelper.Instance.Queryable<ProductDataGather>().Where(m => ids.Contains(m.ProductDataId)).ToListAsync();
                //曲线集合
                var datas = new Dictionary<ProductData, List<ProductDataGather>>();
                List<ProductDataGather> baseLine = null;
                //foreach (var item in checkDatas)
                {
                    //查询曲线数据
                    //var gatherDatas = total.Where(m => m.ProductDataId == item.Id).ToList();
                    //datas.Add(item, gatherDatas);
                    if (baseLine is null)
                    {
                        //baseLine = gatherDatas;
                    }
                }
                dialogService.ShowDialog("HistoryDetailEx", new DialogParameters {
                    //{ "productData", checkDatas.First() },
                    { "gather", datas },
                    { "baseLine", baseLine }
                }, callback =>
                {
                    if (callback.Result == ButtonResult.OK)
                    {

                    }
                });
            });
            //导出压装报告Excel
            ExportCommand = new DelegateCommand(async () =>
            {
                //获取选中数据
                //var checkDatas = ProductDatas.Where(m => m.IsChecked).ToList();
                //if (checkDatas.Count <= 0)
                {
                    dialogService.Alert("请先选中一条数据");
                    //return;
                }
                //模板路径
                string tempPath = $"{AppDomain.CurrentDomain.BaseDirectory}Temp\\模板.xlsx";
                if (!File.Exists(tempPath))
                {
                    dialogService.Alert("模板不存在");
                    return;
                }
                //选择文件夹
                FolderBrowserDialog fbd = new FolderBrowserDialog();
                if (fbd.ShowDialog() != System.Windows.Forms.DialogResult.OK) return;
                //初始化进度
                //ExportSchedule = $"0/{checkDatas.Count}";
                //查询设备编号(用户自定义)
                //var deviceNo = (await SqlSugarHelper.Instance.Queryable<Dict>().FirstAsync(m => m.Key == "DeviceNumberConfig"))?.Value;
                IsLoading = Visibility.Visible;
                try
                {
                    await Task.Run(async () =>
                    {
                        //遍历导出
                        int schedule = 0;
                        //foreach (var productData in checkDatas)
                        {
                            //var datas = await SqlSugarHelper.Instance.Queryable<ProductDataGather>().Where(m => m.ProductDataId == productData.Id).ToListAsync();
                            //if (!datas.Any()) return;
                            List<Tuple<DateTime, double, double>> lst = new List<Tuple<DateTime, double, double>>();
                            var dt = DateTime.Now;
                            //for (int i = 0; i < datas.Count; i++)
                            {
                                //ProductDataGather cur = datas[i];
                                //if (i == 0) dt = cur.CreateTime;
                                //List<double> positionDatas = string.IsNullOrWhiteSpace(cur.Channel2Value) ? new List<double>() : cur.Channel2Value.Split(',').Select(m => Convert.ToDouble(m)).ToList();
                                //List<double> pressureDatas = string.IsNullOrWhiteSpace(cur.Channel1Value) ? new List<double>() : cur.Channel1Value.Split(',').Select(m => Convert.ToDouble(m)).ToList();
                                //for (int l = 0; l < positionDatas.Count; l++)
                                //{
                                //    double position = positionDatas[l];
                                //    double pressure = pressureDatas[l];
                                //    dt = dt.AddMilliseconds(1.25);
                                //    lst.Add(new Tuple<DateTime, double, double>(dt, pressure, position));
                                //}
                            }
                            //$"{fbd.SelectedPath}\\{productData.Name}-{productData.CreateTime:yyyyMMddHHmmss}.xlsx".ToExcelByTemp(tempPath, productData, lst, _deviceNo);
                            //更新进度
                            schedule++;
                            //ExportSchedule = $"{schedule}/{checkDatas.Count}";
                        }
                        //打开报告所在文件夹
                        Process.Start("explorer.exe", fbd.SelectedPath);
                    });
                }
                catch (Exception ex)
                {
                    Log4NetHelper.Error($"批量导出失败({ex.Message})");
                }
                finally
                {
                    IsLoading = Visibility.Collapsed;
                }
            });
            //导出压装曲线Csv
            ExportCsvCommand = new DelegateCommand(async () =>
            {
                //获取选中数据
                //var checkDatas = ProductDatas.Where(m => m.IsChecked).ToList();
                //if (checkDatas.Count <= 0)
                //{
                //    dialogService.Alert("请先选中一条数据");
                //    return;
                //}
                //选择文件夹
                FolderBrowserDialog fbd = new FolderBrowserDialog();
                if (fbd.ShowDialog() != System.Windows.Forms.DialogResult.OK) return;
                //初始化进度
                //ExportSchedule = $"0/{checkDatas.Count}";
                IsLoading = Visibility.Visible;
                try
                {
                    await Task.Run(async () =>
                    {
                        //遍历导出
                        int schedule = 0;
                        //foreach (var productData in checkDatas)
                        {
                            //var datas = await SqlSugarHelper.Instance.Queryable<ProductDataGather>().Where(m => m.ProductDataId == productData.Id).ToListAsync();
                            //if (!datas.Any()) return;
                            //List<Tuple<DateTime, double, double>> lst = new List<Tuple<DateTime, double, double>>();
                            //var dt = DateTime.Now;
                            //for (int i = 0; i < datas.Count; i++)
                            //{
                            //    ProductDataGather cur = datas[i];
                            //    if (i == 0) dt = cur.CreateTime;
                            //    List<double> positionDatas = string.IsNullOrWhiteSpace(cur.Channel2Value) ? new List<double>() : cur.Channel2Value.Split(',').Select(m => Convert.ToDouble(m)).ToList();
                            //    List<double> pressureDatas = string.IsNullOrWhiteSpace(cur.Channel1Value) ? new List<double>() : cur.Channel1Value.Split(',').Select(m => Convert.ToDouble(m)).ToList();
                            //    for (int l = 0; l < positionDatas.Count; l++)
                            //    {
                            //        double position = positionDatas[l];
                            //        double pressure = pressureDatas[l];
                            //        dt = dt.AddMilliseconds(1.25);
                            //        lst.Add(new Tuple<DateTime, double, double>(dt, pressure, position));
                            //    }
                            //}
                            //$"{fbd.SelectedPath}\\{productData.Name}-{productData.CreateTime:yyyyMMddHHmmss}.csv".WriteCsv(new List<string> { "时间", "StringLoad".ToDictValue().ToString(), "StringDisplacement".ToDictValue().ToString() }, lst, productData);
                            //更新进度
                            schedule++;
                            //ExportSchedule = $"{schedule}/{checkDatas.Count}";
                        }
                        //打开报告所在文件夹
                        Process.Start("explorer.exe", fbd.SelectedPath);
                    });
                }
                catch (Exception ex)
                {
                    Log4NetHelper.Error($"批量导出失败({ex.Message})");
                }
                finally
                {
                    IsLoading = Visibility.Collapsed;
                }
            });
            //导出压装列表Excel
            ExportExcelCommand = new DelegateCommand(async () =>
            {
                //获取选中数据
                //var checkDatas = ProductDatas.Where(m => m.IsChecked).ToList();
                //if (checkDatas.Count <= 0)
                //{
                //    dialogService.Alert("请先选中一条数据");
                //    return;
                //}
                //选择文件夹
                FolderBrowserDialog fbd = new FolderBrowserDialog();
                if (fbd.ShowDialog() != System.Windows.Forms.DialogResult.OK) return;
                //初始化进度
                //ExportSchedule = $"0/{checkDatas.Count}";
                IsLoading = Visibility.Visible;
                try
                {
                    await Task.Run(() =>
                    {
                        //$"{fbd.SelectedPath}\\压装结果-{DateTime.Now:yyyyMMdd}.xlsx".ToExcel(checkDatas, _colVis, schedule =>
                        //{
                        //更新进度
                        //ExportSchedule = $"{schedule}/{checkDatas.Count}";
                        //});
                        //打开报告所在文件夹
                        Process.Start("explorer.exe", fbd.SelectedPath);
                    });
                }
                catch (Exception ex)
                {
                    Log4NetHelper.Error($"导出失败({ex.Message})");
                }
                finally
                {
                    IsLoading = Visibility.Collapsed;
                }
            });
            //删除
            DeleteCommand = new DelegateCommand<int?>((int? id) =>
            {
                //获取选中数据
                var datas = ProductDatas.Where(m => m.IsChecked).ToList();
                if (datas.Count <= 0)
                {
                    dialogService.Alert("请先选中一条数据");
                    return;
                }
                dialogService.Alert("是否批量删除所有选中的生产数据？", "批量删除前确认", false, async () =>
                {
                    var ids = datas.Select(m => m.Id).ToList();
                    //删除
                    if (await SqlSugarHelper.Instance.Deleteable<ProductData>().Where(m => ids.Contains(m.Id)).ExecuteCommandAsync() > 0)
                    {
                        //同步删除采集数据
                        if (await SqlSugarHelper.Instance.Deleteable<ProductDataGather>().Where(m => ids.Contains(m.ProductDataId)).ExecuteCommandAsync() > 0)
                        {
                            for (int i = 0; i < datas.Count; i++)
                            {
                                if (!(datas[i] is ProductData productData)) continue;
                                ProductDatas.Remove(productData);
                            }
                        }
                        //使用VACUUM命令缩小数据库
                        await SqlSugarHelper.Instance.Ado.ExecuteCommandAsync("VACUUM ProductData;VACUUM ProductDataGather;");
                        CheckedCount = 0;
                    }
                    else
                    {
                        dialogService.Alert("批量删除生产数据失败");
                    }
                });
            });
            //查看详情
            DetailCommand = new DelegateCommand<int?>((int? id) =>
            {
                if (!(ProductDatas.FirstOrDefault(m => m.Id == id) is ProductData productData) || productData is null) return;
                dialogService.ShowDialog("HistoryDetail", new DialogParameters
                {
                    { "productData", productData },
                }, callback =>
                {
                    if (callback.Result == ButtonResult.OK)
                    {

                    }
                });
            });
            //单击行切换选中
            CheckItemCommand = new DelegateCommand<int?>((int? id) =>
            {
                if (id <= 0)
                {
                    CheckedAll = !CheckedAll;
                    for (int i = 0; i < ProductDatas.Count; i++)
                    {
                        if (!(ProductDatas[i] is ProductData productData)) continue;
                        productData.IsChecked = CheckedAll;
                    }
                }
                else
                {
                    if (!(ProductDatas.FirstOrDefault(m => m.Id == id) is ProductData productData) || productData is null) return;
                    productData.IsChecked = !productData.IsChecked;
                }
                CheckedCount = ProductDatas.Count(m => m.IsChecked);
            });
            //设置列显示
            SetColVisCommand = new DelegateCommand(() =>
            {
                dialogService.ShowDialog("ColVisConfig", new DialogParameters
                {
                    //{ "gather", datas }
                }, callback =>
                {
                    if (callback.Result == ButtonResult.OK)
                    {
                        RefreshColVis();
                    }
                });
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
            if (parameters.GetValue<string>("deviceNo") is string deviceNo)
            {
                _deviceNo = deviceNo;
            }
            if (parameters.GetValue<Models.Account>("account") is Models.Account account)
            {
                CurAccount = account;
            }
            if (parameters.GetValue<List<ProductDataGather>[]>("baseLines") is List<ProductDataGather>[] baseLines)
            {
                _baseLines = baseLines;
            }
            if (parameters.GetValue<bool>("detailEx") is bool detailEx)
            {
                OpenDetailEx = detailEx;
            }
        }

        /// <summary>
        /// 刷新列显示
        /// </summary>
        private void RefreshColVis()
        {
            //查询列显示配置
            _colVisConfig = SqlSugarHelper.Instance.Queryable<Dict>().First(m => m.Key == "ColVisConfig");
            if (_colVisConfig is null || string.IsNullOrWhiteSpace(_colVisConfig.Value)) return;
            _colVis =  _colVisConfig.Value.ToObject<ObservableCollection<ItemChecked>>();
            //设置列显示
            if (_dgMain is null) return;
            foreach (var col in _colVis)
            {
                _dgMain.Columns[(int)col.Key].Visibility = col.IsChecked ? Visibility.Visible : Visibility.Collapsed;
            }
        }
    }
}
