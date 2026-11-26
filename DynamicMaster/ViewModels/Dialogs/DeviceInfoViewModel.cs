using DynamicMaster.Common.Helper;
using DynamicMaster.Dtos;
using FittingMaster.Common.Helper;
using Prism.Commands;
using Prism.Events;
using Prism.Mvvm;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using UTMTopCS.Model;
using static DynamicMaster.Common.Helper.EventAggregatorHelper;

namespace DynamicMaster.ViewModels.Dialogs
{
    /// <summary>
    /// 设备信息
    /// </summary>
    public class DeviceInfoViewModel : BindableBase, IDialogAware
    {
        /// <summary>
        /// 标题
        /// </summary>
        private string _title = "设备信息";
        public string Title
        {
            get { return _title; }
            set { SetProperty(ref _title, value); }
        }

        /// <summary>
        /// 软件版本号
        /// </summary>
        public string Version => RefreshLogHelper.Version;

        /// <summary>
        /// 设备信息
        /// </summary>
        private DeviceInfo _deviceInfo = new DeviceInfo();
        public DeviceInfo DeviceInfo
        {
            get { return _deviceInfo; }
            set { SetProperty(ref _deviceInfo, value); }
        }

        #region 事件

        /// 关闭
        /// </summary>
        public DelegateCommand<RoutedEventArgs> CloseCommand { get; private set; }
        /// <summary>
        /// 窗体拖动
        /// </summary>
        public DelegateCommand<MouseButtonEventArgs> DragMoveCommand { get; private set; }
        /// <summary>
        /// 窗体加载
        /// </summary>
        public DelegateCommand LoadedCommand { get; private set; }
        /// <summary>
        /// 切换超级管理员
        /// </summary>
        public DelegateCommand<MouseButtonEventArgs> AdminCommand { get; private set; }
        /// <summary>
        /// 更新日志
        /// </summary>
        public DelegateCommand RefreshLogCommand { get; private set; }

        #endregion

        public DeviceInfoViewModel(IEventAggregator eventAggregator, IDialogService dialogService)
        {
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
            //窗体加载
            LoadedCommand = new DelegateCommand(() => { });
            //切换超级管理员
            AdminCommand = new DelegateCommand<MouseButtonEventArgs>((MouseButtonEventArgs e) =>
            {
                if (e.ClickCount < 3) return;
                eventAggregator.GetEvent<GlobalHintEvent>().Publish(new Hint("已进入超级管理员模式"));
                RequestClose?.Invoke(new DialogResult(ButtonResult.OK, new DialogParameters { { "account", new Models.Account
                {
                    Name = "admin",
                    Level = 99
                }} }));
            });
            //更新日志
            RefreshLogCommand = new DelegateCommand(() =>
            {
                dialogService.ShowDialog("RefreshLog", new DialogParameters(), callback =>
                {
                    if (callback.Result == ButtonResult.OK)
                    {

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
            if (parameters.GetValue<UController>("uController") is UController uController)
            {
                DeviceInfo.DeviceName = uController.DeviceName;
                DeviceInfo.Version = uController.Version;
            }
        }
    }
}
