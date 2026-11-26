using Singo.ATLP.UTMTop;
using System;
using System.Collections.Generic;
using System.Linq;
using UTMTopCS.Enum;
using UTMTopCS.Helper;
using UTMTopCS.Model.Config;
using UTMTopCS.Model.Other;

namespace UTMTopCS.Model
{
    /// <summary>
    /// 轴对象
    /// </summary>
    public class UAxis : BaseObj
    {
        public bool IsError { get; private set; } = false;
        public bool IsAuto { get; private set; } = false;
        public URunType RunType { get; private set; }
        public URunStatus RunStatus { get; private set; }
        public string ConnectStr { get; set; }

        public UValueObj CurrentValue { get; private set; } = new UValueObj();

        public UStepManager StepManager { get; private set; }

        public List<UChannel> ChannelList { get; private set; }


        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="connectStr">连接字符串</param>
        public UAxis(long id, string name, string connectStr, List<UChannel> channelList) : base(id, name)
        {
            ConnectStr = connectStr;
            StepManager=new UStepManager(utmTop);
            ChannelList = channelList;

            foreach (var channel in ChannelList)
            {
                var sensorConfigs = UController.ControlNormalSetting.SensorList.Where(i => i.ChannelId==channel.Id);

                List<USensor> sensors = sensorConfigs.Select(i => new USensor(i.Name, i.Id, i.IsUsed, utmTop)).ToList();

                channel.SensorList= sensors;
                channel.UsedSensor=sensors.FirstOrDefault(i => i.IsUsed==true);
            }


            utmTop.Samples.OnSampleEvent+=Samples_OnSampleEvent;

            utmTop.Ctrlloop.OnStepStartedEvent+=Ctrlloop_OnStepStartedEvent;
            utmTop.Ctrlloop.OnStepAddedEvent+=Ctrlloop_OnStepAddedEvent;
            utmTop.Ctrlloop.OnStepCanceledEvent+=Ctrlloop_OnStepCanceledEvent;
            utmTop.Ctrlloop.OnStepDeletingEvent+=Ctrlloop_OnStepDeletingEvent;
            utmTop.Ctrlloop.OnStepHoldedEvent+=Ctrlloop_OnStepHoldedEvent;
            utmTop.Ctrlloop.OnStepFinishedEvent+=Ctrlloop_OnStepFinishedEvent;
            utmTop.Ctrlloop.OnStepReplacedEvent+=Ctrlloop_OnStepReplacedEvent;
            utmTop.Ctrlloop.OnStepSendEvent+=Ctrlloop_OnStepSendEvent;
            utmTop.Ctrlloop.OnStepWaitingEvent+=Ctrlloop_OnStepWaitingEvent;

            utmTop.Ctrlloop.OnLoopStartedEvent+=Ctrlloop_OnLoopStartedEvent;
            utmTop.Ctrlloop.OnLoopFinishedEvent+=Ctrlloop_OnLoopFinishedEvent;
            utmTop.Ctrlloop.OnLoopExceptedEvent+=Ctrlloop_OnLoopExceptedEvent;
            utmTop.Ctrlloop.OnLoopStoppedEvent+=Ctrlloop_OnLoopStoppedEvent;
        }

        public event USampleEvent OnSampleEvent;
        private void Samples_OnSampleEvent(UTMTop sender, UTMSample smp)
        {
            UValueObj uValueObj = new UValueObj();
            uValueObj.AxisId=Id;

            Dictionary<int, ChannelValue> ChnlIndex2ValueDic = new Dictionary<int, ChannelValue>();
            //if (smp.Version==0)//老版本控制器，数据固定
            // {
            //for (int i = 0; i < 6; i++)
            //{
            //    ChannelValue value = new ChannelValue();
            //    value.ChnlAbsCode=(uint)(smp as UTMSampleC).ChnlAbsCode[i];
            //    value.ChnlRelCode=(uint)(smp as UTMSampleC).ChnlRelCode[i];
            //    value.ChnlSpeed=0;
            //    value.ChnlValue=(uint)(smp as UTMSampleC).ChnlValue[i];
            //    ChnlIndex2ValueDic.Add(i, value);
            //}                
            //}
            //else
            //{

            var channelIdList = UController.ControlNormalSetting.SensorList
                    .Where(i => i.IsUsed==true)
                    .Select(i => i.ChannelId)
                    .ToList();


            var channelIndexList = UController.ControlCoreSetting.ChannelList
                .Where(i => channelIdList.Contains(i.Id)&&i.AxisId==Id)
                .OrderBy(i => i.Index)
                .Select(i => i.Index)
                .ToList();

            foreach (var item in channelIndexList)
            {
                ChannelValue value = new ChannelValue();
                ushort i = (ushort)item;
                value.ChnlRelCode=smp[UTMSampleID.ChnlRelCode(i)].ToInt32();
                value.ChnlAbsCode=smp[UTMSampleID.ChnlAbsCode(i)].ToInt32();
                value.ChnlValue=smp[UTMSampleID.ChnlValue(i)].ToSingle();
                value.ChnlSpeed=smp[UTMSampleID.ChnlSpeed(i)].ToSingle();
                ChnlIndex2ValueDic.Add(i, value);
            }
            uValueObj.ChnlIndex2ValueDic= ChnlIndex2ValueDic;

            uValueObj.DevRWSwitch=smp[UTMSampleID.DevRWSwitch].ToUInt32();
            uValueObj.DevRswitchIn=smp[UTMSampleID.DevRSwitchIn].ToUInt32();
            uValueObj.DevRSwitchOut=smp[UTMSampleID.DevRSwitchOut].ToUInt32();
            uValueObj.AxisStatus=smp[UTMSampleID.AxisStatus].ToUInt32();
            uValueObj.AxisStepId=smp[UTMSampleID.AxisStepID].ToUInt32();
            uValueObj.AxisControl=smp[UTMSampleID.AxisControl].ToInt32();
            uValueObj.TimeStamp=smp[UTMSampleID.DevTime].ToDouble();

            var axisStatus = smp[UTMSampleID.AxisStatus].ToUInt32();
            IsError=(axisStatus & (1u << 0)) == 1;  //该值的第0位表示是否有报错

            IsAuto=(axisStatus & (1u << 1)) == 1;  //该值的第1位表示是否自动

            var xx = Convert.ToString(axisStatus, 2);
            uint bits = (axisStatus >> 2) & 0b00000000000000000000000000000011; // 获取第二位和第三位
            switch (bits)
            {
                case 0b00:
                    RunType=URunType.Stop;
                    break;
                case 0b01:
                    RunType=URunType.Steping;
                    break;
                case 0b10:
                    RunType=URunType.OpenLooping;
                    break;
                default:
                    RunType=URunType.Undefined;
                    break;
            }
            bits = (axisStatus >> 4) & 0b00000000000000000000000000000011; // 获取第四位和第五位
            switch (bits)
            {
                case 0b00:
                    RunStatus=URunStatus.Hold;
                    break;
                case 0b01:
                    RunStatus=URunStatus.Advance;
                    break;
                case 0b10:
                    RunStatus=URunStatus.Recoil;
                    break;
                default:
                    RunStatus=URunStatus.Undefined;
                    break;
            }


            //UController.AddUValue(uValueObj);

            CurrentValue=uValueObj;
            //  }
            OnSampleEvent?.Invoke(uValueObj);
        }

        #region 步骤相关回调
        public event UStepEvent StepEvent;
        private void Ctrlloop_OnStepStartedEvent(UTMTop sender, int index, long deviceClock)
        {
            StepEvent?.Invoke(UStepEnum.Start, index);
        }

        private void Ctrlloop_OnStepFinishedEvent(UTMTop sender, int index, long deviceClock)
        {
            StepEvent?.Invoke(UStepEnum.End, index);
        }
        private void Ctrlloop_OnStepWaitingEvent(UTMTop sender, int index, long deviceClock)
        {
            StepEvent?.Invoke(UStepEnum.Waiting, index);
        }

        private void Ctrlloop_OnStepSendEvent(UTMTop sender, int index, long deviceClock)
        {
            StepEvent?.Invoke(UStepEnum.Send, index);
        }

        private void Ctrlloop_OnStepReplacedEvent(UTMTop sender, int index, long deviceClock)
        {
            StepEvent?.Invoke(UStepEnum.Replaced, index);
        }

        private void Ctrlloop_OnStepHoldedEvent(UTMTop sender, int index, long deviceClock)
        {
            StepEvent?.Invoke(UStepEnum.Holded, index);
        }

        private void Ctrlloop_OnStepDeletingEvent(UTMTop sender, int index, long deviceClock)
        {
            StepEvent?.Invoke(UStepEnum.Deleting, index);
        }

        private void Ctrlloop_OnStepCanceledEvent(UTMTop sender, int index, long deviceClock)
        {
            StepEvent?.Invoke(UStepEnum.Cancel, index);
        }

        private void Ctrlloop_OnStepAddedEvent(UTMTop sender, int index, long deviceClock)
        {
            StepEvent?.Invoke(UStepEnum.Add, index);
        }
        #endregion

        #region  循环相关回调
        public event ULoopEvent LoopEvent;
        private void Ctrlloop_OnLoopFinishedEvent(UTMTop sender, long deviceClock)
        {
            StepManager.IsStart=false;
            LoopEvent?.Invoke(ULoopEnum.End);
        }

        private void Ctrlloop_OnLoopStoppedEvent(UTMTop sender, long deviceClock)
        {
            LoopEvent?.Invoke(ULoopEnum.Stoped);
        }

        private void Ctrlloop_OnLoopExceptedEvent(UTMTop sender, UTMException except, long deviceClock)
        {
            LoopEvent?.Invoke(ULoopEnum.Excepted);
        }

        private void Ctrlloop_OnLoopStartedEvent(UTMTop sender, long deviceClock)
        {
            LoopEvent?.Invoke(ULoopEnum.Start);
        }



        #endregion

        /// <summary>
        /// 限位上限
        /// </summary>
        public float HiPosi { get; private set; } = 0;
        /// <summary>
        /// 限位下限
        /// </summary>
        public float LoPosi { get; private set; } = 0;

        /// <summary>
        /// 下发运行参数到轴中
        /// </summary>
        public void SendParams()
        {

            UTMPRMWNJ wnj = new UTMPRMWNJ();

            var axis = UController.ControlCoreSetting.AxisList.First(i => i.Id==Id);
            var axisNormal = UController.ControlNormalSetting.AxisNormalConfigList.First(i => i.Id==Id);

            wnj.PRMC.PRMCPWM.AMPL=axis.PwmAmpl;
            wnj.PRMC.PRMCPWM.B=axis.PwmB;
            wnj.PRMC.PRMCPWM.BASE=axis.PwmBase;
            wnj.PRMC.PRMCPWM.A=axis.PwmA;
            wnj.PRMC.PRMCPWM.DN=axis.PwmDn;
            wnj.PRMC.PRMCPWM.FREQ=axis.PwmFreq;
            wnj.PRMC.PRMCPWM.UP=axis.PwmUp;
            wnj.PRMC.PRMCPWM.MAX=axis.PwmMax;

            wnj.PRMC.PRMCCtrl.MAX=axis.CtrlMax;
            wnj.PRMC.PRMCCtrl.MAX_CNT=axis.CtrlMaxCnt;
            wnj.PRMC.PRMCCtrl.BACK=axis.CtrlBack;
            wnj.PRMC.PRMCCtrl.DIR=(byte)(axis.CtrlDir==true ? 1 : 0);
            wnj.PRMC.PRMCCtrl.MIDDLE=axis.CtrlMiddle;
            wnj.PRMC.PRMCCtrl.BACK2=axis.CtrlBack2;
            wnj.PRMC.PRMCCtrl.STOPDELAY=axis.CtrlStopDelay;
            wnj.PRMC.PRMCCtrl.UNLOADDELAY=axis.CtrlUnloadDelay;
            wnj.PRMC.PRMCCtrl.MIDDLE2=axis.CtrlMiddle2;
            wnj.PRMC.PRMCCtrl.ONCE_MAX=axis.CtrlOnceMax;
            wnj.PRMC.PRMCCtrl.ONCE_MIN=axis.CtrlOnceMin;
            wnj.PRMC.PRMCCtrl.OPEN=axis.CtrlOpen;
            wnj.PRMC.PRMCCtrl.UNLOADDELAY2=axis.CtrlUnloadDelay2;

            HiPosi=axis.CtrlHiPosi;
            LoPosi=axis.CtrlLoPosi;

            wnj.PRMC.PRMCSpec.KB_QSPD0=axis.SpecKbQspd0;
            wnj.PRMC.PRMCSpec.KB_QSPD1=axis.SpecKbQspd1;
            wnj.PRMC.PRMCSpec.KB_SSPD0=axis.SpecKbSspd0;
            wnj.PRMC.PRMCSpec.KB_SSPD1=axis.SpecKbSspd1;
            wnj.PRMC.PRMCSpec.PROTECT=axis.SpecProtect;

            wnj.PRMC.PRMCDevice.MAC=ConvertStringToByteArray(axis.Mac.Replace(":", ""));
            wnj.PRMC.PRMCDevice.SERIAL=axis.Serial;
            wnj.PRMC.PRMCDevice.BAUD=axis.Baud;
            wnj.PRMC.PRMCDevice.DESC=Name;

            var ipSp = axisNormal.Ip.Split('.').ToList();
            List<byte> ipBytes = new List<byte>();
            ipSp.ForEach(item => ipBytes.Add((byte)Convert.ToInt32(item)));
            wnj.PRMC.PRMCDevice.IP= convert(ipBytes.ToArray());
            wnj.PRMC.PRMCDevice.SEND_FREQ=(byte)axis.SendFreq;

            var x = utmTop.Commands.WriteParams(wnj, wnj.PRMC.PRMCPWM.Start, wnj.PRMC.PRMCPWM.Length);
            x = utmTop.Commands.WriteParams(wnj, wnj.PRMC.PRMCCtrl.Start, wnj.PRMC.PRMCCtrl.Length);
            x = utmTop.Commands.WriteParams(wnj, wnj.PRMC.PRMCSpec.Start, wnj.PRMC.PRMCSpec.Length);
            x = utmTop.Commands.WriteParams(wnj, wnj.PRMC.PRMCDevice.Start, wnj.PRMC.PRMCDevice.Length);
        }

        /// <summary>
        /// 连接（默认使用配置好的参数连接）        
        /// </summary>
        /// <param name="isWriteParams">连接成功后是否将配置参数写入参数到轴</param>
        public void Connect(bool isWriteParams = true)
        {
            var res = utmTop.Connect(ConnectStr, true);
            ResultJudge(res);

            if (isWriteParams)
            {
                SendParams();
                foreach (var item in ChannelList)
                {
                    item.SendUsedSensorParams();
                }
            }
        }



        /// <summary>
        /// 连接
        /// </summary>
        /// <param name="ip">ip地址</param>
        /// <param name="hostPort">主机端口号</param>
        /// <param name="devicePort">设备端口号</param>
        /// <param name="isWriteParams">连接成功后是否将配置参数写入参数到轴</param>
        public void Connect(string ip, int hostPort, int devicePort, bool isWriteParams = true)
        {
            ConnectStr= $"[Connect]Dll = EthernetLow.dll;Type=Host;IP={ip};HostPort={hostPort};DevicePort={devicePort};pbNewData=1;";
            var res = utmTop.Connect(ConnectStr);
            ResultJudge(res);

            SendParams();
            foreach (var item in ChannelList)
            {
                item.SendUsedSensorParams();
            }
        }


        public void KeepAlive(int? interval = null)
        {
            var res = utmTop.Commands.KeepAlive(interval==null ? 1000 : (uint)interval);
            ResultJudge(res);
        }

        /// <summary>
        /// 断开连接
        /// </summary>
        public void DisConnect()
        {
            var res = utmTop.Disconnect();
            ResultJudge(res);
        }

        #region 通用命令
        /// <summary>
        /// 获取报警代码
        /// </summary>
        /// <returns></returns>
        public (uint, string) GetError()
        {
            uint code = 0;
            UTMResult res = utmTop.Commands.GetError(ref code);
            ResultJudge(res);
            if (code==0)
                return (0, "");
            else
            {
                return (code, new UTMResult(code + 2000).Message);
            }
        }
        /// <summary>
        /// 清除报警
        /// </summary>
        public void ClearError()
        {
            var res = utmTop.Commands.ClearError();
            ResultJudge(res);
        }

        /// <summary>
        /// 设置开关量
        /// </summary>
        /// <param name="wClear"></param>
        /// <param name="wSet"></param>
        /// <param name="wNot"></param>
        public void SetSwitch(ushort wClear, ushort wSet, ushort wNot)
        {
            var res = utmTop.Commands.SetSwitch(wClear, wSet, wNot);
            ResultJudge(res);
        }
        #endregion

        #region 通用设置命令
        /// <summary>
        /// 设置pid系数
        /// </summary>
        public void SetPidCorr(float pid)
        {
            var res = utmTop.Commands.SetPIDCorr(0, pid);
            ResultJudge(res);
        }

        /// <summary>
        /// 进入/退出某种特权访问状态（张建已封装，不需要写）
        /// </summary>
        public void PrivateAccess() { }

        /// <summary>
        /// 读取万能机参数(暂时读取所有参数-可能会读不出来)
        /// </summary>
        public UTMPRMWNJ ReadParams()
        {
            UTMPRMWNJ prm = new UTMPRMWNJ();
            var res = utmTop.Commands.ReadParams(prm, prm.Start, prm.Length);
            ResultJudge(res);
            return prm;
        }
        /// <summary>
        /// 写入参数
        /// </summary>
        public void WriteParams()
        {

        }


        /// <summary>
        /// 读取特权参数
        /// </summary>
        public UTMPrivates ReadPrivateParams()
        {
            UTMPrivates prm = new UTMPrivates();
            var res = utmTop.Commands.ReadPrivates(prm, prm.Start, prm.Length);
            ResultJudge(res);
            return prm;
        }
        /// <summary>
        /// 写入特权参数
        /// </summary>
        public void WritePrivateParams(UTMPrivates prm)
        {
            var res = utmTop.Commands.WriteParams(prm, prm.Start, prm.Length);
            ResultJudge(res);
        }

        /// <summary>
        /// 读取PC管理区域参数
        /// </summary>
        /// <param name="addr">起始地址</param>
        /// <param name="len">长度</param>
        public byte[] ReadPcParams(int addr, int len)
        {
            byte[] prm = new byte[len];
            var res = utmTop.Commands.PCRead(prm, addr, len);
            ResultJudge(res);
            return prm;
        }

        /// <summary>
        /// 写入PC管理区域参数
        /// </summary>
        /// <param name="prm">内容</param>
        /// <param name="addr">起始地址</param>
        /// <param name="len">长度</param>
        public void WritePcParams(byte[] prm, int addr, int len)
        {
            var res = utmTop.Commands.PCWrite(prm, addr, len);
            ResultJudge(res);
        }

        /// <summary>
        /// 备份参数
        /// </summary>
        public void BackupParams()
        {
            var res = utmTop.Commands.BackupParams();
            ResultJudge(res);
        }
        /// <summary>
        /// 还原参数(没啥用，暂时不加)
        /// </summary>
        public void RestoreParams()
        {

        }

        /// <summary>
        /// 设备保护使能
        /// </summary>
        public void Protect(ushort wClear, ushort wSet, ushort wNot)
        {
            var res = utmTop.Commands.SetProtect(wClear, wSet, wNot);
            ResultJudge(res);
        }


        #endregion


        #region 位置调整
        /// <summary>
        /// 控制量复位
        /// </summary>
        public void OpenReset()
        {
            var res = utmTop.Commands.OpenReset();
            ResultJudge(res);
        }
        /// <summary>
        /// 开环控制
        /// </summary>
        /// <param name="open"></param>
        public void SendOpen(int open)
        {
            var res = utmTop.Commands.SendOpen(open);
            ResultJudge(res);
        }
        /// <summary>
        /// 开环控制
        /// </summary>
        /// <param name="open">控制量</param>
        /// <param name="execType">执行方式----0：定位开环  1：开环正向   2：开环负向   3：带反馈的定位开环</param>
        public void SendOpenEx(int open, int execType)
        {
            var res = utmTop.Commands.SendOpenEx(open, execType);
            ResultJudge(res);
        }
        #endregion


        #region 闭环控制
        /// <summary>
        /// 进程运行方向与运行方向有关
        /// </summary>
        /// <param name="dir">0：正向，1：负向</param>
        public void ForwardDir(byte dir)
        {
            var res = utmTop.Commands.ForwardDir(dir);
            ResultJudge(res);
        }

        /// <summary>
        /// 进入动态模式
        /// </summary>
        /// <param name="open">true：开启，false：关闭</param>
        public void DyncMode(bool open)
        {
            var res = utmTop.Commands.DyncMode(open);

            ResultJudge(res);
        }


        /// <summary>
        /// 更新目标值
        /// </summary>
        public void SetDest(UTMSetDest dest)
        {
            var res = utmTop.Commands.SetDest(dest);
            ResultJudge(res);
        }
        /// <summary>
        /// 更新目标值
        /// </summary>
        /// <param name="dests"></param>
        public void SetDest(UTMSetDest[] dests)
        {
            var res = utmTop.Commands.SetDest(dests);
            ResultJudge(res);
        }

        /// <summary>
        /// 设置复合命令(暂时不用)
        /// </summary>
        public void SetComposite()
        {

        }
        /// <summary>
        /// 同步时钟信号(暂时不做)
        /// </summary>
        public void SyncSignal()
        {

        }

        /// <summary>
        /// 发送步骤
        /// </summary>
        public void SendStep(UStep step)
        {
            UTMStep s = default;
            if (step is UStepSpeed stepSpeed)
            {
                s = ObjectHelper.Convert<UStepSpeed, UTMStepSpeed>(stepSpeed);
            }
            else if (step is UStepChlGear stepChlGear)
            {
                s = ObjectHelper.Convert<UStepChlGear, UTMStepChlGear>(stepChlGear);
            }
            else if (step is UStepDstGear stepDstGear)
            {
                s = ObjectHelper.Convert<UStepDstGear, UTMStepDstGear>(stepDstGear);
            }
            else if (step is UStepPeriod stepPeriod)
            {
                s = ObjectHelper.Convert<UStepPeriod, UTMStepPeriod>(stepPeriod);
            }
            var res = utmTop.Commands.SendStep(s);
            ResultJudge(res);
        }
        public void StepStop()
        {
            var res = utmTop.Commands.Stop();
            ResultJudge(res);
        }


        /// <summary>
        /// 开始运行（步骤流程）
        /// </summary>
        public void Start()
        {
            var res = utmTop.Ctrlloop.Start();
            ResultJudge(res);
        }
        /// <summary>
        /// 停止运行(步骤流程)
        /// </summary>
        public void Stop()
        {
            var res = utmTop.Ctrlloop.Stop();
            ResultJudge(res);

        }

        /// <summary>
        /// 跳转步骤
        /// </summary>
        /// <param name="stepIndex">步骤索引</param>
        /// <param name="wait">true：等待跳转  false：立即跳转</param>
        public void JumpStep(int stepIndex, bool wait)
        {
            var res = utmTop.Ctrlloop.JumpStep(stepIndex, wait);
            ResultJudge(res);
        }


        #endregion

        #region 采样设置   （对应Samples对象）
        public List<UTMSampleID> SampleConfigList { get; private set; } = new List<UTMSampleID>();
        /// <summary>
        /// 开始发送实时数据 （注：当下位机是老版本时，配置的SampleConfigList无效）
        /// </summary>
        public void SendStart()
        {
            SampleConfigList = new List<UTMSampleID>();

            var channelIdList = UController.ControlNormalSetting.SensorList
                .Where(i => i.IsUsed==true)
                .Select(i => i.ChannelId)
                .ToList();
            var channelList = UController.ControlCoreSetting.ChannelList
                .Where(i => channelIdList.Contains(i.Id))
                .OrderBy(i => i.Index)
                .Select(i => i.Index)
                .ToList();

            foreach (var item in channelIdList)
            {
                if (item==0)
                {
                    SampleConfigList.Add(UTMSampleID.ChnlAbsCode0);
                    SampleConfigList.Add(UTMSampleID.ChnlRelCode0);
                    SampleConfigList.Add(UTMSampleID.ChnlSpeed0);
                    SampleConfigList.Add(UTMSampleID.ChnlValue0);
                }
                else if (item==1)
                {
                    SampleConfigList.Add(UTMSampleID.ChnlAbsCode1);
                    SampleConfigList.Add(UTMSampleID.ChnlRelCode1);
                    SampleConfigList.Add(UTMSampleID.ChnlSpeed1);
                    SampleConfigList.Add(UTMSampleID.ChnlValue1);
                }
                else if (item==2)
                {
                    SampleConfigList.Add(UTMSampleID.ChnlAbsCode2);
                    SampleConfigList.Add(UTMSampleID.ChnlRelCode2);
                    SampleConfigList.Add(UTMSampleID.ChnlSpeed2);
                    SampleConfigList.Add(UTMSampleID.ChnlValue2);
                }
                else if (item==3)
                {
                    SampleConfigList.Add(UTMSampleID.ChnlAbsCode3);
                    SampleConfigList.Add(UTMSampleID.ChnlRelCode3);
                    SampleConfigList.Add(UTMSampleID.ChnlSpeed3);
                    SampleConfigList.Add(UTMSampleID.ChnlValue3);
                }
                else if (item==4)
                {
                    SampleConfigList.Add(UTMSampleID.ChnlAbsCode4);
                    SampleConfigList.Add(UTMSampleID.ChnlRelCode4);
                    SampleConfigList.Add(UTMSampleID.ChnlSpeed4);
                    SampleConfigList.Add(UTMSampleID.ChnlValue4);
                }
                else if (item==5)
                {
                    SampleConfigList.Add(UTMSampleID.ChnlAbsCode5);
                    SampleConfigList.Add(UTMSampleID.ChnlRelCode5);
                    SampleConfigList.Add(UTMSampleID.ChnlSpeed5);
                    SampleConfigList.Add(UTMSampleID.ChnlValue5);
                }
            }

            SampleConfigList.Add(UTMSampleID.AxisStatus);//uint32
            SampleConfigList.Add(UTMSampleID.AxisStepID);// uint32
            SampleConfigList.Add(UTMSampleID.DevRSwitchIn);//uint32
            SampleConfigList.Add(UTMSampleID.DevRSwitchOut);//uint32
            SampleConfigList.Add(UTMSampleID.DevRWSwitch);//uint32


            //            utmTop.Samples.StartSample(SampleConfigList.ToArray());
            var res = utmTop.Samples.StartSample();
            ResultJudge(res);
        }
        /// <summary>
        /// 停止发送实时数据
        /// </summary>
        public void SendStop()
        {
            var res = utmTop.Samples.StopSample();
            ResultJudge(res);
        }



        /// <summary>
        /// 设置采样上送频率(XMC动态控制器)，静态和动态的采样频率可以设置不同的频率
        /// </summary>
        /// <param name="freqStatic">静态采样频率</param>
        /// <param name="freqDynamic">动态采样频率</param>
        public void SetSendFreq(ushort freqStatic, ushort freqDynamic)
        {
            var res = utmTop.Samples.SetSendFreq(freqStatic, freqDynamic);

            ResultJudge(res);
        }

        /// <summary>
        /// 设置零点
        /// </summary>
        /// <param name="chnl">通道索引</param>
        /// <returns>通道当前的绝对码</returns>
        public int SetTare(byte chnl)
        {
            int tareCode = 0;
            var res = utmTop.Samples.SetTare(chnl, ref tareCode);
            ResultJudge(res);
            return tareCode;
        }

        /// <summary>
        /// 设置零点
        /// <paramref name="chnl">通道索引</paramref>
        /// <paramref name="tareCode">绝对码</paramref>
        /// </summary>
        public void SetTare(byte chnl, int tareCode)
        {
            var res = utmTop.Samples.SetTare(chnl, ref tareCode, true);
            ResultJudge(res);
        }

        /// <summary>
        /// 设置当前示值
        /// </summary>
        /// <param name="chnl">通道索引</param>
        /// <param name="value">值</param>
        /// <returns>零点码</returns>
        public int SendValue(byte chnl, float value)
        {
            var res = utmTop.Samples.SetValue(chnl, value, out int tareCode);
            ResultJudge(res);
            return tareCode;
        }
        /// <summary>
        /// 同步时钟
        /// </summary>
        public void SyncClock()
        {

        }
        /// <summary>
        /// 获得时长同步结果
        /// </summary>
        public void GetDuration()
        {
        }
        /// <summary>
        /// 设置（修正）时长
        /// </summary>
        public void SetDuration()
        {
        }
        /// <summary>
        /// 获得时钟信息
        /// </summary>
        public void GetClock()
        {
        }

        #endregion

        ~UAxis()
        {

        }

        #region 辅助方法 后面放到帮助类去
        private byte[] ConvertStringToByteArray(string str)
        {
            if (str.Length != 12)
                throw new ArgumentException("输入字符串长度必须为 12");

            byte[] byteArray = new byte[6];

            for (int i = 0; i < 6; i++)
            {
                // 每两个字符组合成一个字节
                string substring = str.Substring(i * 2, 2);
                byteArray[i] = Convert.ToByte(substring, 16); // 将十六进制字符串转换为字节
            }

            return byteArray;
        }

        private uint convert(byte[] bytes)
        {
            return (uint)((bytes[0] << 0) | (bytes[1] << 8) | (bytes[2] << 16) | (bytes[3] << 24));
        }
        #endregion
    }

    /// <summary>
    /// 步骤管理
    /// </summary>
    public class UStepManager
    {
        public bool IsStart { get; internal set; } = false;
        private UTMTop utmTop;
        public UStepManager(UTMTop utmTop)
        {
            this.utmTop=utmTop;
        }

        /// <summary>
        /// 现有步骤列表
        /// </summary>
       // public List<UTMStep> StepList { get; private set; }

        private List<UTMStep> stepList = new List<UTMStep>();
        public Dictionary<string, float> TagValueDic { get; private set; } = new Dictionary<string, float>();
        /// <summary>
        /// 传递配方对象
        /// </summary>
        /// <param name="formula"></param>
        /// <exception cref="Exception"></exception>
        public void SendFormula(Formula formula)
        {
            if (formula == null)
                throw new Exception("配方对象不能为空！");
            if (IsStart==true)
                throw new Exception("控制器正在运行，无法传递配方对象！");
            formula.Tags.ForEach(item =>
            {
                TagValueDic.Add(item.Name, 0);
            });

            var topControlSteps = formula.ControlSteps.Where(i => i.ParentId==null).ToList();
            stepList = loopAddStep(topControlSteps, 1);
        }

        private List<UTMStep> loopAddStep(List<ControlStep> controlSteps, int count)
        {
            List<UTMStep> steps = new List<UTMStep>();

            var loopStepList = controlSteps.Where(i => i.Mode==ControlMode.循环).ToList();
            Dictionary<int, List<ControlStep>> dic = new Dictionary<int, List<ControlStep>>();

            var partialStepList = new List<ControlStep>();
            controlSteps.ForEach(item =>
            {
                if (item.Mode!=ControlMode.循环)
                {
                    partialStepList.Add(item);
                }
                else
                {
                    if (partialStepList.Count>0)
                        steps.AddRange(getSteps(partialStepList, count));

                    partialStepList.Clear();
                    var childSteps = controlSteps.Where(i => i.ParentId==item.Id).ToList();
                    steps.AddRange(loopAddStep(childSteps, Convert.ToInt32(item.StepDetail.Count)*count));
                }
            });
            if (partialStepList.Count>0)
            {
                steps.AddRange(getSteps(partialStepList, count));
                partialStepList.Clear();
            }
            return steps;
        }
        private List<UTMStep> getSteps(List<ControlStep> items, int count)
        {
            List<UTMStep> stepList = new List<UTMStep>();
            for (int i = 0; i < count; i++)
            {
                items.ForEach(item =>
                {
                    stepList.Add(getStep(item));
                });
            }

            return stepList;
        }
        private UTMStep getStep(ControlStep item)
        {
            UTMStep step;
            if (item.Mode==ControlMode.目标跟随)
            {
                step=new UTMStepDstGear
                {
                    ID=0, //给业务逻辑使用,暂时还没用到                    
                    Base=item.StepDetail.Base,
                    ClutchType=item.StepDetail.ClutchType,
                    ClutchValue=item.StepDetail.ClutchValue,
                    LoadLevel=item.LoadLevel==true ? 'S' : 'W',
                    LoadType=(byte)UController.ControlCoreSetting.ChannelList.First(i => i.Id==item.StepDetail.ChannelId).Index,
                    Ratio=item.StepDetail.Ratio,
                };
            }
            else if (item.Mode==ControlMode.通道跟随)
            {
                var followChannel = UController.ControlCoreSetting.ChannelList.First(i => i.Id==item.StepDetail.FollowChannelId);
                step=new UTMStepChlGear
                {
                    ID=0,
                    Base=item.StepDetail.Base,
                    ClutchType=item.StepDetail.ClutchType,
                    ClutchValue= item.StepDetail.ClutchValue,
                    LoadLevel= item.LoadLevel==true ? 'S' : 'W',
                    LoadType=(byte)UController.ControlCoreSetting.ChannelList.First(i => i.Id==item.StepDetail.ChannelId).Index,
                    Axis=(byte)(UController.ControlNormalSetting.AxisNormalConfigList.First(i => i.Id==followChannel.AxisId).DevicePort-9999),//后面需要改成第一个轴的端口号减去该轴的端口号
                    Channel=(byte)followChannel.Index,
                    Ratio= item.StepDetail.Ratio
                };
            }
            else if (item.Mode==ControlMode.周期加载)
            {
                step=new UTMStepPeriod
                {
                    ID=0,
                    Duty=(byte)item.StepDetail.Duty,
                    LoadDir='O',
                    Amplitude=item.StepDetail.Amplitude,
                    Count=item.StepDetail.Count,
                    Frequency=item.StepDetail.Frequency,
                    Half=(byte)item.StepDetail.Half,
                    LoadLevel=item.LoadLevel==true ? 'S' : 'W',
                    LoadType=(byte)UController.ControlCoreSetting.ChannelList.First(i => i.Id==item.StepDetail.ChannelId).Index,
                    Phase=(byte)item.StepDetail.Phase,
                    SmoothValue1=(byte)item.StepDetail.SmoothValue,
                    Wave=(UTMStepWave)(Convert.ToInt16(item.StepDetail.Wave)),
                    Zero=item.StepDetail.Zero
                };
            }
            else
            {
                step=new UTMStepSpeed
                {
                    ID = 0,
                    LoadDir=item.StepDetail.LoadDir==0 ? 'O' : (item.StepDetail.LoadDir==1 ? 'P' : 'N'),
                    HoldTime=item.StepDetail.HoldTime,
                    HoldType=(byte)UController.ControlCoreSetting.ChannelList.First(i => i.Id==item.StepDetail.HoldChannelId).Index,
                    LoadLevel=item.LoadLevel==true ? 'S' : 'W',
                    LoadSpeed=item.StepDetail.LoadSpeed,
                    LoadType=(byte)UController.ControlCoreSetting.ChannelList.First(i => i.Id==item.StepDetail.ChannelId).Index,
                    SmoothValue=(byte)item.StepDetail.SmoothValue,
                    TargetProp=item.StepDetail.TargetProp==0 ? 'A' : 'R',
                    TargetType=(byte)UController.ControlCoreSetting.ChannelList.First(i => i.Id==item.StepDetail.TargetChannelId).Index,
                    TargetValue=item.StepDetail.TargetValue,
                };
            }
            return step;
        }

        public void UpdateStep(int stepIndex, UStep step)
        {
            if (step is UStepSpeed)
            {
                var stepSpeed = (UStepSpeed)step;
                var obj = ObjectHelper.Convert<UStepSpeed, UTMStepSpeed>(stepSpeed);
                utmTop.Ctrlloop.Steps.Replace(stepIndex, obj);
            }
        }

        public void AddStep(UStep step)
        {
            if (step is UStepSpeed)
            {
                var stepSpeed = (UStepSpeed)step;
                var obj = ObjectHelper.Convert<UStepSpeed, UTMStepSpeed>(stepSpeed);
                foreach (KeyValuePair<ushort, uint> kvp in stepSpeed.UInt32Dic)
                {
                    obj.AsUInt32[kvp.Key]= kvp.Value;
                }
                utmTop.Ctrlloop.Steps.Add(obj);
            }
            else if (step is UStepChlGear)
            {
                var stepChlGear = (UStepChlGear)step;
                var obj = ObjectHelper.Convert<UStepChlGear, UTMStepChlGear>(stepChlGear);
                utmTop.Ctrlloop.Steps.Add(obj);
            }
            else if (step is UStepPeriod)
            {
                var stepPeriod = (UStepPeriod)step;
                var obj = ObjectHelper.Convert<UStepPeriod, UTMStepPeriod>(stepPeriod);
                utmTop.Ctrlloop.Steps.Add(obj);
            }
        }
        public void RemoveStep(int stepIndex)
        {
            utmTop.Ctrlloop.Steps.Delete(stepIndex);
        }
        public void ClearStep()
        {
            utmTop.Ctrlloop.Steps.Clear();
        }
    }

    /// <summary>
    /// 通道跟随步骤
    /// </summary>
    public class UStepChlGear : UStep
    {
        /// <summary>
        /// 离合参数值
        /// </summary>
        public float ClutchValue { get; set; }
        /// <summary>
        /// 离合类型
        /// </summary>
        public uint ClutchType { get; set; }

        /// <summary>
        /// 跟随基数 跟随变化的基数，跟随值 = 目标通道值 * Ratio + Base
        /// </summary>
        public float Base { get; set; }

        /// <summary>
        ///   跟随比例 跟随变化的比例，跟随值 = 目标通道值 * Ratio + Base
        /// </summary>
        public float Ratio { get; set; }

        /// <summary>
        /// 跟随的通道
        /// </summary>
        public byte Channel { get; set; }

        /// <summary>
        /// 跟随的轴
        /// </summary>
        public byte Axis { get; set; }

        /// <summary>
        /// 控制方式(以哪一路通道进行加载)
        /// </summary>
        public byte LoadType { get; set; }
    }

    /// <summary>
    /// 目标跟随步骤
    /// </summary>
    public class UStepDstGear : UStep
    {

    }

    /// <summary>
    /// 周期加载步骤
    /// </summary>
    public class UStepPeriod : UStep
    {
        /// <summary>
        /// 振幅
        /// </summary>
        public float Amplitude { get; set; }
        /// <summary>
        /// 周期数
        /// </summary>
        public uint Count { get; set; }
        /// <summary>
        /// 占空比
        /// </summary>
        public byte Duty { get; set; }
        /// <summary>
        /// 频率
        /// </summary>
        public float Frequency { get; set; }
        /// <summary>
        /// 半波类型(0:不启用，1：启用半波，2：启用连续半波)
        /// </summary>
        public byte Half { get; set; }
        /// <summary>
        /// 加载方向 目前只能是‘O’
        /// </summary>
        public char LoadDir { get; set; }
        /// <summary>
        /// 控制方式 0x00~0x0F: 以哪一路通道进行“周期加载”
        /// </summary>
        public byte LoadType { get; set; }
        /// <summary>
        /// 相位角(0~255)
        /// </summary>
        public byte Phase { get; set; }
        /// <summary>
        /// 零点或速度均值
        /// </summary>
        public float Zero { get; set; }

        /// <summary>
        /// 波形
        /// </summary>
        public UStepWave Wave { get; set; }
    }

    /// <summary>
    /// 直线加载步骤
    /// </summary>
    public class UStepSpeed : UStep
    {
        public byte LoadType { get; set; }
        /// <summary>
        /// 频率和振幅过渡系数 0:不启用  1~255：过度系数值，由下位机自行解释-（周期加载步骤、速度加载步骤）
        /// </summary>
        public byte SmoothValue { get; set; }

        /// <summary>
        /// 保持时间-（速度加载步骤）
        /// </summary>
        public uint HoldTime { get; set; }

        /// <summary>
        /// 保持通道ID-(速度加载步骤）
        /// </summary>
        public byte HoldType { get; set; }

        /// <summary>
        /// 目标值-（速度加载步骤）
        /// </summary>
        public float TargetValue { get; set; }

        /// <summary>
        /// 目标属性-（速度加载步骤）  目标属性 'A':绝对目标 'R':相对目标
        /// </summary>
        public byte TargetProp { get; set; }

        /// <summary>
        /// 目标通道-(速度加载步骤)
        /// </summary>
        public byte TargetType { get; set; }

        /// <summary>
        /// 控制速度-（速度加载步骤）
        /// </summary>
        public float LoadSpeed { get; set; }

        /// <summary>
        /// 控制方向 0：'O'，1：'P'，2：'N'-（速度加载步骤）
        /// </summary>
        public char LoadDir { get; set; }
    }
    public class UStep
    {
        public char LoadLevel { get; set; }
        public byte Composite { get; set; }
        public byte ID { get; set; }

        /// <summary>
        /// 对应UTMStep AsUint32类，key代表索引，value代表值
        /// </summary>
        public Dictionary<ushort, uint> UInt32Dic { get; set; } = new Dictionary<ushort, uint>();
    }
}
