using DynamicMaster.Common.Helper;
using Prism.Commands;
using Prism.Mvvm;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace DynamicMaster.ViewModels.Dialogs
{
    /// <summary>
    /// 账户管理
    /// 1.高等级权限账户可以增加低等级权限账户。
    /// 2.厂家客服及以上等级账户可使用OEM设置。
    /// 3.操作工不可使用相关设置功能。
    /// </summary>
    public class AccountManageViewModel : BindableBase, IDialogAware
    {
        /// <summary>
        /// 标题
        /// </summary>
        private string _title = "账户管理";
        public string Title
        {
            get { return _title; }
            set { SetProperty(ref _title, value); }
        }

        /// <summary>
        /// 是否可以新增账户
        /// </summary>
        private Visibility _canAddAccount;
        public Visibility CanAddAccount
        {
            get { return _canAddAccount; }
            set { SetProperty(ref _canAddAccount, value); }
        }

        /// <summary>
        /// 账户
        /// </summary>
        private ObservableCollection<Models.Account> _accounts = new ObservableCollection<Models.Account>();
        public ObservableCollection<Models.Account> Accounts
        {
            get { return _accounts; }
            set { SetProperty(ref _accounts, value); }
        }

        /// <summary>
        /// 当前登录账户
        /// </summary>
        private Models.Account _curAccount = new Models.Account();
        public Models.Account CurAccount
        {
            get { return _curAccount; }
            set { SetProperty(ref _curAccount, value); }
        }

        /// <summary>
        /// 窗体加载
        /// </summary>
        public DelegateCommand LoadedCommand { get; private set; }
        /// <summary>
        /// 关闭
        /// </summary>
        public DelegateCommand<RoutedEventArgs> CloseCommand { get; private set; }
        /// <summary>
        /// 窗体拖动
        /// </summary>
        public DelegateCommand<MouseButtonEventArgs> DragMoveCommand { get; private set; }
        /// <summary>
        /// 新增账户
        /// </summary>
        public DelegateCommand AddCommand { get; private set; }
        /// <summary>
        /// 编辑账户
        /// </summary>
        public DelegateCommand<Models.Account> EditCommand { get; private set; }
        /// <summary>
        /// 删除账户
        /// </summary>
        public DelegateCommand<int?> DeleteCommand { get; private set; }
        /// <summary>
        /// 切换当前账户
        /// </summary>
        public DelegateCommand ChangeCommand { get; private set; }

        public AccountManageViewModel(IDialogService dialogService)
        {
            //加载账户
            async Task RefreshAccountAsync()
            {
                var where = SqlSugarHelper.Instance.Queryable<Models.Account>().Where(m => m.Level < CurAccount.Level || m.Id == CurAccount.Id);
                Accounts = new ObservableCollection<Models.Account>(await where.ToListAsync());
            }
            //窗体加载
            LoadedCommand = new DelegateCommand(async () =>
            {
                await RefreshAccountAsync();
            });
            //关闭
            CloseCommand = new DelegateCommand<RoutedEventArgs>((RoutedEventArgs e) =>
            {
                RequestClose?.Invoke(new DialogResult(ButtonResult.No, new DialogParameters { { "account", CurAccount } }));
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
            //新增账户
            AddCommand= new DelegateCommand(() =>
            {
                dialogService.ShowDialog("EditAccount", new DialogParameters { { "curAccount", CurAccount } }, async callback =>
                {
                    if (callback.Result == ButtonResult.OK)
                    {
                        if (callback.Parameters.GetValue<Models.Account>("account") is Models.Account account)
                        {
                            //编辑
                            if (await SqlSugarHelper.Instance.Insertable(account).ExecuteCommandAsync() > 0)
                            {
                                //加载账户
                                await RefreshAccountAsync();
                            }
                            else
                            {
                                dialogService.Alert("新增账户失败");
                            }
                        }
                    }
                });
            });
            //编辑账户
            EditCommand= new DelegateCommand<Models.Account>((Models.Account account) =>
            {
                var account2 = account.Clone<Models.Account>();
                dialogService.ShowDialog("EditAccount", new DialogParameters { { "account", account2 }, { "curAccount", CurAccount } }, async callback =>
                {
                    if (callback.Result == ButtonResult.OK)
                    {
                        if (callback.Parameters.GetValue<Models.Account>("account") is Models.Account account3)
                        {
                            //编辑
                            if (await SqlSugarHelper.Instance.Updateable(account3).ExecuteCommandAsync() > 0)
                            {
                                //加载账户
                                await RefreshAccountAsync();
                            }
                            else
                            {
                                dialogService.Alert("编辑账户失败");
                            }
                        }
                    }
                });
            });
            //删除账户
            DeleteCommand= new DelegateCommand<int?>((int? id) =>
            {
                dialogService.Alert("是否删除该账户？", "删除前确认", false, async () =>
                {
                    //删除
                    if (await SqlSugarHelper.Instance.Deleteable<Models.Account>().Where(m => m.Id == id).ExecuteCommandAsync() > 0)
                    {
                        //加载账户
                        await RefreshAccountAsync();
                    }
                    else
                    {
                        dialogService.Alert("删除账户失败");
                    }
                });
            });
            //切换当前账户
            ChangeCommand= new DelegateCommand(() =>
            {
                dialogService.ShowDialog("Login", new DialogParameters { { "account", CurAccount.Clone<Models.Account>() } }, async callback =>
                {
                    if (callback.Result == ButtonResult.OK)
                    {
                        if (callback.Parameters.GetValue<Models.Account>("account") is Models.Account account)
                        {
                            CurAccount = account;
                            CanAddAccount = CurAccount.Level > 0 ? Visibility.Visible : Visibility.Collapsed;
                            //加载账户
                            await RefreshAccountAsync();
                        }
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
            if (parameters.GetValue<Models.Account>("account") is Models.Account account)
            {
                CurAccount = account;
                CanAddAccount = CurAccount.Level > 0 ? Visibility.Visible : Visibility.Collapsed;
            }
        }
    }
}
