using DynamicMaster.Dtos;
using DynamicMaster.Models;
using Prism.Events;
using System.Collections.ObjectModel;
using System.Windows.Controls;

namespace DynamicMaster.Common.Helper
{
    /// <summary>
    /// 事件聚合
    /// </summary>
    public class EventAggregatorHelper
    {
        /// <summary>
        /// 全局提示
        /// </summary>
        public class GlobalHintEvent : PubSubEvent<Hint> { }
        /// <summary>
        /// 更新全工位配置
        /// </summary>
        public class RefreshMultiStationEvent : PubSubEvent { }
        /// <summary>
        /// 添加控件后同步新增Step实例
        /// </summary>
        public class AddStepInstanceEvent : PubSubEvent<(StackPanel, Step)> { }
        /// <summary>
        /// 移除控件后同步删除Step实例
        /// </summary>
        public class RemoveStepInstanceEvent : PubSubEvent<(StackPanel, long)> { }
        /// <summary>
        /// 查询Step实例
        /// </summary>
        public class SelectStepInstanceEvent : PubSubEvent<long> { }
        /// <summary>
        /// 更新Step实例
        /// </summary>
        public class UpdateStepInstanceEvent : PubSubEvent<Step> { }
        /// <summary>
        /// 查询Step实例回调
        /// </summary>
        public class SelectStepInstanceCallbackEvent : PubSubEvent<(Step, ObservableCollection<Channel>)> { }
        /// <summary>
        /// 取消选中效果
        /// </summary>
        public class CancelSelectedEvent : PubSubEvent<long> { }
        /// <summary>
        /// 刷新周期显示
        /// </summary>
        public class RefreshCirculateEvent : PubSubEvent<Step> { }
    }
}
