using DynamicMaster.Dtos;
using Prism.Commands;
using Prism.Mvvm;
using Prism.Services.Dialogs;
using System;
using System.Windows;

namespace DynamicMaster.ViewModels.Dialogs
{
    /// <summary>
    /// 提示
    /// </summary>
    public class HintViewModel : BindableBase, IDialogAware
    {
        /// <summary>
        /// 标题
        /// </summary>
        public string Title => "提示";

        /// <summary>
        /// 提示
        /// </summary>
        private Hint _hint = new Hint();
        public Hint Hint
        {
            get { return _hint; }
            set { SetProperty(ref _hint, value); }
        }

        /// <summary>
        /// 关闭
        /// </summary>
        public DelegateCommand<RoutedEventArgs> CloseCommand { get; private set; }

        public HintViewModel()
        {
            //关闭
            CloseCommand = new DelegateCommand<RoutedEventArgs>((RoutedEventArgs e) =>
            {
                RequestClose?.Invoke(new DialogResult(ButtonResult.No));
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
            if (parameters.GetValue<Hint>("hint") is Hint hint)
            {
                Hint = hint;
            }
        }
    }
}
