using System;
using System.Collections.Generic;
using System.Linq;
using UTMTopCS.Model;
using UTMTopCS.Model.Config;
using UTMTopCS.Model.Other;

namespace UTMTopCS_Labview
{
    public class UTMTopCSLabview
    {
        private readonly UController _uController = new UController("core_setting.xml", "normal_setting.xml");
        public List<UAxis> Axises { get; set; } = new List<UAxis>();
        ////public ConcurrentQueue<UValueObj> QueueIv { get; set; } = new ConcurrentQueue<UValueObj>();
        //private readonly Random _random = new Random();

        // 1. 定义事件委托
        public delegate void DataReceivedEventHandler(UValueObj value);
        // 2. 声明事件
        public event DataReceivedEventHandler DataReceived;

        // 3. 定义事件委托
        public delegate void DataReceivedEventHandler2(ULoopEnum value);
        // 4. 声明事件
        public event DataReceivedEventHandler2 DataReceived2;

        // 5. 定义事件委托
        public delegate void DataReceivedEventHandler3(UStepEnum value, int index);
        // 6. 声明事件
        public event DataReceivedEventHandler3 DataReceived3;

        public bool Connect()
        {
            try
            {
                //连接控制器
                _uController.Connect();
                //获取轴列表
                Axises = _uController.AxisList;
                foreach (var axis in Axises)
                {
                    //开始上送数据
                    axis.SendStart();
                    //axis.SetSendFreq(100, 100);
                    //实时示值(回调)
                    axis.OnSampleEvent += (UValueObj uValueOb) =>
                    {
                        //将实时示值加入队列
                        //QueueIv.Enqueue(uValueOb);
                        //if (!(axis.ChannelList is null) && axis.ChannelList.Any())
                        {
                            //var channel = axis.ChannelList.First();
                            //var value = uValueOb.ChnlIndex2ValueDic[channel.Index].ChnlValue;
                            DataReceived?.Invoke(uValueOb);
                        }
                    };
                    //运行时回调
                    axis.LoopEvent +=  (ULoopEnum loopEnum) =>
                    {
                        //将实时示值加入队列
                        //QueueIv.Enqueue(uValueOb);
                        //if (!(axis.ChannelList is null) && axis.ChannelList.Any())
                        {
                            //var channel = axis.ChannelList.First();
                            //var value = uValueOb.ChnlIndex2ValueDic[channel.Index].ChnlValue;
                            DataReceived2?.Invoke(loopEnum);
                        }
                    };
                    axis.StepEvent += (UStepEnum stepEnum, int index) =>
                    {
                        DataReceived3?.Invoke(stepEnum, index);
                    };
                }
                return true;
            }
            catch (Exception ex)
            {
                Log4NetHelper.Error($"连接失败，{ex.Message}");
                return false;
            }
        }

        public long[] GetAxisIds()
        {
            try
            {
                return Axises.Select(m => m.Id).ToArray();
            }
            catch (Exception ex)
            {
                Log4NetHelper.Error($"获取轴ID失败，{ex.Message}");
            }
            return new long[0];
        }

        public double CurrentValue(int axisId = 0)
        {
            try
            {
                //var axis = Axises.FirstOrDefault();//m => m.Id == axisId
                //if (axis is null) return 0;
                //if (axis.ChannelList is null || !axis.ChannelList.Any()) return 0;
                //var channel = axis.ChannelList.First();
                //return axis.CurrentValue.ChnlIndex2ValueDic[channel.Index].ChnlValue;
                return 0;
            }
            catch (Exception ex)
            {
                Log4NetHelper.Error($"获取当前值失败，{ex.Message}");
                return 0;
            }

        }

        public bool SendStep(int axisId = 0, float speed = 0, float target = 0, bool nowDo = true)
        {
            try
            {
                var axis = Axises.FirstOrDefault(m => m.Id == axisId);
                if (axis is null) return false;
                if (axis.ChannelList is null || !axis.ChannelList.Any()) return false;
                axis.StepManager.ClearStep();
                //直线加载
                axis.StepManager.AddStep(new UStepSpeed
                {
                    ID = (byte)(axis.StepManager.TagValueDic.Count + 1),
                    LoadDir = 'O',
                    LoadLevel = nowDo ? 'I' : 'W',
                    LoadType = (byte)axis.ChannelList.First().Index,
                    HoldTime = 0,
                    HoldType = (byte)axis.ChannelList.First().Index,
                    TargetProp = (byte)'A',
                    TargetType = (byte)axis.ChannelList.First().Index,
                    LoadSpeed = speed,
                    TargetValue = target,
                });
                axis.Start();
                return true;
            }
            catch (Exception ex)
            {
                Log4NetHelper.Error($"步骤下发失败，{ex.Message}");
                return false;
            }
        }

        public bool StopStep(int axisId = 0)
        {
            try
            {
                var axis = Axises.FirstOrDefault(m => m.Id == axisId);
                if (axis is null) return false;
                axis.Stop();
                return true;
            }
            catch (Exception ex)
            {
                Log4NetHelper.Error($"停止步骤失败，{ex.Message}");
                return false;
            }
        }

        public bool Disconnect()
        {
            try
            {
                //断开连接
                _uController.Disconnect();
                return true;
            }
            catch (Exception ex)
            {
                Log4NetHelper.Error($"断开连接失败，{ex.Message}");
                return false;
            }
        }
    }
}
