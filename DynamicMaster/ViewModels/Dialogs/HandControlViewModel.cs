using DynamicMaster.Common.Helper;
using DynamicMaster.Dtos;
using Prism.Commands;
using Prism.Events;
using Prism.Mvvm;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using static DynamicMaster.Common.Helper.EventAggregatorHelper;

namespace DynamicMaster.ViewModels.Dialogs
{
    /// <summary>
    /// 手动控制
    /// </summary>
    public class HandControlViewModel : BindableBase, IDialogAware
    {
        /// <summary>
        /// 通道
        /// </summary>
        private ObservableCollection<Channel> _channels;

        /// <summary>
        /// 标题
        /// </summary>
        private string _title = "手动控制";
        public string Title
        {
            get { return _title; }
            set { SetProperty(ref _title, value); }
        }

        /// <summary>
        /// 轴
        /// </summary>
        private ObservableCollection<Axis> _axises = new ObservableCollection<Axis>();
        public ObservableCollection<Axis> Axises
        {
            get { return _axises; }
            set { SetProperty(ref _axises, value); }
        }

        #region 事件

        /// <summary>
        /// 关闭
        /// </summary>
        public DelegateCommand<RoutedEventArgs> CloseCommand { get; private set; }
        /// <summary>
        /// 窗体拖动
        /// </summary>
        public DelegateCommand<MouseButtonEventArgs> DragMoveCommand { get; private set; }
        /// <summary>
        /// 上升
        /// </summary>
        public DelegateCommand<long?> MoveUpCommand { get; private set; }
        /// <summary>
        /// 停止
        /// </summary>
        public DelegateCommand<long?> MoveStopCommand { get; private set; }
        /// <summary>
        /// 下降
        /// </summary>
        public DelegateCommand<long?> MoveDownCommand { get; private set; }

        #endregion

        public HandControlViewModel(IEventAggregator eventAggregator, IDialogService dialogService)
        {
            //关闭
            CloseCommand = new DelegateCommand<RoutedEventArgs>((RoutedEventArgs e) =>
            {
                try
                {
                    //TODO 切回步骤模式

                }
                finally
                {
                    RequestClose?.Invoke(new DialogResult(ButtonResult.No));
                }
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
            //增加
            MoveUpCommand = new DelegateCommand<long?>((long? id) =>
            {
                var channel = _channels.FirstOrDefault(m => m.Id == id);
                if (channel is null) return;
                var axis = Axises.FirstOrDefault(m => m.Id == channel.AxisId);
                if (axis is null) return;
                if (axis.UAxis.IsError)
                {
                    eventAggregator.GetEvent<GlobalHintEvent>().Publish(new Hint("轴状态异常"));
                    return;
                }
                try
                {
                    axis.UAxis.SendOpenEx(channel.Control, 1);
                }
                catch (Exception ex)
                {
                    dialogService.Alert(ex.Message);
                }
            });
            //停止
            MoveStopCommand = new DelegateCommand<long?>((long? id) =>
            {
                var channel = _channels.FirstOrDefault(m => m.Id == id);
                if (channel is null) return;
                var axis = Axises.FirstOrDefault(m => m.Id == channel.AxisId);
                if (axis is null) return;
                if (axis.UAxis.IsError)
                {
                    eventAggregator.GetEvent<GlobalHintEvent>().Publish(new Hint("轴状态异常"));
                    return;
                }
                try
                {
                    axis.UAxis.SendOpen(0);
                }
                catch (Exception ex)
                {
                    dialogService.Alert(ex.Message);
                }
            });
            //下降
            MoveDownCommand = new DelegateCommand<long?>((long? id) =>
            {
                var channel = _channels.FirstOrDefault(m => m.Id == id);
                if (channel is null) return;
                var axis = Axises.FirstOrDefault(m => m.Id == channel.AxisId);
                if (axis is null) return;
                if (axis.UAxis.IsError)
                {
                    eventAggregator.GetEvent<GlobalHintEvent>().Publish(new Hint("轴状态异常"));
                    return;
                }
                try
                {
                    axis.UAxis.SendOpenEx(channel.Control, 2);
                }
                catch (Exception ex)
                {
                    dialogService.Alert(ex.Message);
                }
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
            if (parameters.GetValue<ObservableCollection<Channel>>("channels") is ObservableCollection<Channel> channels)
            {
                _channels = channels;
            }
            if (parameters.GetValue<ObservableCollection<Axis>>("axises") is ObservableCollection<Axis> axises)
            {
                foreach (var axis in axises)
                {
                    axis.Channels = new ObservableCollection<Channel>(_channels.Where(m => m.AxisId == axis.Id));
                }
                Axises = axises;
                //TODO 切到手动模式
            }
        }
    }
}
