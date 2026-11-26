using PropertyChanged;
using System;

namespace DynamicMaster.Dtos
{
    /// <summary>
    /// 设备激活参数
    /// </summary>
    [AddINotifyPropertyChangedInterface]
    public class DeviceActivation
    {
        /// <summary>
        /// 控制器编号
        /// </summary>
        public string DeviceCode { get; set; }
        /// <summary>
        /// 激活日期
        /// </summary>
        public DateTime ActiveDate { get; set; }
        /// <summary>
        /// 当前日期
        /// </summary>
        public DateTime CurDate { get; set; } = DateTime.Now;
        /// <summary>
        /// 激活密码
        /// </summary>
        public string Password { get; set; }
        /// <summary>
        /// 有效期
        /// </summary>
        public string Expiration { get; set; }
    }
}
