using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UTMTopCS.Model.Config;

namespace UTMTopCS.Model
{
    /// <summary>
    /// I/O口
    /// </summary>
    public class UIO
    {
        /// <summary>
        /// I/O口绑定的开关地址
        /// </summary>
        public List<int> SwitchList { get; private set; } = new List<int>();

        private List<UAxis> axisList;

        public IOConfig IO { get; private set; }

        public UIO(List<UAxis> axisList, IOConfig io)
        {
            this.axisList=axisList;
            IO= io;
        }

        /// <summary>
        /// 发送动作命令
        /// <paramref name="name">动作名称</paramref>
        /// <paramref name="isReverse">是否取反</paramref>
        /// </summary>
        public void SendAction(string name, bool isReverse = false)
        {
            var actionConfig = IO.ActionConfigList.FirstOrDefault(x => x.Name==name);
            if (actionConfig==null) throw new UException("未找到该动作！");


            var axis_switchConfig = actionConfig.IOActionSwitchConfigList.GroupBy(i => i.AxisId).ToList();
            foreach (var item in axis_switchConfig)
            {
                var axis = axisList.First(i => i.Id==item.Key);

                ushort switchClr = 0;
                ushort switchSet = 0;

                item.ToList().ForEach(x =>
                {
                    if (!isReverse)
                    {
                        if (x.Status)
                        {
                            switchSet |= (ushort)(1 << x.Bit); // 将 switchSet 的第Bit位 置为 1
                        }
                        else
                        {
                            switchClr |= (ushort)(1 << x.Bit); // 将 switchClr 的第Bit位 置为 1
                        }
                    }
                    else
                    {
                        if (!x.Status)
                        {
                            switchSet |= (ushort)(1 << x.Bit); // 将 switchSet 的第Bit位 置为 1
                        }
                        else
                        {
                            switchClr |= (ushort)(1 << x.Bit); // 将 switchClr 的第Bit位 置为 1
                        }
                    }

                });

                axis.SetSwitch(switchClr, switchSet, 0);
            }

        }

    }
}
