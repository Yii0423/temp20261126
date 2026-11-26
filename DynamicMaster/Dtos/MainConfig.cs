using Notifications.Wpf;
using System.Collections.Generic;
using System.Windows.Media;

namespace DynamicMaster.Dtos
{
    /// <summary>
    /// 全局配置项
    /// </summary>
    public class MainConfig
    {
        /// <summary>
        /// 备选颜色
        /// </summary>
        public static readonly List<Color> ColorList = new List<Color>
        {
            Colors.Red,
            Colors.Orange,
            Colors.YellowGreen,
            Colors.Green,
            Colors.Blue,
            Colors.Purple,
            Colors.Pink,
            Colors.Gray,
            Colors.SkyBlue,
            Colors.OrangeRed,
            Colors.DarkGreen,
            Colors.HotPink,
        };
        /// <summary>
        /// 弹窗消息管理器
        /// </summary>
        public static readonly NotificationManager NotificationManager = new NotificationManager();
        /// <summary>
        /// 字典-键-OEM
        /// </summary>
        public const string DICT_OEM_LOGO = "OEM_Logo";
        /// <summary>
        /// 字典-键-上次登录账户
        /// </summary>
        public const string DICT_LASTLOGINACCOUNT = "LastLoginAccount";
        /// <summary>
        /// 字典-键-是否自动登录
        /// </summary>
        public const string DICT_AUTOLOGINCONFIG = "AutoLoginConfig";
        /// <summary>
        /// 字典-键-示值窗配置
        /// </summary>
        public const string DICT_INDICATIONVALUECONFIG = "IndicationValueConfig";
        /// <summary>
        /// 字典-键-状态栏配置
        /// </summary>
        public const string DICT_STATESETTINGCONFIG = "StateSettingConfig";
        /// <summary>
        /// 字典-键-曲线管理
        /// </summary>
        public const string DICT_CURVEMANAGECONFIG = "CurveManageConfig";
        /// <summary>
        /// 字典-键-图表布局
        /// </summary>
        public const string DICT_PLOTLAYOUTCONFIG = "PlotLayoutConfig";
        /// <summary>
        /// 字典-键-默认步骤方案配置
        /// </summary>
        public const string DICT_DEFAULTTECHNOLOGYCONFIG = "DefaultTechnologyConfig";
    }
}
