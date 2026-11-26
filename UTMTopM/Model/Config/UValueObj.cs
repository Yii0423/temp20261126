using Singo.ATLP.UTMTop;
using System;
using System.Collections.Generic;
using System.Text;

namespace UTMTopCS.Model.Config
{

    /// <summary>
    /// Sample对象值
    /// </summary>
    public class UValueObj
    {
        /// <summary>
        /// 字典（通道索引-通道值对象）
        /// </summary>
        public Dictionary<int, ChannelValue> ChnlIndex2ValueDic = new Dictionary<int, ChannelValue>();

        public UValueObj()
        {
            

        }

        public long AxisId { get; set; }

        public uint AxisStatus { get; internal set; }  
        public uint AxisStepId { get; internal set; }
        public uint DevRswitchIn { get; internal set; }
        public uint DevRSwitchOut { get; internal set; }
        public uint DevRWSwitch { get; internal set; }
        public double TimeStamp { get; internal set; }
        public int AxisControl { get; internal set; }
    }

    public class ChannelValue
    {
        public int ChnlAbsCode { get; set; }
        public int ChnlRelCode { get; set; }
        public float ChnlSpeed { get; set; }
        public float ChnlValue { get; set; }
    }
}
