using PropertyChanged;

namespace DynamicMaster.Dtos
{
    [AddINotifyPropertyChangedInterface]
    public class PlotPointSetting
    {
        public double XMin { get; set; }
        public double XMax { get; set; } = 300;
        public double YMin { get; set; }
        public double YMax { get; set; } = 200;
    }
}
