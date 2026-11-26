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
    /// 示值窗配置
    /// </summary>
    public class IndicatingValueSettingViewModel : BindableBase, IDialogAware
    {
        /// <summary>
        /// 示值窗配置项
        /// </summary>
        private Dict _indicationValuesConfig;

        /// <summary>
        /// 标题
        /// </summary>
        private string _title = "示值窗配置";
        public string Title
        {
            get { return _title; }
            set { SetProperty(ref _title, value); }
        }

        /// <summary>
        /// 示值窗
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
        /// 增加精度
        /// </summary>
        public DelegateCommand<long?> IncreaseCommand { get; private set; }
        /// <summary>
        /// 减少精度
        /// </summary>
        public DelegateCommand<long?> ReduceCommand { get; private set; }
        /// <summary>
        /// 上移
        /// </summary>
        public DelegateCommand<long?> UpCommand { get; private set; }
        /// <summary>
        /// 下移
        /// </summary>
        public DelegateCommand<long?> DownCommand { get; private set; }

        #endregion

        public IndicatingValueSettingViewModel(IEventAggregator eventAggregator, IDialogService dialogService)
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
            //保存
            SaveCommand = new DelegateCommand(async () =>
            {
                if (!IndicationValues.Any(m => m.IsChecked))
                {
                    dialogService.Alert("请至少配置1个示值窗");
                    return;
                }
                int result;
                if (_indicationValuesConfig is null)
                {
                    _indicationValuesConfig = new Dict { Key = MainConfig.DICT_INDICATIONVALUECONFIG };
                }
                _indicationValuesConfig.Value = IndicationValues.ToJson();
                if (_indicationValuesConfig.Id > 0)
                {
                    result = await SqlSugarHelper.Instance.Updateable(_indicationValuesConfig).ExecuteCommandAsync();
                }
                else
                {
                    result = await SqlSugarHelper.Instance.Insertable(_indicationValuesConfig).ExecuteReturnIdentityAsync();
                }
                if (result == 0)
                {
                    string err = "示值窗配置保存失败";
                    eventAggregator.GetEvent<EventAggregatorHelper.GlobalHintEvent>().Publish(new Hint(err));
                    return;
                }
                RequestClose?.Invoke(new DialogResult(ButtonResult.OK));
            });
            //增加精度
            IncreaseCommand = new DelegateCommand<long?>((long? id) =>
            {
                var indicationValue = IndicationValues.FirstOrDefault(m => m.Id == id);
                if (indicationValue is null || indicationValue.Digits >= 5) return;
                indicationValue.Digits += 1;
            });
            //减少精度
            ReduceCommand = new DelegateCommand<long?>((long? id) =>
            {
                var indicationValue = IndicationValues.FirstOrDefault(m => m.Id == id);
                if (indicationValue is null || indicationValue.Digits <= 0) return;
                indicationValue.Digits -= 1;
            });
            //上移
            UpCommand = new DelegateCommand<long?>((long? id) =>
            {
                var indicationValue = IndicationValues.FirstOrDefault(m => m.Id == id);
                if (indicationValue is null || indicationValue.Sort <= 0) return;
                //获取前一个示值的排序
                var before = IndicationValues.OrderByDescending(m => m.Sort).FirstOrDefault(m => m.Sort < indicationValue.Sort);
                if (before is null) return;
                //交换排序
                indicationValue.Sort -= 1;
                before.Sort += 1;
                //刷新集合
                IndicationValues = new ObservableCollection<IndicationValue>(IndicationValues.OrderBy(m => m.Sort));
            });
            //下降
            DownCommand = new DelegateCommand<long?>((long? id) =>
            {
                var indicationValue = IndicationValues.FirstOrDefault(m => m.Id == id);
                if (indicationValue is null || indicationValue.Sort >= IndicationValues.Count) return;
                //获取前一个示值的排序
                var behind = IndicationValues.OrderBy(m => m.Sort).FirstOrDefault(m => m.Sort > indicationValue.Sort);
                if (behind is null) return;
                //交换排序
                indicationValue.Sort += 1;
                behind.Sort -= 1;
                //刷新集合
                IndicationValues = new ObservableCollection<IndicationValue>(IndicationValues.OrderBy(m => m.Sort));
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
            var dict = SqlSugarHelper.Instance.Queryable<Dict>().First(m => m.Key == MainConfig.DICT_INDICATIONVALUECONFIG);
            if (!(dict is null) && !string.IsNullOrWhiteSpace(dict.Value))
            {
                _indicationValuesConfig = dict;
                var ivs = dict.Value.ToObject<ObservableCollection<IndicationValue>>();
                for (int i = 0; i < ivs.Count; i++)
                {
                    if (!(ivs[i] is IndicationValue iv)) continue;
                    if (!(IndicationValues.FirstOrDefault(m => m.Id == iv.Id) is IndicationValue iv2)) continue;
                    iv2.IsChecked = iv.IsChecked;
                    iv2.Sort = iv.Sort;
                    iv2.Digits = iv.Digits;
                }
                //赋值后重新排序
                IndicationValues =  new ObservableCollection<IndicationValue>(IndicationValues.OrderBy(m => m.Sort));
            }
        }
    }
}
