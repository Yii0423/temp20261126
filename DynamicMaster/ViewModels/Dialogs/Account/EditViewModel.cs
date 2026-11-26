using DynamicMaster.Common.Helper;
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

namespace DynamicMaster.ViewModels.Dialogs.Account
{
    /// <summary>
    /// 编辑账户
    /// </summary>
    public class EditViewModel : BindableBase, IDialogAware
    {
        private string newPwd, repeatNewPwd;

        /// <summary>
        /// 标题
        /// </summary>
        private string _title = "新增账户";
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
        /// 角色集合
        /// </summary>
        private ObservableCollection<KeyValuePair<int, string>> _roles = new ObservableCollection<KeyValuePair<int, string>>();
        public ObservableCollection<KeyValuePair<int, string>> Roles
        {
            get { return _roles; }
            set { SetProperty(ref _roles, value); }
        }
        /// <summary>
        /// 角色选中项
        /// </summary>
        private KeyValuePair<int, string> _selectedRole;
        public KeyValuePair<int, string> SelectedRole
        {
            get { return _selectedRole; }
            set { SetProperty(ref _selectedRole, value); }
        }

        /// <summary>
        /// 是否能编辑角色
        /// </summary>
        private bool _canEditRole;
        public bool CanEditRole
        {
            get { return _canEditRole; }
            set { SetProperty(ref _canEditRole, value); }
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
        /// 保存
        /// </summary>
        public DelegateCommand SaveCommand { get; private set; }
        /// <summary>
        /// 新密码变更
        /// </summary>
        public DelegateCommand<RoutedEventArgs> PasswordChangedCommand { get; private set; }
        /// <summary>
        /// 重复新密码变更
        /// </summary>
        public DelegateCommand<RoutedEventArgs> PasswordChanged2Command { get; private set; }

        public EditViewModel(IDialogService dialogService)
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
                if (string.IsNullOrWhiteSpace(Account.Name))
                {
                    dialogService.Alert("请输入账户名");
                    return;
                }
                if (string.IsNullOrWhiteSpace(newPwd))
                {
                    dialogService.Alert("请输入新密码");
                    return;
                }
                if (newPwd != repeatNewPwd)
                {
                    dialogService.Alert("两次输入新密码不一致");
                    return;
                }
                if (await SqlSugarHelper.Instance.Queryable<Models.Account>().WhereIF(Title == "编辑账户", m => m.Id != Account.Id).AnyAsync(m => m.Name == Account.Name.Trim()))
                {
                    dialogService.Alert("该账户名已存在");
                    return;
                }
                Account.Level = SelectedRole.Key;
                Account.Password = newPwd.ToMd5();
                RequestClose?.Invoke(new DialogResult(ButtonResult.OK, new DialogParameters { { "account", Account } }));
            });
            //新密码变更
            PasswordChangedCommand = new DelegateCommand<RoutedEventArgs>((RoutedEventArgs e) =>
            {
                if (!(e.Source is PasswordBox passwordBox)) return;
                newPwd = passwordBox.Password;
            });
            //重复新密码变更
            PasswordChanged2Command = new DelegateCommand<RoutedEventArgs>((RoutedEventArgs e) =>
            {
                if (!(e.Source is PasswordBox passwordBox)) return;
                repeatNewPwd = passwordBox.Password;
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
            if (!(parameters.GetValue<Models.Account>("curAccount") is Models.Account curAccount)) return;
            if (curAccount.Level >= 0)
            {
                Roles.Add(new KeyValuePair<int, string>(0, "操作工"));
                SelectedRole = new KeyValuePair<int, string>(0, "操作工");
            }
            if (curAccount.Level >= 3)
            {
                Roles.Add(new KeyValuePair<int, string>(3, "技术员"));
            }
            if (curAccount.Level >= 5)
            {
                Roles.Add(new KeyValuePair<int, string>(5, "厂家客服"));
            }
            if (curAccount.Level >= 99)
            {
                Roles.Add(new KeyValuePair<int, string>(99, "超级管理员"));
            }
            /*
             1.修改本人账户时不能改账户类型
             2.新增或编辑非本人账户时，只能改为比自己低的账户类型
             */
            if (parameters.GetValue<Models.Account>("account") is Models.Account account)
            {
                Account = account;
                SelectedRole = Roles.FirstOrDefault(m => m.Key == account.Level);
                Title = "编辑账户";
                if (account.Id == curAccount.Id)
                {
                    //本人账户

                }
                else
                {
                    //非本人账户
                    Roles.Remove(Roles.Last());
                    //自己不能修改自己的角色
                    CanEditRole = true;
                }
            }
            else
            {
                Roles.Remove(Roles.Last());
                CanEditRole = true;
            }
            //TODO 此处逻辑需优化，很混乱
        }
    }
}
