using System;
using System.Globalization;
using System.Windows.Data;

namespace DynamicMaster.Common.Converter
{
    public class StepScheduleToUcWidthConverter : IMultiValueConverter
    {
        public object Convert(object[] value, Type targetType, object parameter, CultureInfo culture)
        {
            if (!(value[0] is double schedule) || !(value[1] is double actualWidth)) return double.NaN;
            return schedule * actualWidth / 100;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
