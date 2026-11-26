using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using DynamicMaster.Models;

namespace DynamicMaster.Common.Helper.CommonConverter
{
    public class StatusToIconConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            switch ((int)value)
            {
                case 0:
                    return MaterialDesignThemes.Wpf.PackIconKind.PowerStandby;//空闲
                case 1:
                    return MaterialDesignThemes.Wpf.PackIconKind.Play;//运行中
                case 2:
                    return MaterialDesignThemes.Wpf.PackIconKind.AlertOctagram;//报警
                case 3:
                    return MaterialDesignThemes.Wpf.PackIconKind.BackupRestore;//复位中
                case 4:
                    return MaterialDesignThemes.Wpf.PackIconKind.HammerWrench;//位移速度校准中
                default:
                    return MaterialDesignThemes.Wpf.PackIconKind.Connection;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new Exception();
        }
    }

    public class StatusToBackgroundConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            switch ((int)value)
            {
                case 0:
                    return Brushes.Blue;//空闲
                case 1:
                    return Brushes.Green;//运行中
                case 2:
                    return Brushes.Red;//报警
                case 3:
                    return Brushes.Orange;//复位中
                case 4:
                    return Brushes.Black;//位移速度校准中
                default:
                    return Brushes.Red;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new Exception();
        }
    }

    public class StatusToTextConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            switch ((int)value)
            {
                case 0:
                    return "空闲";//空闲
                case 1:
                    return "运行中";//运行中
                case 2:
                    return "报警";//报警
                case 3:
                    return "复位中";//复位中
                case 4:
                    return "位移速度校准中";//位移速度校准中
                default:
                    return "未连接";
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new Exception();
        }
    }

    public class StepUnitMultiValueConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length == 2 && values[0] is uint loadType && values[1] is string unit)
            {
                return loadType == 0 ? unit : "mm";
            }
            return "";
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class IsCurrentStepConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length == 2 && values[0] is int index && values[1] is int currStepIndex)
            {
                return index == currStepIndex ? Brushes.Green : Brushes.White;
            }
            return Brushes.White;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class RadioButtonIsCheckedConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value.ToString() == parameter.ToStringEx();
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (bool)value ? 1 : 0;
        }
    }


    public class ProductStateToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (!(value is ProductState state)) return Visibility.Collapsed;
            if (parameter is null)
            {
                return state == ProductState.Started ? Visibility.Collapsed : Visibility.Visible;
            }
            return state == ProductState.Started ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new Exception();
        }
    }
}
