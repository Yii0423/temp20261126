using MaterialDesignThemes.Wpf;
using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace DynamicMaster.Common.Converter
{
    /// <summary>
    /// 轴状态转图标
    /// </summary>
    public class AxisStateToIconConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (!(value is int state)) return PackIconKind.Connection;
            switch (state)
            {
                case 0://空闲
                    return PackIconKind.PowerStandby;
                case 1://步骤
                    return PackIconKind.PlayCircleOutline;
                case 2://开环
                    return PackIconKind.PlaySpeed;
                default://错误
                    return PackIconKind.Error;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// 轴状态转背景色
    /// </summary>
    public class AxisStateToBackgroundConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (!(value is int state)) return Brushes.Transparent;
            switch (state)
            {
                case 0://空闲
                    return Brushes.Green;
                case 1://步骤
                    return Brushes.Blue;
                case 2://开环
                    return Brushes.Gray;
                default://错误
                    return Brushes.Red;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// 轴状态转文本
    /// </summary>
    public class AxisStateToTextConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (!(value is int state)) return "未连接";
            switch (state)
            {
                case 0://空闲
                    return "空闲中";
                case 1://步骤
                    return "步骤执行中";
                case 2://开环
                    return "开环控制中";
                default://错误
                    return "未知错误";
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
