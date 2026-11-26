using Newtonsoft.Json;
using PropertyChanged;
using SqlSugar;

namespace DynamicMaster.Models
{
    /// <summary>
    /// 账户
    /// </summary>
    [AddINotifyPropertyChangedInterface]
    public class Account : BaseModel
    {
        /// <summary>
        /// 序号
        /// </summary>
        public int Sort { get; set; }
        /// <summary>
        /// 账号名
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 等级(0=操作工,3=技术员,5=厂家客服,>5=超级管理员)
        /// </summary>
        public int Level { get; set; }
        /// <summary>
        /// 等级名称
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string LevelName
        {
            get
            {
                switch (Level)
                {
                    case 0: return "操作工";
                    case 3: return "技术员";
                    case 5: return "厂家客服";
                    default: return "超级管理员";
                }
            }
        }
        /// <summary>
        /// 密码
        /// </summary>
        [JsonIgnore]
        public string Password { get; set; }
    }
}
