using System;
using System.Collections.Generic;
using System.Text;

namespace UTMTopCS.Enum
{
    public enum UStepWave
    {
        /// <summary>
        /// 正弦波
        /// </summary>
        Sine,
        /// <summary>
        /// 三角波
        /// </summary>
        Triangle,
        /// <summary>
        /// 梯形波, 通过占空比实现调整平台长度
        /// </summary>
        Trapezoid,
        /// <summary>
        /// 方波, 通过占空比实现调整中间直线位置
        /// </summary>
        Square,
        /// <summary>
        ///  锯齿波, 通过占空比实现调整中间直线位置，占空比为50%时效果类似于三角波
        /// </summary>
        Sawtooth,
        /// <summary>
        /// 自定义波。波形需要提前发好
        /// </summary>
        Custom,
        /// <summary>
        /// 定制波，只在定制单中临时使用，标准程序不支持
        /// </summary>
        DZ,
    }
}
