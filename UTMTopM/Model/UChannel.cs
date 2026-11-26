using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using UTMTopCS.Model.Config;

namespace UTMTopCS.Model
{
    /// <summary>
    /// 通道对象
    /// </summary>
    public class UChannel:BaseObj
    {
        public UChannel(string name,long id,int index,long axisId):base(id,name)
        {            
            Index=index;
            AxisId=axisId;
           // SensorList= uSensors;

            //UsedSensor=SensorList.FirstOrDefault(i=>i.IsUsed==true);

        }

        /// <summary>
        /// 通道绑定的传感器值
        /// </summary>
        public double Value { get; set; }

        public int Index { get; set; }
        

        /// <summary>
        /// 关联的轴对象
        /// </summary>
        public long AxisId { get; private set; }

        public USensor UsedSensor { get; internal set; } = null;

        public List<USensor> SensorList { get; internal set; }

        //发送使用中的传感器参数到下位机
        public void SendUsedSensorParams()
        {
            var sensor = UController.ControlNormalSetting.SensorList.Where(i => i.ChannelId==Id&&i.IsUsed==true).FirstOrDefault();
            if(sensor != null)
            {
                var usensor=SensorList.FirstOrDefault(i=>i.Id==sensor.Id);
                usensor.WriteOtherParams(Index);
                usensor.WritePidParams(Index);
                usensor.SelectDir(Index,true);
            }

        }
    }
}
