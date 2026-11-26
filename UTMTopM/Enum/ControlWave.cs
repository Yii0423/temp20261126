using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UTMTopCS.Enum
{
    public enum ControlWave
    {
        //
        // 摘要:
        //     正弦波
        Sine,
        //
        // 摘要:
        //     三角波
        Triangle,
        //
        // 摘要:
        //     梯形波, 通过占空比实现调整平台长度
        Trapezoid,
        //
        // 摘要:
        //     方波, 通过占空比实现调整中间直线位置
        Square,
        //
        // 摘要:
        //     锯齿波, 通过占空比实现调整中间直线位置，占空比为50%时效果类似于三角波
        Sawtooth,
        //
        // 摘要:
        //     自定义波。波形需要提前发好
        Custom,
        //
        // 摘要:
        //     定制波，只在定制单中临时使用，标准程序不支持
        DZ
    }
}
