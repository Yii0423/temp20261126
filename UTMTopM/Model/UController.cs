using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UTMTopCS.Model.Config;

namespace UTMTopCS.Model
{
    public class UController
    {
        public string DeviceName { get; private set; }
        public string Version { get; private set; }


        public List<UAxis> AxisList { get; private set; } = new List<UAxis>();
        public List<UIO> UIOList { get; private set; } = new List<UIO>();

        /// <summary>
        /// 控制器核心配置
        /// </summary>
        public static ControlCoreSetting ControlCoreSetting { get; private set; } = new ControlCoreSetting();
        /// <summary>
        /// 控制器一般配置
        /// </summary>
        public static ControlNormalSetting ControlNormalSetting { get; private set; } = new ControlNormalSetting();

        private string coreXmlFileName = "core_setting.xml";
        private string normalXmlFileName = "normal_setting.xml";

        public UController()
        {
            InitConfig();
        }

        public UController(string coreXmlFileName, string normalXmlFileName)
        {
            // 获取当前应用程序的运行目录
            string directory = AppDomain.CurrentDomain.BaseDirectory;
            //string directory = "E:\\Code\\D-动态控制\\source\\标准版\\standard\\UTMTopCS_Labview\\bin\\Debug";

            string coreFilePath = Path.Combine(directory, coreXmlFileName);
            if (!File.Exists(coreFilePath))
            {
                throw new UTMTopMException("核心配置文件不存在");
            }
            string normalFilePath = Path.Combine(directory, normalXmlFileName);
            if (!File.Exists(normalFilePath))
            {
                throw new UTMTopMException("普通配置文件不存在");
            }
            this.coreXmlFileName=coreXmlFileName;
            this.normalXmlFileName=normalXmlFileName;
            InitConfig();
        }

        /// <summary>
        /// 读取设备配置文件，初始化轴、通道、i/o、传感器对象,并将参数写入到轴中
        /// </summary>
        public void InitConfig()
        {
            AxisList.ForEach(axis => { axis.DisConnect(); });
            AxisList.Clear();
            UIOList.Clear();

            UTMTopConfig utmFileConfig = new UTMTopConfig();
            ControlCoreSetting=utmFileConfig.GetControlCoreInfo(coreXmlFileName);//获取核心数据
            ControlNormalSetting=utmFileConfig.GetControlNormalInfo(normalXmlFileName);//获取一般信息

            List<UChannel> channelList = new List<UChannel>();
            for (int index = 0; index < ControlCoreSetting.ChannelList.Count; index++)
            {
                var channel = ControlCoreSetting.ChannelList[index];

                channelList.Add(new UChannel(channel.Name, channel.Id, channel.Index, channel.AxisId));
            }

            //初始化轴对象
            for (int index = 0; index<ControlNormalSetting.AxisNormalConfigList.Count; index++)
            {
                var normalAxis = ControlNormalSetting.AxisNormalConfigList[index];

                var axisChannelList = channelList.Where(i => i.AxisId==normalAxis.Id).OrderBy(i => i.Index).ToList();

                AxisList.Add(new UAxis(normalAxis.Id, normalAxis.Name, normalAxis.ConnectStr, axisChannelList));
            }

            //初始化IO对象
            for (int index = 0; index<ControlCoreSetting.IOConfigList.Count; index++)
            {
                var ioConfig = ControlCoreSetting.IOConfigList[index];
                UIOList.Add(new UIO(AxisList, ioConfig));
            }

        }

        /// <summary>
        /// 设置设备名称
        /// </summary>
        public void SetName(string newName)
        {
            //ControlNormalSetting.Name= newName;
        }

        /// <summary>
        /// 连接全部轴
        /// </summary>
        public void Connect()
        {
            for (int i = 0; i < AxisList.Count; i++)
            {
                AxisList[i].Connect();
            }
        }
        /// <summary>
        /// 断开全部轴的连接
        /// </summary>
        public void Disconnect()
        {
            for (int i = 0; i < AxisList.Count; i++)
            {
                AxisList[i].DisConnect();
            }
        }


        /// <summary>
        /// 固件升级
        /// </summary>
        public void FirmwareUpgrade()
        {

        }
    }
}
