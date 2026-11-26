using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace DynamicMaster.Common.DiyControls
{
    /// <summary>
    /// 子控件等分Panel
    /// </summary>
    public class ParallelPanel : StackPanel
    {
        protected override Size MeasureOverride(Size availableSize)
        {
            var size = new Size();
            foreach (var temp in Children.Cast<UIElement>())
            {
                try
                {
                    temp.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                    size = new Size(size.Width + temp.DesiredSize.Width, Math.Max(size.Height, temp.DesiredSize.Height));
                }
                catch { }
            }
            return size;
        }

        protected override Size ArrangeOverride(Size availableSize)
        {
            var size = availableSize;

            var width = size.Width / Children.Count;

            for (int i = 0; i < Children.Count; i++)
            {
                var temp = Children[i];
                temp.Arrange(new Rect(new Point(i*width, 0), new Size(width, size.Height)));
            }

            return size;
        }
    }
}
