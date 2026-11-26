using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace UTMTopCS.Enum
{
    public enum UTMMachineType
    {
        电拉,
        液压万能,
        液压万能_伺服电机,
        单空间倒置
    }

    public enum URunType
    {
        /// <summary>
        /// 停止
        /// </summary>
        [Description("停止")]
        Stop,
        /// <summary>
        /// 步骤中
        /// </summary>
        [Description("步骤中")]
        Steping,
        /// <summary>
        /// 开环中
        /// </summary>
        [Description("开环中")]
        OpenLooping,
        /// <summary>
        /// 未定义
        /// </summary>
        [Description("未定义")]
        Undefined
    }

    public enum URunStatus
    {
        /// <summary>
        /// 保持
        /// </summary>
        [Description("保持")]
        Hold,
        /// <summary>
        /// 进程
        /// </summary>
        [Description("进程")]
        Advance,
        /// <summary>
        /// 回程
        /// </summary>
        [Description("回程")]
        Recoil,
        /// <summary>
        /// 未定义        /// </summary>
        [Description("未定义")]
        Undefined
    }
}
