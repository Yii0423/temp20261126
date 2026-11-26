using DynamicMaster.Common.Helper;
using DynamicMaster.Dtos;
using DynamicMaster.Models;
using PressFittingMaster.Dtos;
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

namespace DynamicMaster.ViewModels.Dialogs
{
    /// <summary>
    /// 状态栏配置
    /// </summary>
    public class StateSettingViewModel : BindableBase, IDialogAware
    {
        /// <summary>
        /// 状态栏配置项
        /// </summary>
        private Dict _statusConfig;

        /// <summary>
        /// 标题
        /// </summary>
        private string _title = "状态栏配置";
        public string Title
        {
            get { return _title; }
            set { SetProperty(ref _title, value); }
        }

        /// <summary>
        /// 状态栏
        /// </summary>
        private ObservableCollection<IndicationValue> _indicationValues = new ObservableCollection<IndicationValue>();
        public ObservableCollection<IndicationValue> IndicationValues
        {
            get { return _indicationValues; }
            set { SetProperty(ref _indicationValues, value); }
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
        /// 保存
        /// </summary>
        public DelegateCommand SaveCommand { get; private set; }
        /// <summary>
        /// 切换选中
        /// </summary>
        public DelegateCommand<MouseButtonEventArgs> ChangeCheckedCommand { get; private set; }

        #endregion

        public StateSettingViewModel(IEventAggregator eventAggregator, IDialogService dialogService)
        {
            //关闭
            CloseCommand = new DelegateCommand<RoutedEventArgs>((RoutedEventArgs e) =>
            {
                RequestClose?.Invoke(new DialogResult(ButtonResult.Cancel));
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
            //保存
            SaveCommand = new DelegateCommand(async () =>
            {
                if (IndicationValues.All(m => !m.IsChecked1 && !m.IsChecked2 && !m.IsChecked3))
                {
                    dialogService.Alert("请至少配置1个状态栏窗口");
                    return;
                }
                int result;
                if (_statusConfig is null)
                {
                    _statusConfig = new Dict { Key = MainConfig.DICT_STATESETTINGCONFIG };
                }
                _statusConfig.Value = IndicationValues.ToJson();
                if (_statusConfig.Id > 0)
                {
                    result = await SqlSugarHelper.Instance.Updateable(_statusConfig).ExecuteCommandAsync();
                }
                else
                {
                    result = await SqlSugarHelper.Instance.Insertable(_statusConfig).ExecuteReturnIdentityAsync();
                }
                if (result == 0)
                {
                    string err = "状态栏配置保存失败";
                    eventAggregator.GetEvent<EventAggregatorHelper.GlobalHintEvent>().Publish(new Hint(err));
                    return;
                }
                RequestClose?.Invoke(new DialogResult(ButtonResult.OK));
            });
            //切换选中
            ChangeCheckedCommand = new DelegateCommand<MouseButtonEventArgs>(e =>
            {
                if (!(e.Source is Border border) || !(border.FindChildrenByVisualTree<CheckBox>().FirstOrDefault() is CheckBox checkbox)) return;
                checkbox.IsChecked = !checkbox.IsChecked;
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
            if (parameters.GetValue<ObservableCollection<IndicationValue>>("indicatingValues") is ObservableCollection<IndicationValue> indicatingValues)
            {
                IndicationValues = indicatingValues;
            }
            //查询配置
            var dict = SqlSugarHelper.Instance.Queryable<Dict>().First(m => m.Key == MainConfig.DICT_STATESETTINGCONFIG);
            if (!(dict is null) && !string.IsNullOrWhiteSpace(dict.Value))
            {
                _statusConfig = dict;
                var ivs = dict.Value.ToObject<ObservableCollection<IndicationValue>>();
                for (int i = 0; i < ivs.Count; i++)
                {
                    if (!(ivs[i] is IndicationValue iv)) continue;
                    if (!(IndicationValues.FirstOrDefault(m => m.Id == iv.Id) is IndicationValue iv2)) continue;
                    iv2.IsChecked = iv.IsChecked;
                    iv2.IsChecked1 = iv.IsChecked1;
                    iv2.IsChecked2 = iv.IsChecked2;
                    iv2.IsChecked3 = iv.IsChecked3;
                    iv2.Sort = iv.Sort;
                    iv2.Digits = iv.Digits;
                }
                //赋值后重新排序
                IndicationValues =  new ObservableCollection<IndicationValue>(IndicationValues.OrderBy(m => m.Sort));
            }
        }
    }
}
