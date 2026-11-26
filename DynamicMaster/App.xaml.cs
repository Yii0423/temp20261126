using DryIoc;
using DynamicMaster.Common.Helper;
using DynamicMaster.Models;
using DynamicMaster.Steps;
using DynamicMaster.Views;
using Prism.DryIoc;
using Prism.Ioc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace DynamicMaster
{
    /// <summary>
    /// App.xaml 的交互逻辑
    /// </summary>
    public partial class App : PrismApplication
    {
        #region 全局异常捕获

        protected override void OnInitialized()
        {
            base.OnInitialized();
            //在异常由应用程序引发但未进行处理时发生。UI线程
            //无法捕获多线程异常
            DispatcherUnhandledException += (object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e) =>
            {
                e.Handled = true;
                Log4NetHelper.Error($"[全局异常捕获:DispatcherUnhandledException]{e.Exception.Message},{e.Exception.ToJson()}");
            };
            //专门捕获所有线程中的异常
            AppDomain.CurrentDomain.UnhandledException += (object sender, UnhandledExceptionEventArgs e) =>
            {
                var exception = e.ExceptionObject as Exception;
                Log4NetHelper.Error($"[全局异常捕获:UnhandledException]{exception.Message},{exception.ToJson()}");
            };
            //专门捕获Task异常
            TaskScheduler.UnobservedTaskException += (object sender, UnobservedTaskExceptionEventArgs e) =>
            {
                Log4NetHelper.Error($"[全局异常捕获:UnobservedTaskException]{e.Exception.Message},{e.Exception.ToJson()}");
                e.SetObserved();
            };
        }

        #endregion

        protected override void OnStartup(StartupEventArgs e)
        {
            //解决数据绑定的文本框无法输入小数点的问题
            FrameworkCompatibilityPreferences.KeepTextBoxDisplaySynchronizedWithTextProperty = false;

            #region 虚拟键盘

            //1.单击弹出
            EventManager.RegisterClassHandler(typeof(TextBox), UIElement.MouseLeftButtonDownEvent, (RoutedEventHandler)async delegate (object s, RoutedEventArgs ee)
            {
                if (!(s is TextBox textBox) || !textBox.IsEnabled || textBox.IsReadOnly || textBox.Visibility != Visibility.Visible) return;
                await Task.Delay(100);
                textBox.KbGotFocus();
            }, handledEventsToo: true);
            EventManager.RegisterClassHandler(typeof(PasswordBox), UIElement.MouseLeftButtonDownEvent, (RoutedEventHandler)async delegate (object s, RoutedEventArgs ee)
            {
                if (!(s is PasswordBox passwordBox) || !passwordBox.IsEnabled || passwordBox.Visibility != Visibility.Visible) return;
                await Task.Delay(100);
                passwordBox.KbGotFocus();
            }, handledEventsToo: true);
            //2.失去焦点则关闭
            EventManager.RegisterClassHandler(typeof(TextBox), UIElement.LostFocusEvent, (RoutedEventHandler)delegate (object s, RoutedEventArgs ee)
            {
                if (!(s is TextBox textBox)) return;
                textBox.KbLostFocus();
            }, handledEventsToo: true);
            EventManager.RegisterClassHandler(typeof(PasswordBox), UIElement.LostFocusEvent, (RoutedEventHandler)delegate (object s, RoutedEventArgs ee)
            {
                if (!(s is PasswordBox passwordBox)) return;
                passwordBox.KbLostFocus();
            }, handledEventsToo: true);

            #endregion

            base.OnStartup(e);
        }

        protected override Window CreateShell()
        {
            //创建表
            SqlSugarHelper.CreateTable(types: typeof(Dict));
            SqlSugarHelper.CreateTable(types: typeof(Technology));
            SqlSugarHelper.CreateTable(types: typeof(Account));
            SqlSugarHelper.CreateTable(types: typeof(ProductData));
            SqlSugarHelper.CreateTable(types: typeof(ProductDataGather));
            SqlSugarHelper.CreateTable(types: typeof(ErrorLog));
            SqlSugarHelper.CreateTable(types: typeof(DealLog));
            SqlSugarHelper.CreateTable(types: typeof(Step));

            #region 新增初始数据
            if (!SqlSugarHelper.Instance.Queryable<Account>().Any())
            {
                //默认账号
                SqlSugarHelper.Instance.Insertable(new List<Account>
                {
                    new Account { Name = "操作工", Password = "123".ToMd5(), Level = 0 },
                    new Account { Name = "技术员", Password = "88888888".ToMd5(), Level = 3 },
                    new Account { Name = "厂家客服", Password = "cjkf".ToMd5(), Level = 5 },
                }).ExecuteCommand();
            }
            if (!SqlSugarHelper.Instance.Queryable<Dict>().Any(m => m.Key == "OEM_Logo"))
            {
                //默认设置
                SqlSugarHelper.Instance.Insertable(new List<Dict>
                {
                    new Dict { Key = "OEM_Logo", Value = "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" }
                }).ExecuteCommand();
            }
            #endregion

            return Container.Resolve<MainWindow>();
        }

        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            //弹窗
            containerRegistry.RegisterDialog<Views.Dialogs.Login>("Login");
            containerRegistry.RegisterDialog<Views.Dialogs.Alert>("Alert");
            containerRegistry.RegisterDialog<Views.Dialogs.Device.RefreshLog>("RefreshLog");
            containerRegistry.RegisterDialog<Views.Dialogs.Log>("ErrorLog");
            containerRegistry.RegisterDialog<Views.Dialogs.DeviceInfo>("DeviceInfo");
            containerRegistry.RegisterDialog<Views.Dialogs.IOSwitch>("IOSwitch");
            containerRegistry.RegisterDialog<Views.Dialogs.HandControl>("HandControl");
            containerRegistry.RegisterDialog<Views.Dialogs.AccountManage>("AccountManage");
            containerRegistry.RegisterDialog<Views.Dialogs.Account.Edit>("EditAccount");
            containerRegistry.RegisterDialog<Views.Dialogs.StepManage>("StepManage");
            containerRegistry.RegisterDialog<Views.Dialogs.Technology.Config>("ConfigTechnology");
            containerRegistry.RegisterDialog<Views.Dialogs.HistoryData>("HistoryData");
            containerRegistry.RegisterDialog<Views.Dialogs.History.Detail>("HistoryDetail");
            containerRegistry.RegisterDialog<Views.Dialogs.IndicatingValueSetting>("IndicatingValueSetting");
            containerRegistry.RegisterDialog<Views.Dialogs.StateSetting>("StateSetting");
            containerRegistry.RegisterDialog<Views.Dialogs.PlotSetting>("PlotSetting");
            containerRegistry.RegisterDialog<Views.Dialogs.Plot.EditCurveSetting>("EditCurveSetting");
            containerRegistry.RegisterDialog<Views.Dialogs.History.Config>("ColVisConfig");
            containerRegistry.RegisterDialog<Views.Dialogs.CreateProduct>("CreateProduct");
            //步骤
            containerRegistry.RegisterDialog<Views.Dialogs.Technology.Edit>("EditTechnology");
            containerRegistry.RegisterSingleton<IStep, Steps.Loop.LoopStep>("LoopStep");
            containerRegistry.RegisterSingleton<IStep, Steps.Speed.SpeedStep>("SpeedStep");
            containerRegistry.RegisterSingleton<IStep, Steps.Period.PeriodStep>("PeriodStep");
            //步骤属性页面
            containerRegistry.RegisterForNavigation<DefaultAttribute>("DefaultAttribute");
            containerRegistry.RegisterForNavigation<Steps.Loop.Views.Attribute>("LoopStepAttribute");
            containerRegistry.RegisterForNavigation<Steps.Speed.Views.Attribute>("SpeedStepAttribute");
            containerRegistry.RegisterForNavigation<Steps.Period.Views.Attribute>("PeriodStepAttribute");
        }
    }
}
