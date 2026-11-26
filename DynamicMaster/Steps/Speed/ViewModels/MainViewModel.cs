using DynamicMaster.Dtos;
using DynamicMaster.Models;
using MaterialDesignThemes.Wpf;
using Prism.Commands;
using Prism.Events;
using Prism.Mvvm;
using Prism.Regions;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DynamicMaster.Common.Helper;
using static DynamicMaster.Common.Helper.EventAggregatorHelper;

namespace DynamicMaster.Steps.Speed.ViewModels
{
    /// <summary>
    /// 直线加载步骤主页
    /// </summary>
    public class MainViewModel : BindableBase, INavigationAware
    {
        /// <summary>
        /// 步骤
        /// </summary>
        private Step _step = new Step()
        {
            Type = StepType.Pressure,
            StepDetail = new SpeedStepBySpeed
            {
                CirculateType = StepCirculateType.ByTime
            }
        };
        public Step Step
        {
            get { return _step; }
            set { SetProperty(ref _step, value); }
        }

        /// <summary>
        /// 窗体阴影
        /// </summary>
        private ShadowDepth _elevation = ShadowDepth.Depth0;
        public ShadowDepth Elevation
        {
            get { return _elevation; }
            set { SetProperty(ref _elevation, value); }
        }

        /// <summary>
        /// 窗体加载
        /// </summary>
        public DelegateCommand<RoutedEventArgs> LoadedCommand { get; private set; }
        /// <summary>
        /// 控件选中
        /// </summary>
        public DelegateCommand<MouseButtonEventArgs> SelectedCommand { get; private set; }
        /// <summary>
        /// 移除控件
        /// </summary>
        public DelegateCommand<UserControl> RemoveCommand { get; private set; }

        public MainViewModel(IRegionManager regionManager, IEventAggregator eventAggregator)
        {
            UserControl main = null;
            ObservableCollection<Channel> channels = new ObservableCollection<Channel>();
            //窗体加载
            LoadedCommand  = new DelegateCommand<RoutedEventArgs>((RoutedEventArgs e) =>
            {
                if (!(e.Source is UserControl uc) || Step is null || !(uc.FindParents<StackPanel>()?.FirstOrDefault() is StackPanel sp)) return;
                main = uc;
                if (string.IsNullOrWhiteSpace(uc.Uid))
                {
                    uc.Uid = Step.Id.ToString();
                    if (uc.FindParents<UserControl>()?.FirstOrDefault() is UserControl parent)
                    {
                        Step.ParentId = Convert.ToInt64(parent.Uid);
                    }
                    Step.ClassName = "SpeedStep";
                    Step.Remark = (sp.Tag ?? "").ToString();
                    //发布事件-添加控件后同步新增Step实例
                    eventAggregator.GetEvent<AddStepInstanceEvent>().Publish((sp, Step));
                }
                else
                {
                    Step.Id = Convert.ToInt64(uc.Uid);
                }
                //发布事件-查询Step实例
                eventAggregator.GetEvent<SelectStepInstanceEvent>().Publish(Step.Id);
            });
            //控件选中
            SelectedCommand = new DelegateCommand<MouseButtonEventArgs>((MouseButtonEventArgs e) =>
            {
                if (!(e.Source is UserControl uc)) return;
                uc.FindParents<StackPanel>()?.FirstOrDefault()?.FindChildrenByVisualTree<UserControl>()?.ForEach(u => u.DisableAdorner());
                uc.EnableAdorner();
                //Elevation = ShadowDepth.Depth1;
                //发布事件-取消选中效果
                eventAggregator.GetEvent<CancelSelectedEvent>().Publish(Step?.Id ?? 0);
                //属性栏导航重置
                regionManager.RequestNavigate("AttributeRegion", "SpeedStepAttribute", new NavigationParameters
                {
                    { "step", Step },
                    { "channels", channels },
                });
                e.Handled = true;
            });
            //移除控件
            RemoveCommand = new DelegateCommand<UserControl>((UserControl uc) =>
            {
                if (Step is null || !(uc.FindParents<StackPanel>()?.FirstOrDefault() is StackPanel sp)) return;
                sp.Children.Remove(uc);
                //发布事件-移除控件后同步删除Step实例
                eventAggregator.GetEvent<RemoveStepInstanceEvent>().Publish((sp, Step.Id));
            });
            //订阅事件-查询Step实例
            eventAggregator.GetEvent<SelectStepInstanceCallbackEvent>().Subscribe(e =>
            {
                Step = e.Item1;
                channels = e.Item2;
            }, ThreadOption.PublisherThread, true, m => m.Item1.Id == Step?.Id);
            //订阅事件-取消选中效果
            eventAggregator.GetEvent<CancelSelectedEvent>().Subscribe(id =>
            {
                main.DisableAdorner();
            }, ThreadOption.PublisherThread, true, m => m != Step?.Id);
            //订阅事件-刷新周期显示
            eventAggregator.GetEvent<RefreshCirculateEvent>().Subscribe(step =>
            {
                if (main is null) return;
                if (!(main.FindChildrenByVisualTree<TextBlock>().FirstOrDefault(m => (m.Tag ?? "").ToString() == "Circulate") is TextBlock tb)) return;
                tb.GetBindingExpression(TextBlock.TextProperty).UpdateTarget();
            }, ThreadOption.PublisherThread, true, m => m.Id == Step?.Id);
        }

        public bool IsNavigationTarget(NavigationContext navigationContext)
        {
            return true;
        }

        public void OnNavigatedFrom(NavigationContext navigationContext)
        {

        }

        public void OnNavigatedTo(NavigationContext navigationContext)
        {
            Step = navigationContext.Parameters.GetValue<Step>("step");
        }
    }
}
