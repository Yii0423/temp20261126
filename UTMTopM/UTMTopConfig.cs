using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml.Serialization;
using UTMTopCS.Helper;
using UTMTopCS.Model.Config;

namespace UTMTopCS
{
    /// <summary>
    /// 设备配置相关
    /// </summary>
    public class UTMTopConfig
    {
        //private string coreFilePath = "";
        //private string normalFilePath = "";
        public UTMTopConfig()
        {
            //// 获取当前运行目录  
            //string currentDirectory = Directory.GetCurrentDirectory();

            //// 获取当前运行目录的上一层目录  
            //string parentDirectory = Directory.GetParent(currentDirectory).FullName;
            //coreFilePath=Path.Combine(parentDirectory, "core_setting.xml");
            //normalFilePath=Path.Combine(parentDirectory, "normal_setting.xml");
        }


        /// <summary>
        /// 获取核心参数
        /// </summary>
        public ControlCoreSetting GetControlCoreInfo(string path)
        {         
            return XmlHelper.DeserializeFromXml<ControlCoreSetting>(path);
        }
        /// <summary>
        /// 保存核心参数
        /// </summary>
        /// <param name="controlDetail"></param>
        public void SetControlCoreInfo(string path,ControlCoreSetting controlSetting)
        {
            XmlHelper.SerializeToXml(controlSetting, path);
        }

        /// <summary>
        /// 获取普通参数
        /// </summary>
        public ControlNormalSetting GetControlNormalInfo(string path)
        {
            return XmlHelper.DeserializeFromXml<ControlNormalSetting>(path);
        }
        /// <summary>
        /// 保存普通参数
        /// </summary>
        /// <param name="controlDetail"></param>
        public void SetControlNormalInfo(string path, ControlNormalSetting controlSetting)
        {
            XmlHelper.SerializeToXml(controlSetting,path);
        }
    }
}

