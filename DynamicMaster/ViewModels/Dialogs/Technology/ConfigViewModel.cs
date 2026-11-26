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

namespace DynamicMaster.ViewModels.Dialogs.Technology
{
    /// <summary>
    /// 默认步骤方案
    /// </summary>
    public class ConfigViewModel : BindableBase, IDialogAware
    {
        /// <summary>
        /// 标题
        /// </summary>
        private string _title = "配置默认步骤方案";
        public string Title
        {
            get { return _title; }
            set { SetProperty(ref _title, value); }
        }

        /// <summary>
        /// 工位列表
        /// </summary>
        private ObservableCollection<ItemChecked> _stations = new ObservableCollection<ItemChecked>();
        public ObservableCollection<ItemChecked> Stations
        {
            get { return _stations; }
            set { SetProperty(ref _stations, value); }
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
        /// 原配置
        /// </summary>
        private Dict _technologyConfig = new Dict();
        public Dict TechnologyConfig
        {
            get { return _technologyConfig; }
            set { SetProperty(ref _technologyConfig, value); }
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
                try
                {
                    if (TechnologyConfig is null)
                    {
                        TechnologyConfig = new Dict { Key = MainConfig.DICT_DEFAULTTECHNOLOGYCONFIG };
                    }
                    var newStations = Stations.Clone<ObservableCollection<ItemChecked>>();
                    for (int i = 0; i < newStations.Count; i++)
                    {
                        if (!(newStations[i] is ItemChecked item) || string.IsNullOrWhiteSpace(item.Value)) continue;
                        //SelectedIndex转Id存储
                        var tf = TechnologyFiles.FirstOrDefault(m => m.Key == Convert.ToInt64(item.Value));
                        if (tf is null) continue;
                        item.Value = tf.Key.ToString();
                        item.Value2 = tf.Value2;
                    }
                    TechnologyConfig.Value = newStations.ToJson();
                    if (TechnologyConfig.Id > 0)
                    {
                        await SqlSugarHelper.Instance.Updateable(TechnologyConfig).ExecuteCommandAsync();
                    }
                    else
                    {
                        TechnologyConfig.Id = await SqlSugarHelper.Instance.Insertable(TechnologyConfig).ExecuteReturnIdentityAsync();
                    }
                    RequestClose?.Invoke(new DialogResult(ButtonResult.OK));
                }
                catch
                {
                    dialogService.Alert("保存默认步骤方案失败");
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
            if (parameters.GetValue<ObservableCollection<Axis>>("axises") is ObservableCollection<Axis> axises)
            {
                Stations = new ObservableCollection<ItemChecked>(axises.Select(m => new ItemChecked { Key = m.Id, Value2 = m.Name }));
            }
            if (parameters.GetValue<ObservableCollection<ItemChecked>>("tfs") is ObservableCollection<ItemChecked> technologyFiles)
            {
                TechnologyFiles = technologyFiles;
            }
            TechnologyConfig = SqlSugarHelper.Instance.Queryable<Dict>().First(m => m.Key == MainConfig.DICT_DEFAULTTECHNOLOGYCONFIG);
            if (TechnologyConfig is null || string.IsNullOrWhiteSpace(TechnologyConfig.Value)) return;
            var config = TechnologyConfig.Value.ToObject<ObservableCollection<ItemChecked>>();
            //默认选中
            for (int i = 0; i < Stations.Count; i++)
            {
                if (!(Stations[i] is ItemChecked item1)) continue;
                if (!(config.FirstOrDefault(m => m.Key == item1.Key) is ItemChecked item2)) continue;
                if (!(TechnologyFiles.FirstOrDefault(m => m.Key == Convert.ToInt64(item2.Value) && m.Value2.ToStringEx() == item2.Value2.ToStringEx()) is ItemChecked item3)) continue;
                item1.Value = item3.Key.ToString();
            }
        }
    }
}
