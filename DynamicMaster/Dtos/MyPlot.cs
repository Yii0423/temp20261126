using OxyPlot;
using PropertyChanged;
using System;
using System.Linq;
using System.Reflection;

namespace DynamicMaster.Dtos
{
    /// <summary>
    /// 图表配置相关
    /// </summary>
    [AddINotifyPropertyChangedInterface]
    public class MyPlot
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public MyPlotModel Model { get; set; } = new MyPlotModel();
        public MyPlotController Controller { get; set; } = new MyPlotController();
        /// <summary>
        /// 行
        /// </summary>
        public int Row { get; set; }
        /// <summary>
        /// 跨行数
        /// </summary>
        public int RowSpan { get; set; }
        /// <summary>
        /// 列
        /// </summary>
        public int Column { get; set; }
        /// <summary>
        /// 跨列数
        /// </summary>
        public int ColumnSpan { get; set; }
        /// <summary>
        /// 图表实时刷新次数
        /// </summary>
        public int UpdateCount { get; set; }
    }

    [AddINotifyPropertyChangedInterface]
    public class MyPlotModel : PlotModel, IPlotModel
    {
        private static readonly Type BaseType = typeof(MyPlotModel).BaseType;
        private static readonly MethodInfo BaseAttachMethod = BaseType
            .GetMethods(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(methodInfo => methodInfo.IsFinal && methodInfo.IsPrivate)
            .FirstOrDefault(methodInfo => methodInfo.Name.EndsWith(nameof(IPlotModel.AttachPlotView)));

        void IPlotModel.AttachPlotView(IPlotView plotView)
        {
            //because of issue https://github.com/oxyplot/oxyplot/issues/497 
            //only one view can ever be attached to one plotmodel
            //we have to force detach previous view and then attach new one
            if (plotView != null && PlotView != null && !Equals(plotView, PlotView))
            {
                BaseAttachMethod.Invoke(this, new object[] { null });
                BaseAttachMethod.Invoke(this, new object[] { plotView });
            }
            else
            {
                BaseAttachMethod.Invoke(this, new object[] { plotView });
            }
        }
    }

    [AddINotifyPropertyChangedInterface]
    public class MyPlotController : PlotController { }
}
