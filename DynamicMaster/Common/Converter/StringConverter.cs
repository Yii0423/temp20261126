using DynamicMaster.Common.Helper;
using DynamicMaster.Models;
using ImTools;
using SqlSugar;
using SqlSugar.Extensions;
using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace DynamicMaster.Common.Converter
{
    /// <summary>
    /// 判断是否相等(返回是否显示)
    /// </summary>
    public class IsEqualsConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (!int.TryParse(value.ToStringEx(), out int str1)) return value;
            var str2 = parameter.ToStringEx();
            if (str2.Contains("_")) return str2.Split('_').IndexOf(str1.ToString()) > -1 ? Visibility.Collapsed : Visibility.Visible;
            return str2 == str1.ToString() ? Visibility.Collapsed : Visibility.Visible;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// 缩写文本
    /// </summary>
    public class StringAbbreviateConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is null || !int.TryParse((parameter ?? "").ToString(), out int len)) return value;
            var str = value.ToStringEx();
            if (len >= str.Length) return str;
            return $"{str.Substring(0, len)}…";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// 横向文本转竖向
    /// </summary>
    public class StringVerticalConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is null) return value;
            var str = value.ToStringEx();
            return string.Join(Environment.NewLine, str.ToCharArray());
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// 状态转文字
    /// </summary>
    public class ResultToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is null || !(value is ProductState state)) return "--";
            switch (state)
            {
                case ProductState.Started:
                    return "运行中";
                case ProductState.Ended:
                    return "已结束";
                case ProductState.HandStopped:
                    return "手动停止";
                case ProductState.ErrorStopped:
                    return "报警停止";
                default:
                    return "未开始";
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// 状态转背景色
    /// </summary>
    public class ResultToBackgroundConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is null || !(value is ProductState state)) return Brushes.Transparent;
            switch (state)
            {
                case ProductState.Started:
                    return Brushes.Blue;
                case ProductState.Ended:
                    return Brushes.Green;
                case ProductState.HandStopped:
                    return Brushes.OrangeRed;
                case ProductState.ErrorStopped:
                    return Brushes.Red;
                default:
                    return Brushes.Gray;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// 当前账户决定是否显示某功能
    /// </summary>
    public class AccountLevelToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is null || !int.TryParse(value.ToStringEx(), out int level)) return Visibility.Collapsed;
            int _target = 0;
            if (parameter != null && parameter is string target)
            {
                _target = target.ObjToInt();
            }
            return level > _target ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// 当前账户决定某功能是否可操作
    /// </summary>
    public class AccountLevelToIsEnabledConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is null || !int.TryParse(value.ToStringEx(), out int level)) return false;
            int _target = 0;
            if (parameter != null && parameter is string target)
            {
                _target = target.ObjToInt();
            }
            return level > _target;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// 是否可操作转化背景色
    /// </summary>
    public class IsEnabledToBackgroundConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is null || !bool.TryParse(value.ToStringEx(), out bool enabled)) return Brushes.White;
            return enabled ? Brushes.White : Brushes.Transparent;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// 运行过程中的单位显示
    /// </summary>
    public class ProcessUnitVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is null || !int.TryParse(value.ToStringEx(), out int type) || parameter is null) return Visibility.Collapsed;
            var target = parameter.ToStringEx();
            return type == target.ObjToInt() ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// 保留小数位精度
    /// </summary>
    public class DecimalPrecisionConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values is null || values.Length != 2  || !double.TryParse(values[0].ToStringEx(), out double oldValue)
                || !int.TryParse(values[1].ToStringEx(), out int digits)) return 0;
            if (digits < 0) digits = 0;
            if (digits > 5) digits = 5;
            return oldValue.ToString("0.".PadRight(digits + 2, '0'));
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
