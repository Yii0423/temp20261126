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
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using UTMTopCS.Model;
using static DynamicMaster.Common.Helper.EventAggregatorHelper;

namespace DynamicMaster.ViewModels.Dialogs
{
    /// <summary>
    /// IO监控
    /// </summary>
    public class IOSwitchViewModel : BindableBase, IDialogAware
    {
        private readonly CancellationTokenSource _cts = new CancellationTokenSource();

        /// <summary>
        /// 标题
        /// </summary>
        private string _title = "IO监控";
        public string Title
        {
            get { return _title; }
            set { SetProperty(ref _title, value); }
        }

        /// <summary>
        /// IO开关
        /// </summary>
        private ObservableCollection<IOSwitch> _iOSwitches = new ObservableCollection<IOSwitch>();
        public ObservableCollection<IOSwitch> IOSwitches
        {
            get { return _iOSwitches; }
            set { SetProperty(ref _iOSwitches, value); }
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
        /// 执行动作
        /// </summary>
        public DelegateCommand<IOSwitchAction> DoActionCommand { get; private set; }

        #endregion

        public IOSwitchViewModel(IDialogService dialogService, IEventAggregator eventAggregator)
        {
            //关闭
            CloseCommand = new DelegateCommand<RoutedEventArgs>((RoutedEventArgs e) =>
            {
                try
                {
                    _cts.Cancel();
                }
                catch { }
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
            //执行动作
            DoActionCommand = new DelegateCommand<IOSwitchAction>((IOSwitchAction iosa) =>
            {
                try
                {
                    foreach (var item in IOSwitches)
                    {
                        if (item.Actions.FirstOrDefault(m => m.Id == iosa.Id) is IOSwitchAction action)
                        {
                            item.UIO.SendAction(action.Name);
                            eventAggregator.GetEvent<GlobalHintEvent>().Publish(new Hint("执行动作成功"));
                            break;
                        }
                    }
                }
                catch
                {
                    eventAggregator.GetEvent<GlobalHintEvent>().Publish(new Hint("执行动作失败", Notifications.Wpf.NotificationType.Warning));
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
            if (parameters.GetValue<UController>("uController") is UController uController)
            {
                LoadIOs(uController.UIOList);
            }
        }

        /// <summary>
        /// 加载IO
        /// </summary>
        /// <param name="uIOs">原IO集合</param>
        private void LoadIOs(List<UIO> uIOs)
        {
            IOSwitches.Clear();
            foreach (var item in uIOs)
            {
                IOSwitches.Add(new IOSwitch
                {
                    Name = item.IO.Name,
                    Actions = new ObservableCollection<IOSwitchAction>(item.IO.ActionConfigList.Select(m => new IOSwitchAction
                    {
                        Id = m.Id,
                        Name = m.Name,
                    })),
                    UIO = item
                });
            }
        }
    }
}
