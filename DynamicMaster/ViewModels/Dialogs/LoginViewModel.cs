using DynamicMaster.Common.Helper;
using DynamicMaster.Models;
using Prism.Commands;
using Prism.Mvvm;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace DynamicMaster.ViewModels.Dialogs
{
    /// <summary>
    /// 登录
    /// </summary>
    public class LoginViewModel : BindableBase, IDialogAware
    {
        /// <summary>
        /// 标题
        /// </summary>
        private string _title = "登录";
        public string Title
        {
            get { return _title; }
            set { SetProperty(ref _title, value); }
        }

        /// <summary>
        /// 账户
        /// </summary>
        private Models.Account _account = new Models.Account();
        public Models.Account Account
        {
            get { return _account; }
            set { SetProperty(ref _account, value); }
        }

        /// <summary>
        /// 账户集合
        /// </summary>
        private Dictionary<int, string> _accounts = new Dictionary<int, string>();
        public Dictionary<int, string> Accounts
        {
            get { return _accounts; }
            set { SetProperty(ref _accounts, value); }
        }
        /// <summary>
        /// 账户选中项
        /// </summary>
        private KeyValuePair<int, string> _selectedAccount;
        public KeyValuePair<int, string> SelectedAccount
        {
            get { return _selectedAccount; }
            set { SetProperty(ref _selectedAccount, value); }
        }

        private string password;
        private Dict _lastAccountConfig;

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
        public DelegateCommand<RoutedEventArgs> LoadedCommand { get; private set; }
        /// <summary>
        /// 登录
        /// </summary>
        public DelegateCommand LoginCommand { get; private set; }
        /// <summary>
        /// 退出
        /// </summary>
        public DelegateCommand ExitCommand { get; private set; }
        /// <summary>
        /// 密码变更
        /// </summary>
        public DelegateCommand<RoutedEventArgs> PasswordChangedCommand { get; private set; }

        public LoginViewModel(IDialogService dialogService)
        {
            //加载账户
            async Task RefreshAccountsAsync()
            {
                var datas = await SqlSugarHelper.Instance.Queryable<Models.Account>().Where(m => !m.IsDel).OrderBy(m => m.Level).ToListAsync();
                Accounts = datas.ToDictionary(m => m.Id, n => n.Name);
            }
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
            LoadedCommand = new DelegateCommand<RoutedEventArgs>(async (RoutedEventArgs e) =>
            {
                //加载账户
                await RefreshAccountsAsync();

                _lastAccountConfig = await SqlSugarHelper.Instance.Queryable<Dict>().FirstAsync(m => m.Key == "LastLoginAccount");
                if (_lastAccountConfig is null) return;
                Account.Name = _lastAccountConfig.Value;
                if (Accounts.ContainsValue(Account.Name))
                {
                    SelectedAccount = Accounts.FirstOrDefault(m => m.Value == Account.Name);
                }
            });
            //登录
            LoginCommand = new DelegateCommand(async () =>
            {
                if (string.IsNullOrWhiteSpace(SelectedAccount.Value))
                {
                    dialogService.Alert("请输入账户");
                    return;
                }
                //记住账户
                if (_lastAccountConfig is null)
                {
                    _lastAccountConfig = new Dict { Key = "LastLoginAccount" };
                }
                _lastAccountConfig.Value = SelectedAccount.Value.Trim();
                if (_lastAccountConfig.Id > 0)
                {
                    await SqlSugarHelper.Instance.Updateable(_lastAccountConfig).ExecuteCommandAsync();
                }
                else
                {
                    _lastAccountConfig.Id = await SqlSugarHelper.Instance.Insertable(_lastAccountConfig).ExecuteReturnIdentityAsync();
                }
                if (string.IsNullOrWhiteSpace(password))
                {
                    dialogService.Alert("请输入密码");
                    return;
                }
                //校验账户密码
                var account = await SqlSugarHelper.Instance.Queryable<Models.Account>().FirstAsync(m => m.Name == SelectedAccount.Value);
                if (account is null || account.Password != password.ToMd5())
                {
                    dialogService.Alert("账户密码不匹配");
                    return;
                }
                //记录日志
                await MainWindowViewModel.AddDealLog(DealLogType.登录, oldContent: account.ToJson());
                RequestClose?.Invoke(new DialogResult(ButtonResult.OK, new DialogParameters { { "account", account } }));
            });
            //退出
            ExitCommand = new DelegateCommand(() =>
            {
                RequestClose?.Invoke(new DialogResult(ButtonResult.No));
            });
            //密码变更
            PasswordChangedCommand = new DelegateCommand<RoutedEventArgs>((RoutedEventArgs e) =>
            {
                if (!(e.Source is PasswordBox passwordBox)) return;
                password = passwordBox.Password;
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
                Account = account;
                Title = "切换账户";
            }
        }
    }
}
