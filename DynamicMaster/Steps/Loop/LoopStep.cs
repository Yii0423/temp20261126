using DynamicMaster.Models;
using DynamicMaster.Steps.Loop.Views;
using System.Windows.Controls;
using DynamicMaster.Common.Helper;

namespace DynamicMaster.Steps.Loop
{
    /// <summary>
    /// 循环步骤
    /// </summary>
    public class LoopStep : IStep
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
            return json.ToObject<StepDetail>();
        }
    }
}
