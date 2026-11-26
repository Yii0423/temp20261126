using System;
using System.Collections.Generic;
using System.Text;

namespace UTMTopCS.Model.Config
{
    /// <summary>
    /// 机型
    /// </summary>
    public class MachineType
    {
        public MachineType(string name, MachineTypeCalibrateEnum calibrateEnum)
        {
            Name=name;
            CalibrateEnum=calibrateEnum;
        }

        public string Name { get; set; }
        /// <summary>
        /// 校准枚举
        /// </summary>
        public MachineTypeCalibrateEnum CalibrateEnum { get; set; }

    }

    public enum MachineTypeCalibrateEnum
    {
        单,
        双,
        双_反
    }
}
