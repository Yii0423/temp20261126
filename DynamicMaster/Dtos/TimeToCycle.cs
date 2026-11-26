using PropertyChanged;

namespace DynamicMaster.Dtos
{
    /// <summary>
    /// 时间转秒
    /// </summary>
    [AddINotifyPropertyChangedInterface]
    public class TimeToCycle
    {
        /// <summary>
        /// 天
        /// </summary>
        public int Day { get; set; }
        /// <summary>
        /// 时
        /// </summary>
        public int Hour { get; set; }
        /// <summary>
        /// 分
        /// </summary>
        public int Minute { get; set; }
        /// <summary>
        /// 秒
        /// </summary>
        public int Second { get; set; }
        /// <summary>
        /// 总秒数
        /// </summary>
        public int TotalSecond => Day * 86400 + Hour * 3600 + Minute * 60 + Second;
    }
}
