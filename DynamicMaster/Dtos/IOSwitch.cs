using PropertyChanged;
using System.Collections.ObjectModel;
using UTMTopCS.Model;

namespace DynamicMaster.Dtos
{
    /// <summary>
    /// IO开关
    /// </summary>
    [AddINotifyPropertyChangedInterface]
    public class IOSwitch
    {
        /// <summary>
        /// IO开关名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 动作列表
        /// </summary>
        public ObservableCollection<IOSwitchAction> Actions { get; set; }
        /// <summary>
        /// 原IO对象
        /// </summary>
        public UIO UIO { get; set; }
    }

    /// <summary>
    /// IO开关动作
    /// </summary>
    public class IOSwitchAction
    {
        /// <summary>
        /// 动作ID
        /// </summary>
        public long Id { get; set; }
        /// <summary>
        /// 动作名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 是否选中
        /// </summary>
        public bool IsChecked { get; set; }
    }
}
