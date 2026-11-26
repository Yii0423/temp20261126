using DynamicMaster.Models;
using DynamicMaster.Steps.Speed.Views;
using System.Windows.Controls;
using DynamicMaster.Common.Helper;

namespace DynamicMaster.Steps.Speed
{
    /// <summary>
    /// 直线加载步骤
    /// </summary>
    public class SpeedStep : IStep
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
            return json.ToObject<SpeedStepBySpeed>();
        }
    }
}
