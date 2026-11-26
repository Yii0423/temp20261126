using DynamicMaster.Common.Helper;
using DynamicMaster.Dtos;
using DynamicMaster.Models;
using DynamicMaster.Steps;
using Prism.Commands;
using Prism.Events;
using Prism.Ioc;
using Prism.Mvvm;
using Prism.Regions;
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
using static DynamicMaster.Common.Helper.EventAggregatorHelper;

namespace DynamicMaster.ViewModels.Dialogs
{
    /// <summary>
    /// 步骤方案
    /// </summary>
    public class StepManageViewModel : BindableBase, IDialogAware
    {
        private readonly IRegionManager _regionManager;
        private IContainerProvider _containerProvider;
        private ObservableCollection<Axis> _axises;
        /// <summary>
        /// 通道
        /// </summary>
        private ObservableCollection<Channel> _channels;
        /// <summary>
        /// 当前可选通道
        /// </summary>
        private ObservableCollection<Channel> _curChannels;

        /// <summary>
        /// 欲拖放进的区域索引
        /// </summary>
        private int _dragIndex;

        /// <summary>
        /// 标题
        /// </summary>
        private string _title = "步骤方案";
        public string Title
        {
            get { return _title; }
            set { SetProperty(ref _title, value); }
        }

        /// <summary>
        /// 步骤方案
        /// </summary>
        private ObservableCollection<ItemChecked> _technologyFiles = new ObservableCollection<ItemChecked>();
        public ObservableCollection<ItemChecked> TechnologyFiles
        {
            get { return _technologyFiles; }
            set { SetProperty(ref _technologyFiles, value); }
        }

        /// <summary>
        /// 试验步骤
        /// </summary>
        private ObservableCollection<Step> _steps = new ObservableCollection<Step>();
        public ObservableCollection<Step> Steps
        {
            get { return _steps; }
            set
            {
                SetProperty(ref _steps, value);
                ShowHint = Steps.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        /// <summary>
        /// 是否显示拖拽提示
        /// </summary>
        private Visibility _showHint = Visibility.Visible;
        public Visibility ShowHint
        {
            get { return _showHint; }
            set { SetProperty(ref _showHint, value); }
        }

        /// <summary>
        /// 是否存在步骤方案
        /// </summary>
        private bool _technologyEnable;
        public bool TechnologyEnable
        {
            get { return _technologyEnable; }
            set { SetProperty(ref _technologyEnable, value); }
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
        /// 控件拖出
        /// </summary>
        public DelegateCommand<MouseButtonEventArgs> DragDropCommand { get; private set; }
        /// <summary>
        /// 控件拖入
        /// </summary>
        public DelegateCommand<DragEventArgs> DropCommand { get; private set; }
        /// <summary>
        /// 控件拖入结束
        /// </summary>
        public DelegateCommand<DragEventArgs> DragOverCommand { get; private set; }
        /// <summary>
        /// 控件拖入离开
        /// </summary>
        public DelegateCommand<DragEventArgs> DragLeaveCommand { get; private set; }
        /// <summary>
        /// 步骤方案切换选中
        /// </summary>
        public DelegateCommand<long?> TechnologyChangeCommand { get; private set; }
        /// <summary>
        /// 新增步骤方案
        /// </summary>
        public DelegateCommand AddTechnologyCommand { get; private set; }
        /// <summary>
        /// 编辑步骤方案
        /// </summary>
        public DelegateCommand<long?> EditTechnologyCommand { get; private set; }
        /// <summary>
        /// 删除步骤方案
        /// </summary>
        public DelegateCommand<long?> DeleteTechnologyCommand { get; private set; }
        /// <summary>
        /// 默认工艺配置
        /// </summary>
        public DelegateCommand ConfigTechnologyCommand { get; private set; }
        /// <summary>
        /// 保存工艺相关
        /// </summary>
        public DelegateCommand SaveTechnologyCommand { get; private set; }

        #endregion

        public StepManageViewModel(IEventAggregator eventAggregator, IRegionManager regionManager, IDialogService dialogService)
        {
            _regionManager = regionManager;
            StackPanel spMain = null;
            //加载步骤方案
            async Task RefreshTechnologyFileAsync()
            {
                var tfs = (await SqlSugarHelper.Instance.Queryable<Models.Technology>().ToListAsync())
                    .Select((m, index) => new ItemChecked
                    {
                        Key = m.Id,
                        Value = m.Title,
                        Value2 = m.AxisId,
                        Sort = index + 1
                    });
                TechnologyFiles = new ObservableCollection<ItemChecked>(tfs);
                TechnologyEnable = TechnologyFiles.Any();
            }
            //加载子控件(临时递归方法)
            void LoadChild(StackPanel sp, List<Step> steps)
            {
                foreach (Step step in steps)
                {
                    var _class = _containerProvider.Resolve<IStep>(step.ClassName);
                    step.StepDetail = _class.ToStepDetail(step.StepDetailJson);
                    var view = _class.MainView(step.Id.ToString());
                    sp.Children.Add(view);
                    sp.RealignControls();
                    var child = Steps.Where(m => m.ParentId == step.Id).OrderBy(m => m.Sort).ToList();
                    if (child.Any())
                    {
                        LoadChild(view.FindChildrenByLogicalTree<StackPanel>().FirstOrDefault(m => (m.Tag ?? "").ToString() == "Main"), child);
                    }
                }
            }
            //切换选中项
            async Task SetCheckedItemAsync(int id = 0)
            {
                spMain?.Children.Clear();
                //属性栏导航重置
                _regionManager.RequestNavigate("AttributeRegion", "DefaultAttribute");
                if (!TechnologyFiles.Any()) return;
                for (int i = 0; i < TechnologyFiles.Count; i++)
                {
                    if (!(TechnologyFiles[i] is ItemChecked tf)) continue;
                    if (id == 0) id = tf.Key.ObjToInt();
                    tf.IsChecked = tf.Key == id;
                    if (!tf.IsChecked) continue;
                    var steps = await SqlSugarHelper.Instance.Queryable<Step>().Where(m => m.TechnologyId == tf.Key).OrderBy(m => m.Sort).ToListAsync();
                    Steps = new ObservableCollection<Step>(steps);
                    LoadChild(spMain, steps.Where(m => m.ParentId == 0).ToList());
                    //加载通道列表
                    _curChannels = new ObservableCollection<Channel>(_channels.Where(m => m.AxisId == (long)tf.Value2).ToList());
                }
            }
            //窗体加载
            LoadedCommand = new DelegateCommand<RoutedEventArgs>(async (RoutedEventArgs e) =>
            {
                if (!(e.Source is Page page)) return;
                if (!(page.FindChildrenByLogicalTree<StackPanel>()?.FirstOrDefault(m => m.Name == "SpMain") is StackPanel sp)) return;
                spMain = sp;

                RegionManager.SetRegionManager(page, _regionManager);
                RegionManager.UpdateRegions();

                await RefreshTechnologyFileAsync();
                await SetCheckedItemAsync();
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
            //控件拖出
            DragDropCommand = new DelegateCommand<MouseButtonEventArgs>((MouseButtonEventArgs e) =>
            {
                if (!(e.Source is Border border)) return;
                DragDrop.DoDragDrop(border, border.Tag, DragDropEffects.Copy);
            });
            //控件拖入
            DropCommand = new DelegateCommand<DragEventArgs>((DragEventArgs e) =>
            {
                if (!(e.Source is StackPanel sp) || !(e.Data.GetData(typeof(string)) is string stepName)) return;
                var step = _containerProvider.Resolve<IStep>(stepName);
                var view = step.MainView();
                sp.Children.Insert(_dragIndex, view);
                sp.RealignControls();
                e.Handled = true;
            });
            //控件拖入结束
            DragOverCommand = new DelegateCommand<DragEventArgs>((DragEventArgs e) =>
            {
                if (!(e.Source is StackPanel sp)) return;
                _dragIndex = sp.DragOverEx(e.GetPosition(sp));
                sp.RealignControls(_dragIndex);
                e.Handled = true;
            });
            //控件拖入离开
            DragLeaveCommand = new DelegateCommand<DragEventArgs>((DragEventArgs e) =>
            {
                if (!(e.Source is StackPanel sp)) return;
                sp.RealignControls();
                e.Handled = true;
            });
            //订阅事件-添加控件后同步新增Step实例
            eventAggregator.GetEvent<AddStepInstanceEvent>().Subscribe((tuple) =>
            {
                if (Steps.Any(m => m.Id == tuple.Item2.Id)) return;
                Steps.Add(tuple.Item2);
                //发布事件-查询Step实例回调
                eventAggregator.GetEvent<SelectStepInstanceCallbackEvent>().Publish((tuple.Item2, _curChannels));
                Resort(tuple.Item1);
                ShowHint = Steps.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            });
            //移除子控件对应的实例
            void RemoveChild(Step step)
            {
                Steps.Remove(step);
                List<Step> list = Steps.Where(m => m.ParentId == step.Id).ToList();
                for (int i = 0; i < list.Count; i++)
                {
                    Step child = list[i];
                    RemoveChild(child);
                }
            }
            //订阅事件-移除控件后同步删除Step实例
            eventAggregator.GetEvent<RemoveStepInstanceEvent>().Subscribe((tuple) =>
            {
                var step = Steps.FirstOrDefault(m => m.Id == tuple.Item2);
                if (step is null) return;
                RemoveChild(step);
                Resort(tuple.Item1);
                //属性栏导航重置
                _regionManager.RequestNavigate("AttributeRegion", "DefaultAttribute");
                ShowHint = Steps.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            });
            //订阅事件-查询Step实例
            eventAggregator.GetEvent<SelectStepInstanceEvent>().Subscribe((stepId) =>
            {
                var step = Steps.FirstOrDefault(m => m.Id == stepId);
                if (step is null) return;
                //发布事件-查询Step实例回调
                eventAggregator.GetEvent<SelectStepInstanceCallbackEvent>().Publish((step, _curChannels));
            });
            //步骤方案切换选中
            TechnologyChangeCommand = new DelegateCommand<long?>(async (long? id) =>
            {
                await SetCheckedItemAsync((id ?? 0).ObjToInt());
            });
            //新增步骤方案
            AddTechnologyCommand = new DelegateCommand(() =>
            {
                dialogService.ShowDialog("EditTechnology", new DialogParameters { { "axises", _axises } }, async callback =>
                {
                    if (callback.Result == ButtonResult.OK)
                    {
                        if (callback.Parameters.GetValue<string>("name") is string name
                        && callback.Parameters.GetValue<long>("axisId") is long axisId)
                        {
                            //新增
                            var model = new Models.Technology()
                            {
                                Title = name,
                                AxisId = _axises.FirstOrDefault()?.Id ?? 0,
                            };
                            var id = await SqlSugarHelper.Instance.Insertable(model).ExecuteReturnIdentityAsync();
                            if (id > 0)
                            {
                                model.Id = id;
                                await RefreshTechnologyFileAsync();
                                await SetCheckedItemAsync(id);
                                //记录日志
                                await MainWindowViewModel.AddDealLog(DealLogType.新增步骤方案, oldContent: model.ToJson());
                            }
                            else
                            {
                                dialogService.Alert("新增步骤方案失败");
                            }
                        }
                    }
                });
            });
            //编辑步骤方案
            EditTechnologyCommand = new DelegateCommand<long?>(async (long? id) =>
            {
                if (!(TechnologyFiles.FirstOrDefault(m => m.Key == id) is ItemChecked tf)) return;
                await SetCheckedItemAsync(tf.Key.ObjToInt());
                string oldContent = tf.ToJson();
                dialogService.ShowDialog("EditTechnology", new DialogParameters
                {
                    { "name", tf.Value },
                    { "axises", _axises },
                    { "axisId", tf.Value2 },
                }, async callback =>
                {
                    if (callback.Result == ButtonResult.OK)
                    {
                        if (callback.Parameters.GetValue<string>("name") is string name
                        && callback.Parameters.GetValue<long>("axisId") is long axisId)
                        {
                            //编辑
                            if (await SqlSugarHelper.Instance.Updateable<Models.Technology>().SetColumns(m => new Models.Technology
                            {
                                Title = name,
                                AxisId = axisId
                            }).Where(m => m.Id == tf.Key).ExecuteCommandAsync() > 0)
                            {
                                await RefreshTechnologyFileAsync();
                                await SetCheckedItemAsync(tf.Key.ObjToInt());
                                //记录日志
                                tf.Value = name;
                                tf.Value2 = axisId;
                                await MainWindowViewModel.AddDealLog(DealLogType.编辑步骤方案, correlationId: tf.Key.ObjToInt(), oldContent: oldContent, newContent: tf.ToJson());
                            }
                            else
                            {
                                dialogService.Alert("编辑步骤方案失败");
                            }
                        }
                    }
                });
            });
            //删除步骤方案
            DeleteTechnologyCommand = new DelegateCommand<long?>((long? id) =>
            {
                if (!(TechnologyFiles.FirstOrDefault(m => m.Key == id) is ItemChecked tf)) return;
                dialogService.Alert("是否删除该步骤方案？", "删除前确认", false, async () =>
                {
                    //删除
                    if (await SqlSugarHelper.Instance.Deleteable<Models.Technology>().Where(m => m.Id == tf.Key).ExecuteCommandAsync() > 0)
                    {
                        //同步删除步骤
                        List<Step> steps = await SqlSugarHelper.Instance.Queryable<Step>().Where(m => m.TechnologyId == tf.Key).ToListAsync();
                        if (!(steps is null))
                        {
                            if (await SqlSugarHelper.Instance.Deleteable(steps).ExecuteCommandAsync() > 0)
                            {

                            }
                        }
                        //刷新
                        await RefreshTechnologyFileAsync();
                        await SetCheckedItemAsync();
                        //记录日志
                        await MainWindowViewModel.AddDealLog(DealLogType.删除步骤方案, correlationId: tf.Key.ObjToInt(), oldContent: new
                        {
                            technology = tf,
                            steps,
                        }.ToJson());
                    }
                    else
                    {
                        dialogService.Alert("删除步骤方案失败");
                    }
                });
            });
            //默认工艺配置
            ConfigTechnologyCommand = new DelegateCommand(() =>
            {
                dialogService.ShowDialog("ConfigTechnology", new DialogParameters {
                    { "axises", _axises },
                    { "tfs", TechnologyFiles },
                }, callback => { });
            });
            //保存工艺相关
            SaveTechnologyCommand = new DelegateCommand(async () =>
            {
                //获取当前步骤方案
                if (!(TechnologyFiles.FirstOrDefault(m => m.IsChecked) is ItemChecked tf)) return;
                foreach (var item in Steps)
                {
                    item.TechnologyId = tf.Key.ObjToInt();
                    item.StepDetailJson = item.StepDetail.ToJson();
                }
                //删除就步骤
                await SqlSugarHelper.Instance.Deleteable<Step>().Where(m => m.TechnologyId == tf.Key).ExecuteCommandAsync();
                //保存新步骤
                if (Steps.Any() && await SqlSugarHelper.Instance.Insertable(Steps.ToList()).ExecuteCommandAsync() == 0)
                {
                    dialogService.Alert("保存步骤方案失败");
                    return;
                }
            });
            //订阅事件-更新Step实例
            eventAggregator.GetEvent<UpdateStepInstanceEvent>().Subscribe(step =>
            {
                if (!(Steps.FirstOrDefault(m => m.Id == step.Id) is Step step2)) return;
                step2.StepDetail = step.StepDetail;
            });
        }

        public event Action<IDialogResult> RequestClose;

        public bool CanCloseDialog()
        {
            return true;
        }

        public void OnDialogClosed()
        {
            _regionManager.Regions.Remove("AttributeRegion");
        }

        public void OnDialogOpened(IDialogParameters parameters)
        {
            _containerProvider = (Application.Current as App).Container;
            if (parameters.GetValue<ObservableCollection<Axis>>("axises") is ObservableCollection<Axis> axises)
            {
                _axises = axises;
            }
            if (parameters.GetValue<ObservableCollection<Channel>>("channels") is ObservableCollection<Channel> channels)
            {
                _channels = channels;
            }
        }

        /// <summary>
        /// 同步更新Sort
        /// </summary>
        /// <param name="sp">限定区域</param>
        private void Resort(StackPanel sp)
        {
            for (int i = 0; i < sp.Children.Count; i++)
            {
                if (!(sp.Children[i] is UserControl uc) || !(Steps.FirstOrDefault(m => m.Id == Convert.ToInt64(uc.Uid)) is Step step)) continue;
                step.Sort = i;
            }
        }
    }
}
