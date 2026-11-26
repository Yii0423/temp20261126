using DynamicMaster.Models;
using System.Windows.Controls;

namespace DynamicMaster.Steps
{
    /// <summary>
    /// 步骤
    /// </summary>
    public interface IStep
    {
        /// <summary>
        /// 主界面
        /// </summary>
        /// <param name="uId">唯一标识</param>
        /// <returns></returns>
        UserControl MainView(string uId = null);

        /// <summary>
        /// Json字符串转StepDetail
        /// </summary>
        /// <param name="json">Json字符串</param>
        /// <returns></returns>
        StepDetail ToStepDetail(string json);
    }
}
