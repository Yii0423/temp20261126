using Singo.ATLP.UTMTop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UTMTopCS.Model.Config;

namespace UTMTopCS.Model
{
    /// <summary>
    /// 传感器对象
    /// </summary>
    public class USensor : BaseObj
    {

        public USensor(string name, long id, bool isUsed, UTMTop utmTop) : base(id, name)
        {
            IsUsed=isUsed;
            this.utmTop=utmTop;
        }

        public bool IsUsed { get; private set; }

        public bool IsPositive { get; private set; } = false;

        private List<CaliTable> positiveCaliTableList = new List<CaliTable>();
        private List<CaliTable> oppositeCaliTableList = new List<CaliTable>();

        /// <summary>
        /// 选择标定表
        /// </summary>
        /// <param name="isPositive">方向----true：使用正向标定表  false：使用反向标定表</param>
        public void SelectDir(int index, bool isPositive)
        {
            var sensor = UController.ControlNormalSetting.SensorList.First(i => i.Id==Id);
            UTMPRMWNJ wnj = new UTMPRMWNJ();
            wnj.PRMS[index].PRMSCali.TARE=sensor.Tare;
            wnj.PRMS[index].PRMSCali.SEGS=(byte)sensor.PositiveCaliTableList.Count;
            positiveCaliTableList=sensor.PositiveCaliTableList;
            oppositeCaliTableList=sensor.OppositeCaliTableList;

            if (isPositive)
            {
                for (int i = 0; i < sensor.PositiveCaliTableList.Count; i++)
                {
                    var item = sensor.PositiveCaliTableList[i];
                    wnj.PRMS[index].PRMSCali.Items[i].CODE=item.Code;
                    wnj.PRMS[index].PRMSCali.Items[i].VALUE=item.Value;
                }
            }
            else
            {
                for (int i = 0; i < sensor.OppositeCaliTableList.Count; i++)
                {
                    var item = sensor.OppositeCaliTableList[i];
                    wnj.PRMS[index].PRMSCali.Items[i].CODE=item.Code;
                    wnj.PRMS[index].PRMSCali.Items[i].VALUE=item.Value;
                }
            }
            var res = utmTop.Commands.WriteParams(wnj, wnj.PRMS[index].PRMSCali.Start, wnj.PRMS[index].PRMSCali.Length);
            ResultJudge(res);
        }


        /// <summary>
        /// 写入Pid参数
        /// </summary>
        public void WritePidParams(int index)
        {
            var sensor = UController.ControlNormalSetting.SensorList.First(i => i.Id==Id);
            UTMPRMWNJ wnj = new UTMPRMWNJ();
            wnj.PRMS[index].PRMSPID.SEGS= (byte)sensor.PIDList.Count;
            //wnj.PRMS[index].PRMSPID.TYPE=1;
            //wnj.PRMS[index].PRMSPID.CHANNEL=1; 暂时不传
            for (int i = 0; i < sensor.PIDList.Count; i++)
            {
                var item = sensor.PIDList[i];
                wnj.PRMS[index].PRMSPID.Items[i].KI=item.KI;
                wnj.PRMS[index].PRMSPID.Items[i].KD=item.KD;
                wnj.PRMS[index].PRMSPID.Items[i].KP=item.KP;
                wnj.PRMS[index].PRMSPID.Items[i].SEG=item.Value;
            }
            var res = utmTop.Commands.WriteParams(wnj, wnj.PRMS[index].PRMSPID.Start, wnj.PRMS[index].PRMSPID.Length);
            ResultJudge(res);
        }

        /// <summary>
        /// 写入杂项参数
        /// </summary>
        public void WriteOtherParams(int index)
        {
            var sensor = UController.ControlNormalSetting.SensorList.First(i => i.Id==Id);
            UTMPRMWNJ wnj = new UTMPRMWNJ();
            wnj.PRMS[index].PRMSMisc.CHANNEL_MAP=(byte)sensor.ChannelMap;
            wnj.PRMS[index].PRMSMisc.CTRL_ENTRY=sensor.CtrlEntry;
            wnj.PRMS[index].PRMSMisc.HOLD_BRAKE=sensor.HoldBrake;
            wnj.PRMS[index].PRMSMisc.HOLD_PRE=sensor.HoldPrf;
            wnj.PRMS[index].PRMSMisc.HOLD_SPEED=sensor.HoldSpeed;
            wnj.PRMS[index].PRMSMisc.IDLE_THRESHOLD=sensor.IdleThreshold;
            wnj.PRMS[index].PRMSMisc.TYPE0=(byte)sensor.Type;
            wnj.PRMS[index].PRMSMisc.TYPE1=(byte)sensor.Type1;
            wnj.PRMS[index].PRMSMisc.UNLOADDELAY_CODE=sensor.UnloadDelayCode;
            wnj.PRMS[index].PRMSMisc.UNLOADDELAY_TIME=sensor.UnloadDelayTime;
            wnj.PRMS[index].PRMSMisc.POS_FULL=sensor.PostFull;
            wnj.PRMS[index].PRMSMisc.NEG_FULL=sensor.NegFull;
            wnj.PRMS[index].PRMSMisc.MODULUS=sensor.Modulus;
            wnj.PRMS[index].PRMSMisc.SPEED_THRESHOLD=sensor.SpeedThreshold;

            var res = utmTop.Commands.WriteParams(wnj, wnj.PRMS[index].PRMSMisc.Start, wnj.PRMS[index].PRMSMisc.Length);
            ResultJudge(res);
        }

        /// <summary>
        /// 通过码获取值（根据标定表）
        /// </summary>
        /// <returns></returns>
        public double GetValueByCode(double code)
        {
            CaliTable min = null;
            CaliTable max = null;
            for (int i = 0; i < positiveCaliTableList.Count-1; i++)
            {
                if (code>=positiveCaliTableList[i].Code&&code<positiveCaliTableList[i+1].Code)
                {
                    min= positiveCaliTableList[i];
                    max= positiveCaliTableList[i+1];
                }

                if (i==positiveCaliTableList.Count-2)
                {
                    if (code>=positiveCaliTableList[i+1].Code)
                    {
                        min= positiveCaliTableList[i];
                        max= positiveCaliTableList[i+1];
                    }
                }
            }
            if (min==null)
            {
                if (code>=positiveCaliTableList.Last().Code)
                    return positiveCaliTableList.Last().Value;
                if (code<positiveCaliTableList.First().Code)
                {
                    for (int i = 0; i < oppositeCaliTableList.Count-1; i++)
                    {
                        if (code>=oppositeCaliTableList[i+1].Code&&code<oppositeCaliTableList[i].Code)
                        {
                            min= oppositeCaliTableList[i+1];
                            max= oppositeCaliTableList[i];
                        }
                        if (i==positiveCaliTableList.Count-2)
                        {
                            if (code<positiveCaliTableList[i+1].Code)
                            {
                                min= positiveCaliTableList[i+1];
                                max= positiveCaliTableList[i];
                            }
                        }
                    }
                }
                double codeDif = (max.Value-min.Value)/(max.Code-min.Code);
                return (code-max.Code)*codeDif+max.Value;

            }
            else
            {
                double codeDif = (max.Value-min.Value)/(max.Code-min.Code);
                return (code-min.Code)*codeDif+min.Value;
            }
        }

        /// <summary>
        /// 根据值获取码
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public double GetCodeByValue(double value)
        {
            CaliTable min = null;
            CaliTable max = null;
            for (int i = 0; i < positiveCaliTableList.Count-1; i++)
            {
                if (value>=positiveCaliTableList[i].Value&&value<positiveCaliTableList[i+1].Value)
                {
                    min= positiveCaliTableList[i];
                    max= positiveCaliTableList[i+1];
                }
                if (i==positiveCaliTableList.Count-2)
                {
                    if (value>=positiveCaliTableList[i+1].Value)
                    {
                        min= positiveCaliTableList[i];
                        max= positiveCaliTableList[i+1];
                    }
                }
            }
            if (min==null)
            {
                if (value>=positiveCaliTableList.Last().Value)
                    return positiveCaliTableList.Last().Code;
                if (value<positiveCaliTableList.First().Value)
                {
                    for (int i = 0; i < oppositeCaliTableList.Count-1; i++)
                    {
                        if (value>=oppositeCaliTableList[i+1].Code&&value<oppositeCaliTableList[i].Code)
                        {
                            min= oppositeCaliTableList[i+1];
                            max= oppositeCaliTableList[i];
                        }
                        if (i==positiveCaliTableList.Count-2)
                        {
                            if (value<positiveCaliTableList[i+1].Value)
                            {
                                min= positiveCaliTableList[i+1];
                                max= positiveCaliTableList[i];
                            }
                        }
                    }
                }
                double codeDif = (max.Code-min.Code)/(max.Value-min.Value);
                return (value-min.Value)*codeDif+min.Code;

            }
            else
            {
                double codeDif = (max.Code-min.Code)/(max.Value-min.Value);
                return (value-min.Value)*codeDif+min.Code;
            }

        }
    }
}
