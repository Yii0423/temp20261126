using PropertyChanged;

namespace DynamicMaster.Dtos
{

    [AddINotifyPropertyChangedInterface]
    public class SystemTime
    {
        /// <summary>
        /// 日期
        /// </summary>
        public string Date { get; set; } = "0000-00-00";
        /// <summary>
        /// 时间
        /// </summary>
        public string Time { get; set; } = "00:00:00";
        /// <summary>
        /// 周几
        /// </summary>
        public string Week { get; set; } = "星期一";
    }
}
