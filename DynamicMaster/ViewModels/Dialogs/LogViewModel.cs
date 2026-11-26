using DynamicMaster.Common.Helper;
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

namespace DynamicMaster.ViewModels.Dialogs
{
    /// <summary>
    /// 报警日志
    /// </summary>
    public class LogViewModel : BindableBase, IDialogAware
    {
        /// <summary>
        /// 标题
        /// </summary>
        private string _title = "报警日志";
        public string Title
        {
            get { return _title; }
            set { SetProperty(ref _title, value); }
        }

        #region 筛选条件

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
        private DateTime _timeEnd = DateTime.Now.AddHours(1);
        public DateTime TimeEnd
        {
            get { return _timeEnd; }
            set { SetProperty(ref _timeEnd, value); }
        }

        #endregion

        /// <summary>
        /// 日志数据
        /// </summary>
        private ObservableCollection<ErrorLog> _logs = new ObservableCollection<ErrorLog>();
        public ObservableCollection<ErrorLog> Logs
        {
            get { return _logs; }
            set { SetProperty(ref _logs, value); }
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
        /// <summary>
        /// 查询
        /// </summary>
        public DelegateCommand SearchCommand { get; private set; }

        public LogViewModel()
        {
            //窗体加载
            LoadedCommand = new DelegateCommand<RoutedEventArgs>((RoutedEventArgs e) =>
            {
                if (!(e.Source is Page page)) return;
                if (!(page.FindChildrenByVisualTree<DataGrid>().FirstOrDefault(m => m.Name == "DgMain") is DataGrid dgMain)) return;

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
            //查询
            SearchCommand = new DelegateCommand(async () =>
            {
                //开始时间/结束时间
                DateTime.TryParse($"{DateBegin:yyyy-MM-dd} {TimeBegin:HH:mm:ss.000}", out DateTime begin);
                DateTime.TryParse($"{DateEnd:yyyy-MM-dd} {TimeEnd:HH:mm:ss.999}", out DateTime end);
                var datas = await SqlSugarHelper.Instance.Queryable<ErrorLog>()
                .Where(m => !m.IsDel && m.CreateTime >= begin && m.CreateTime <= end)
                .OrderBy("createTime desc")
                .ToListAsync();
                Logs = new ObservableCollection<ErrorLog>(datas);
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
