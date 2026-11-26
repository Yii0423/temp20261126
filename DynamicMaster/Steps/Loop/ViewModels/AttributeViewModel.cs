using DynamicMaster.Models;
using Prism.Mvvm;
using Prism.Regions;

namespace DynamicMaster.Steps.Loop.ViewModels
{
    /// <summary>
    /// 循环步骤属性页
    /// </summary>
    public class AttributeViewModel : BindableBase, INavigationAware
    {
        /// <summary>
        /// 步骤
        /// </summary>
        public Step _step;
        public Step Step
        {
            get { return _step; }
            set { SetProperty(ref _step, value); }
        }

        public AttributeViewModel() { }

        public bool IsNavigationTarget(NavigationContext navigationContext)
        {
            return true;
        }

        public void OnNavigatedFrom(NavigationContext navigationContext)
        {

        }

        public void OnNavigatedTo(NavigationContext navigationContext)
        {
            Step = navigationContext.Parameters.GetValue<Step>("step");
        }
    }
}
