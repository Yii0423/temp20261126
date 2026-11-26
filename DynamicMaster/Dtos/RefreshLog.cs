using PropertyChanged;
using System;
using System.Collections.Generic;

namespace DynamicMaster.Dtos
{
    [AddINotifyPropertyChangedInterface]
    public class RefreshLog
    {
        public string Version { get; set; }
        public DateTime ReleaseTime { get; set; }
        public List<string> VersionDescriptions { get; set; }
    }
}
