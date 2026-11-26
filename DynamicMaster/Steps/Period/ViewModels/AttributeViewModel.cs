using DynamicMaster.Dtos;
using DynamicMaster.Models;
using Prism.Commands;
using Prism.Events;
using Prism.Mvvm;
using Prism.Regions;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DynamicMaster.Common.Helper;
using static DynamicMaster.Common.Helper.EventAggregatorHelper;

namespace DynamicMaster.Steps.Period.ViewModels
{
    /// <summary>
    /// 周期步骤属性页
    /// </summary>
    public class AttributeViewModel : BindableBase, INavigationAware
    {
        private IEventAggregator _eventAggregator;

        /// <summary>
        /// 通道可选列表
        /// </summary>
        private ObservableCollection<Channel> channels = new ObservableCollection<Channel>();
        public ObservableCollection<Channel> Channels
        {
            get { return channels; }
            set { SetProperty(ref channels, value); }
        }

        /// <summary>
        /// 通道选中项
        /// </summary>
        private Channel _selectedChannel = new Channel();
        public Channel SelectedChannel
        {
            get { return _selectedChannel; }
            set
            {
                SetProperty(ref _selectedChannel, value);
                if (!(value is null) && !(Step is null))
                {
                    Step.StepDetail.ChannelId = value.Id;
                    UpdateStep();
                }
            }
        }

        /// <summary>
        /// 步骤
        /// </summary>
        public Step _step = new Step();
        public Step Step
        {
            get { return _step; }
            set { SetProperty(ref _step, value); }
        }

        /// <summary>
        /// 时间转秒数
        /// </summary>
        public TimeToCycle _timeToCycle = new TimeToCycle();
        public TimeToCycle TimeToCycle
        {
            get { return _timeToCycle; }
            set { SetProperty(ref _timeToCycle, value); }
        }

        /// <summary>
        /// 周期是否为次数
        /// </summary>
        public bool _isCycle = true;
        public bool IsCycle
        {
            get { return _isCycle; }
            set { SetProperty(ref _isCycle, value); }
        }

        /// <summary>
        /// 周期是否为时间
        /// </summary>
        public bool _isTime;
        public bool IsTime
        {
            get { return _isTime; }
            set { SetProperty(ref _isTime, value); }
        }

        /// <summary>
        /// 更新周期值
        /// </summary>
        public DelegateCommand RefreshCycleCommand { get; private set; }
        /// <summary>
        /// 更新周期类型
        /// </summary>
        public DelegateCommand<RoutedEventArgs> RefreshCycleTypeCommand { get; private set; }
        /// <summary>
        /// 更新Step
        /// </summary>
        public DelegateCommand UpdateStepCommand { get; private set; }

        public AttributeViewModel(IEventAggregator eventAggregator)
        {
            _eventAggregator = eventAggregator;
            //更新周期值
            RefreshCycleCommand = new DelegateCommand(() =>
            {
                Step.StepDetail.CirculateTime = TimeToCycle?.TotalSecond ?? 0;
                eventAggregator.GetEvent<RefreshCirculateEvent>().Publish(Step);
                UpdateStep();
            });
            //更新周期类型
            RefreshCycleTypeCommand = new DelegateCommand<RoutedEventArgs>((RoutedEventArgs e) =>
            {
                if (!(e.Source is RadioButton radioButton)) return;
                Step.StepDetail.CirculateType = radioButton.Name.Contains("Times") ? StepCirculateType.ByCycle : StepCirculateType.ByTime;
                eventAggregator.GetEvent<RefreshCirculateEvent>().Publish(Step);
                UpdateStep();
            });
            //更新Step实例
            UpdateStepCommand = new DelegateCommand(UpdateStep);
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
            if (navigationContext.Parameters.GetValue<ObservableCollection<Channel>>("channels") is ObservableCollection<Channel> channels)
            {
                Channels = channels;
                if (Channels.Any())
                {
                    SelectedChannel = Channels.First();
                }
            }
            if (navigationContext.Parameters.GetValue<Step>("step") is Step step)
            {
                Step = step;
                IsTime = Step.StepDetail.CirculateType == StepCirculateType.ByTime;
                IsCycle = !IsTime;
                var time = Step.StepDetail.CirculateTime.SecondToTime();
                TimeToCycle.Day = time.Item1;
                TimeToCycle.Hour = time.Item2;
                TimeToCycle.Minute = time.Item3;
                TimeToCycle.Second = time.Item4;

                if (!(Step is null))
                {
                    if (Step.StepDetail.ChannelId > 0)
                    {
                        SelectedChannel = Channels.FirstOrDefault(m => m.Id == Step.StepDetail.ChannelId);
                    }
                    else if (Channels.Any())
                    {
                        Step.StepDetail.ChannelId = SelectedChannel.Id;
                    }
                }
            }
        }

        /// <summary>
        /// 更新Step实例
        /// </summary>
        private void UpdateStep()
        {
            //发布事件-更新Step实例
            _eventAggregator.GetEvent<UpdateStepInstanceEvent>().Publish(Step);
        }
    }
}
