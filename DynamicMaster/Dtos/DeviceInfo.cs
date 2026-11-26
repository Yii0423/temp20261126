using PropertyChanged;

namespace DynamicMaster.Dtos
{
    /// <summary>
    /// 设备信息
    /// </summary>
    [AddINotifyPropertyChangedInterface]
    public class DeviceInfo
    {
        /// <summary>
        /// 设备名称
        /// </summary>
        public string DeviceName { get; set; }
        /// <summary>
        /// 版本
        /// </summary>
        public string Version { get; set; }
    }
}
