using System;
using System.Collections.Generic;
using System.Text;

namespace UTMTopCS.Model.Config
{
    public class UGlobalData
    {
        public static Dictionary<ushort, string> SensorTypeDic { get; private set; } = new Dictionary<ushort, string>
        {
            {0,"负荷" },
            {1,"位移" },
            {2,"变形" },
        };

        public static Dictionary<ushort, string> SensorType1Dic { get;private set; } = new Dictionary<ushort, string>
        {
            {32,"m" },
            {33,"cm" },
            {34,"mm" },
            {35,"in" },
            {36,"ft" },
            {48,"kg" },
            {49,"g" },
            {50,"t" },
            {51,"lb" },
            {128,"N" },
            {129,"kN" },
            {130,"kgf" },
            {131,"tonf" },
            {132,"lbf" },
        };
    }
}
