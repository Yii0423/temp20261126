using DynamicMaster.Models;
using DynamicMaster.Steps.Period.Views;
using System.Windows.Controls;
using DynamicMaster.Common.Helper;

namespace DynamicMaster.Steps.Period
{
    /// <summary>
    /// 周期加载步骤
    /// </summary>
    public class PeriodStep : IStep
    {
        /// <summary>
        /// 主界面
        /// </summary>
        /// <param name="uId">唯一标识</param>
        /// <returns></returns>
        public UserControl MainView(string uId = null)
        {
            return new Main { Uid = uId };
        }

        public StepDetail ToStepDetail(string json)
        {
            return json.ToObject<Models.PeriodStep>();
        }
    }
}
