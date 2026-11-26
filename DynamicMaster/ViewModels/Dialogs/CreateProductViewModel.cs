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

namespace DynamicMaster.ViewModels.Dialogs
{
    /// <summary>
    /// 创建试验/生产
    /// </summary>
    public class CreateProductViewModel : BindableBase, IDialogAware
    {
        /// <summary>
        /// 标题
        /// </summary>
        private string _title = "创建试验";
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

        /// <summary>
        /// 试验/生产数据
        /// </summary>
        private ProductData _productData = new ProductData();
        public ProductData ProductData
        {
            get { return _productData; }
            set { SetProperty(ref _productData, value); }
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
        /// 保存并开始
        /// </summary>
        public DelegateCommand SaveCommand { get; private set; }

        public CreateProductViewModel(IDialogService dialogService)
        {
            //窗体加载
            LoadedCommand = new DelegateCommand<RoutedEventArgs>((RoutedEventArgs e) =>
            {
                if (!(e.Source is Page page)) return;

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
            //保存并开始
            SaveCommand = new DelegateCommand(() =>
            {
                if (string.IsNullOrWhiteSpace(ProductData.Name) || string.IsNullOrWhiteSpace(ProductData.Number))
                {
                    dialogService.Alert("请先完善试验信息！");
                    return;
                }
                if (!Axises.Any(m => m.IsChecked))
                {
                    dialogService.Alert("请选择至少一个启动轴！");
                    return;
                }
                RequestClose?.Invoke(new DialogResult(ButtonResult.OK, new DialogParameters {
                    { "productData", ProductData },
                    { "axises", Axises },
                }));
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
                Axises = axises;
            }
        }
    }
}
