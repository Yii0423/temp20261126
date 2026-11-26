using DynamicMaster.Common.Helper;
using DynamicMaster.Dtos;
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

namespace DynamicMaster.ViewModels.Dialogs.Plot
{
    /// <summary>
    /// 新增曲线
    /// </summary>
    public class EditCurveSettingViewModel : BindableBase, IDialogAware
    {
        private ObservableCollection<Channel> _channels;

        /// <summary>
        /// 标题
        /// </summary>
        private string _title = "新增曲线";
        public string Title
        {
            get { return _title; }
            set { SetProperty(ref _title, value); }
        }

        /// <summary>
        /// 曲线设置
        /// </summary>
        private CurveSetting _curveSetting = new CurveSetting();
        public CurveSetting CurveSetting
        {
            get { return _curveSetting; }
            set { SetProperty(ref _curveSetting, value); }
        }

        #region 下拉选项

        /// <summary>
        /// x轴集合
        /// </summary>
        private Dictionary<long, string> _axisesX = new Dictionary<long, string> { { 0, "时间" } };
        public Dictionary<long, string> AxisesX
        {
            get { return _axisesX; }
            set { SetProperty(ref _axisesX, value); }
        }
        /// <summary>
        /// x轴集合选中项
        /// </summary>
        private KeyValuePair<long, string> _selectedAxisX = new KeyValuePair<long, string>();
        public KeyValuePair<long, string> SelectedAxisX
        {
            get { return _selectedAxisX; }
            set
            {
                SetProperty(ref _selectedAxisX, value);
                if (_channels is null) return;
                //选中轴时加载对应的通道
                ChannelsX = _channels.Where(m => m.AxisId == value.Key).ToDictionary(m => m.Index, n => n.Name);
                if (ChannelsX.Any())
                {
                    SelectedChannelX = ChannelsX.First();
                }
            }
        }

        /// <summary>
        /// x通道集合
        /// </summary>
        private Dictionary<int, string> _channelsX = new Dictionary<int, string>();
        public Dictionary<int, string> ChannelsX
        {
            get { return _channelsX; }
            set { SetProperty(ref _channelsX, value); }
        }
        /// <summary>
        /// x通道集合选中项
        /// </summary>
        private KeyValuePair<int, string> _selectedChannelX = new KeyValuePair<int, string>();
        public KeyValuePair<int, string> SelectedChannelX
        {
            get { return _selectedChannelX; }
            set { SetProperty(ref _selectedChannelX, value); }
        }

        /// <summary>
        /// y轴集合
        /// </summary>
        private Dictionary<long, string> _axisesY = new Dictionary<long, string>();
        public Dictionary<long, string> AxisesY
        {
            get { return _axisesY; }
            set { SetProperty(ref _axisesY, value); }
        }
        /// <summary>
        /// y轴集合选中项
        /// </summary>
        private KeyValuePair<long, string> _selectedAxisY = new KeyValuePair<long, string>();
        public KeyValuePair<long, string> SelectedAxisY
        {
            get { return _selectedAxisY; }
            set
            {
                SetProperty(ref _selectedAxisY, value);
                if (_channels is null) return;
                //选中轴时加载对应的通道
                ChannelsY = _channels.Where(m => m.AxisId == value.Key).ToDictionary(m => m.Index, n => n.Name);
                if (ChannelsY.Any())
                {
                    SelectedChannelY = ChannelsY.First();
                }
            }
        }

        /// <summary>
        /// y通道集合
        /// </summary>
        private Dictionary<int, string> _channelsY = new Dictionary<int, string>();
        public Dictionary<int, string> ChannelsY
        {
            get { return _channelsY; }
            set { SetProperty(ref _channelsY, value); }
        }
        /// <summary>
        /// y通道集合选中项
        /// </summary>
        private KeyValuePair<int, string> _selectedChannelY = new KeyValuePair<int, string>();
        public KeyValuePair<int, string> SelectedChannelY
        {
            get { return _selectedChannelY; }
            set { SetProperty(ref _selectedChannelY, value); }
        }

        #endregion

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

        public EditCurveSettingViewModel()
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
            SaveCommand = new DelegateCommand(() =>
            {
                CurveSetting.Axis1Id = SelectedAxisX.Key;
                CurveSetting.Axis1Name = SelectedAxisX.Value;
                CurveSetting.Channel1Index = SelectedChannelX.Key;
                CurveSetting.Channel1Name = SelectedChannelX.Value;
                CurveSetting.Axis2Id = SelectedAxisY.Key;
                CurveSetting.Axis2Name = SelectedAxisY.Value;
                CurveSetting.Channel2Index = SelectedChannelY.Key;
                CurveSetting.Channel2Name = SelectedChannelY.Value;
                RequestClose?.Invoke(new DialogResult(ButtonResult.OK, new DialogParameters { { "curveSetting", CurveSetting.Clone<CurveSetting>() } }));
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
                foreach (var item in axises.ToDictionary(m => m.Id, n => n.Name))
                {
                    AxisesX.Add(item.Key, item.Value);
                }
                if (AxisesX.Any())
                {
                    SelectedAxisX = AxisesX.First();
                }
                AxisesY = axises.ToDictionary(m => m.Id, n => n.Name);
                if (AxisesY.Any())
                {
                    SelectedAxisY = AxisesY.First();
                }
            }
        }
    }
}
