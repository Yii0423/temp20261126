using DynamicMaster.Common.Helper;
using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace DynamicMaster.Common.Converter
{
    /// <summary>
    /// 是否相等(返回颜色)
    /// </summary>
    public class IsEqualsToBackgroundConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values is null || values.Length != 2 || !int.TryParse(values[0].ToStringEx(), out int index1) || !int.TryParse(values[1].ToStringEx(), out int index2)) return Brushes.Transparent;
            return index1 == index2 ? Brushes.Green : Brushes.Transparent;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// 是否相等(返回IsEnabled)
    /// </summary>
    public class IsEqualsToIsEnabledConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values is null || values.Length != 2 || !int.TryParse(values[0].ToStringEx(), out int index1) || !int.TryParse(values[1].ToStringEx(), out int index2)) return false;
            if (parameter != null)
            {
                return index1 != index2;
            }
            return index1 == index2;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// 是否相等(返回是否显示)
    /// </summary>
    public class IsEqualsToVisibilityConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values is null || values.Length != 2 || !int.TryParse(values[0].ToStringEx(), out int index1) || !int.TryParse(values[1].ToStringEx(), out int index2)) return false;
            if (parameter != null)
            {
                return index1 != index2 ? Visibility.Visible : Visibility.Collapsed;
            }
            return index1 == index2 ? Visibility.Visible : Visibility.Collapsed;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// bool转是否显示
    /// </summary>
    public class BoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (!(value is bool b)) return Visibility.Collapsed;
            if (!(parameter is null))
            {
                return b ? Visibility.Collapsed : Visibility.Visible;
            }
            return b ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Visibility取反
    /// </summary>
    public class VisibilityInversionConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (!(value is Visibility v)) return Visibility.Collapsed;
            return v == Visibility.Visible ? Visibility.Collapsed : Visibility.Visible;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// bool取反
    /// </summary>
    public class BoolInversionConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (!(value is bool b)) return false;
            return !b;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// 是否比指定值大转显示
    /// </summary>
    public class IsBigToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (!(value is int a)) return Visibility.Collapsed;
            int b = 0;
            if (!(parameter is null))
            {
                int.TryParse(parameter.ToString(), out b);
            }
            return a >= b ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// 是否比指定值小转显示
    /// </summary>
    public class IsSmallToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (!(value is int a)) return Visibility.Collapsed;
            int b = 0;
            if (!(parameter is null))
            {
                int.TryParse(parameter.ToString(), out b);
            }
            return a <= b ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
