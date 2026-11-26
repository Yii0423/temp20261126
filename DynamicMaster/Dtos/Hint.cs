using Notifications.Wpf;

namespace DynamicMaster.Dtos
{
    /// <summary>
    /// 提示
    /// </summary>
    public class Hint
    {
        public Hint() { }
        public Hint(string message, NotificationType level = NotificationType.Success, string title = "", double duration = 1.5)
        {
            Title = title;
            Message = message;
            Level = level;
            Duration = duration;
        }
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 内容
        /// </summary>
        public string Message { get; set; }
        /// <summary>
        /// 提示级别
        /// </summary>
        public NotificationType Level { get; set; } = NotificationType.Success;
        /// <summary>
        /// 显示时长(默认1.5s,为0时则一直显示)
        /// </summary>
        public double Duration { get; set; } = 1.5;
    }
}
