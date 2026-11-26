using DynamicMaster.Common.Helper;
using DynamicMaster.Models;
using System;
using System.Globalization;
using System.Windows.Data;

namespace DynamicMaster.Common.Converter
{
    public class CirculateValueConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (!(value is StepDetail stepDetail)) return "";
            switch (stepDetail.CirculateType)
            {
                case StepCirculateType.ByTime://按时间
                    var time = stepDetail.CirculateTime.SecondToTime();
                    return $"{time.Item1}:{time.Item2.CompletionTime()}:{time.Item3.CompletionTime()}:{time.Item4.CompletionTime()}";
                default://按周期
                    return $"{stepDetail.CirculateValue}次";
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
