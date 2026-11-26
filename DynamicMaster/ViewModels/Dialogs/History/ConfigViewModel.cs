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

namespace DynamicMaster.ViewModels.Dialogs.History
{
    /// <summary>
    /// 列显示配置
    /// </summary>
    public class ConfigViewModel : BindableBase, IDialogAware
    {
        private Dict _colVisConfig;

        /// <summary>
        /// 标题
        /// </summary>
        private string _title = "列显示配置";
        public string Title
        {
            get { return _title; }
            set { SetProperty(ref _title, value); }
        }

        /// <summary>
        /// 列显示情况
        /// </summary>
        public static ObservableCollection<ItemChecked> _colVis = new ObservableCollection<ItemChecked>
        {
            new ItemChecked { Key = 4, Value = "节拍时间", IsChecked = false },
            new ItemChecked { Key = 5, Value = "接触位置", IsChecked = true },
            new ItemChecked { Key = 6, Value = "终止压力", IsChecked = true },
            new ItemChecked { Key = 7, Value = "终止位置", IsChecked = true },
            new ItemChecked { Key = 8, Value = "最大压力", IsChecked = true },
            new ItemChecked { Key = 9, Value = "最大位置", IsChecked = true },
            new ItemChecked { Key = 10, Value = "检测位置", IsChecked = false },
            new ItemChecked { Key = 11, Value = "检测压力", IsChecked = false },
            new ItemChecked { Key = 12, Value = "压装温度", IsChecked = false, Value2 = false },//Value2=false 不显示此勾选项
        };
        public ObservableCollection<ItemChecked> ColVis
        {
            get { return _colVis; }
            set { SetProperty(ref _colVis, value); }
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
        /// 窗体加载
        /// </summary>
        public DelegateCommand LoadedCommand { get; private set; }
        /// <summary>
        /// 保存
        /// </summary>
        public DelegateCommand SaveCommand { get; private set; }

        public ConfigViewModel(IDialogService dialogService)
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
            //保存
            SaveCommand = new DelegateCommand(async () =>
            {
                //if (ColVis.Count(m => m.IsChecked) > 5)
                //{
                //    dialogService.Alert("要显示的列过多，无法完全显示");
                //    return;
                //}
                try
                {
                    if (_colVisConfig is null)
                    {
                        _colVisConfig = new Dict { Key = "ColVisConfig" };
                    }
                    _colVisConfig.Value = ColVis.ToJson();
                    if (_colVisConfig.Id > 0)
                    {
                        await SqlSugarHelper.Instance.Updateable(_colVisConfig).ExecuteCommandAsync();
                    }
                    else
                    {
                        _colVisConfig.Id = await SqlSugarHelper.Instance.Insertable(_colVisConfig).ExecuteReturnIdentityAsync();
                    }
                    RequestClose?.Invoke(new DialogResult(ButtonResult.OK));
                }
                catch
                {
                    dialogService.Alert("保存列显示配置失败");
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
            _colVisConfig = SqlSugarHelper.Instance.Queryable<Dict>().First(m => m.Key == "ColVisConfig");
            if (_colVisConfig is null || string.IsNullOrWhiteSpace(_colVisConfig.Value)) return;
            ColVis = _colVisConfig.Value.ToObject<ObservableCollection<ItemChecked>>();
        }
    }
}
