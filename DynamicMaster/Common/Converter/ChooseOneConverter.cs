using DynamicMaster.Common.Helper;
using DynamicMaster.Dtos;
using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Windows.Data;
using System.Windows.Media;

namespace DynamicMaster.Common.Converter
{
    /// <summary>
    /// 多选一
    /// </summary>
    public class ChooseOneConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values is null || values.Length < 3 || !(values[0] is int index) || !(values[1] is string type1) || !(values[2] is string type2)) return "";
            string result;
            switch (index)//0压力 1位移
            {
                case 1:
                    result = type2;
                    break;
                default:
                    result = type1;
                    break;
            }
            if (values.Length < 4) return result;
            //目标属性
            string targetProp = values[3].ToStringEx();//0绝对 1相对
            if (string.IsNullOrWhiteSpace(targetProp)) return result;
            return targetProp == "1" ? $"相对{result}" : $"目标{result.Replace("位移", "位置")}";
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// 根据是否来选择一项
    /// </summary>
    public class BoolToChooseColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (!(value is bool b)) return Brushes.Transparent;
            var str2 = parameter.ToStringEx().Split('_');
            if (str2.Length != 2) return Brushes.Transparent;
            return b ? $"#{str2[0]}".ToBrush() : $"#{str2[1]}".ToBrush();
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// 根据轴ID来筛选步骤方案
    /// </summary>
    public class ChooseTechnologyByAxisIdConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values is null || values.Length < 2 || !(values.First() is ObservableCollection<ItemChecked> ts) || !(values.Last() is long axisId)) return null;
            return new ObservableCollection<ItemChecked>(ts.Where(m => (long)m.Value2 == axisId).ToList());
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
