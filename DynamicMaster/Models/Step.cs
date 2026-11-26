using PropertyChanged;
using SqlSugar;
using System;

namespace DynamicMaster.Models
{
    /// <summary>
    /// 步骤
    /// </summary>
    [AddINotifyPropertyChangedInterface]
    public class Step
    {
        /// <summary>
        /// 主键
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public long Id { get; set; } = DateTime.Now.Ticks;
        /// <summary>
        /// 工艺ID
        /// </summary>
        public int TechnologyId { get; set; }
        /// <summary>
        /// 父级步骤
        /// </summary>
        public long ParentId { get; set; }
        /// <summary>
        /// 步骤类型
        /// </summary>
        public StepType Type { get; set; }
        /// <summary>
        /// 步骤详情(Json)
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public string StepDetailJson { get; set; }
        /// <summary>
        /// 步骤详情
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public StepDetail StepDetail { get; set; } = new StepDetail();
        /// <summary>
        /// 步骤序号
        /// </summary>
        public int Sort { get; set; }
        /// <summary>
        /// 对应类名
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public string ClassName { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public string Remark { get; set; }
    }

    /// <summary>
    /// 步骤类型
    /// </summary>
    public enum StepType
    {
        /// <summary>
        /// 循环(非具体步骤)
        /// </summary>
        Cycle = 0,
        /// <summary>
        /// 载荷
        /// </summary>
        Pressure = 1,
        /// <summary>
        /// 位移
        /// </summary>
        Position = 2,
        /// <summary>
        /// 角度
        /// </summary>
        Angle = 3
    }
}
