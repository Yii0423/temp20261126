using DynamicMaster.Common.Helper;
using DynamicMaster.Dtos;
using FittingMaster.Common.Helper;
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

namespace DynamicMaster.ViewModels.Dialogs.Device
{
    /// <summary>
    /// 更新日志
    /// </summary>
    public class RefreshLogViewModel : BindableBase, IDialogAware
    {
        /// <summary>
        /// 标题
        /// </summary>
        private string _title = "更新日志";
        public string Title
        {
            get { return _title; }
            set { SetProperty(ref _title, value); }
        }

        /// <summary>
        /// 更新日志
        /// </summary>
        private ObservableCollection<RefreshLog> _content = new ObservableCollection<RefreshLog>(RefreshLogHelper.Logs);
        public ObservableCollection<RefreshLog> Content
        {
            get { return _content; }
            set { SetProperty(ref _content, value); }
        }

        /// <summary>
        /// 关闭
        /// </summary>
        public DelegateCommand<RoutedEventArgs> CloseCommand { get; private set; }
        /// <summary>
        /// 窗体拖动
        /// </summary>
        public DelegateCommand<MouseButtonEventArgs> DragMoveCommand { get; private set; }
        /// <summary>
        /// 确认
        /// </summary>
        public DelegateCommand<RoutedEventArgs> SureCommand { get; private set; }

        public RefreshLogViewModel()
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
            //确认
            SureCommand = new DelegateCommand<RoutedEventArgs>((RoutedEventArgs e) =>
            {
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

        }
    }
}
