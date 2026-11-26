using DynamicMaster.Common.Adorners;
using DynamicMaster.Dtos;
using DynamicMaster.Models;
using EasyModbus;
using ImTools;
using Microsoft.Win32;
using Newtonsoft.Json;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using Prism.Services.Dialogs;
using SqlSugar.Extensions;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DynamicMaster.Common.Helper
{
    /// <summary>
    /// 扩展
    /// </summary>
    public static class ExtendHelper
    {
        #region Modbus

        [StructLayout(LayoutKind.Explicit)]
        private struct IntShortUnion
        {
            [FieldOffset(0)]
            public int intValue;

            [FieldOffset(0)]
            public short shortValue1;

            [FieldOffset(2)]
            public short shortValue2;
        }

        [StructLayout(LayoutKind.Explicit)]
        private struct FloatShortUnion
        {
            [FieldOffset(0)]
            public float floatValue;

            [FieldOffset(0)]
            public short shortValue1;

            [FieldOffset(2)]
            public short shortValue2;
        }

        //[StructLayout(LayoutKind.Explicit)]
        //private struct BitShortUnion
        //{
        //    [FieldOffset(0)]
        //    public PRMASwitch bitValue;

        //    [FieldOffset(0)]
        //    public short shortValue1;

        //    [FieldOffset(2)]
        //    public short shortValue2;
        //}

        private static void ConvertIntToShorts(int intValue, out short short1, out short short2)
        {
            IntShortUnion union = new IntShortUnion
            {
                intValue = intValue
            };
            short1 = union.shortValue1;
            short2 = union.shortValue2;
        }

        private static void ConvertFloatToShorts(float floatValue, out short short1, out short short2)
        {
            FloatShortUnion union = new FloatShortUnion
            {
                floatValue = floatValue
            };
            short1 = union.shortValue1;
            short2 = union.shortValue2;
        }
        //private static void ConvertBitToShorts(PRMASwitch bitValue, out short short1, out short short2)
        //{
        //    BitShortUnion union = new BitShortUnion
        //    {
        //        bitValue = bitValue
        //    };
        //    short1 = union.shortValue1;
        //    short2 = union.shortValue2;
        //}

        /// <summary>
        /// Modbus从机向保持寄存器中写入值
        /// </summary>
        /// <param name="ms">Modbus从机</param>
        /// <param name="address">地址</param>
        /// <param name="value">值</param>
        /// <returns></returns>
        public static bool WriteHoldingRegister(this ModbusServer ms, int address, float value)
        {
            try
            {
                ConvertFloatToShorts(value, out short short1, out short short2);
                ms.holdingRegisters[address] = short1;
                ms.holdingRegisters[address + 1] = short2;
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Modbus从机向保持寄存器中写入值
        /// </summary>
        /// <param name="ms">Modbus从机</param>
        /// <param name="address">地址</param>
        /// <param name="value">值</param>
        /// <returns></returns>
        public static bool WriteHoldingRegister(this ModbusServer ms, int address, int value)
        {
            try
            {
                ConvertIntToShorts(value, out short short1, out short short2);
                ms.holdingRegisters[address] = short1;
                ms.holdingRegisters[address + 1] = short2;
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Modbus从机向保持寄存器中写入值
        /// </summary>
        /// <param name="ms">Modbus从机</param>
        /// <param name="address">地址</param>
        /// <param name="value">值</param>
        /// <returns></returns>
        //public static bool WriteHoldingRegister(this ModbusServer ms, int address, PRMASwitch value)
        //{
        //    try
        //    {
        //        ConvertBitToShorts(value, out short short1, out short short2);
        //        ms.holdingRegisters[address] = short1;
        //        ms.holdingRegisters[address + 1] = short2;
        //        return true;
        //    }
        //    catch
        //    {
        //        return false;
        //    }
        //}

        /// <summary>
        /// Modbus从机读取保持寄存器中的值
        /// </summary>
        /// <param name="ms">Modbus从机</param>
        /// <param name="address">地址</param>
        /// <returns></returns>
        public static int ReadHoldingRegisterToInt(this ModbusServer ms, int address)
        {
            try
            {
                return ModbusClient.ConvertRegistersToInt(new int[] {
                    (ushort)ms.holdingRegisters[address],
                    (ushort)ms.holdingRegisters[address + 1]
                });
            }
            catch
            {
                return 0;
            }
        }

        /// <summary>
        /// Modbus从机读取保持寄存器中的值
        /// </summary>
        /// <param name="ms">Modbus从机</param>
        /// <param name="address">地址</param>
        /// <returns></returns>
        public static float ReadHoldingRegisterToFloat(this ModbusServer ms, int address)
        {
            try
            {
                return ModbusClient.ConvertRegistersToFloat(new int[] {
                    (ushort)ms.holdingRegisters[address],
                    (ushort)ms.holdingRegisters[address + 1]
                });
            }
            catch
            {
                return 0;
            }
        }

        /// <summary>
        /// 寄存器值转ASCII
        /// </summary>
        /// <param name="registers">寄存器值</param>
        /// <returns></returns>
        public static string RegistersToAsciiString(this ushort[] registers)
        {
            byte[] bytes = new byte[registers.Length * 2]; // 每个寄存器为16位，因此需要转换2个字节
            for (int i = 0; i < registers.Length; i++)
            {
                BitConverter.GetBytes(registers[i]).CopyTo(bytes, i * 2);
            }
            return Encoding.ASCII.GetString(bytes).TrimEnd('\0'); // 获取ASCII字符串并去除尾部的\0字符
        }

        /// <summary>
        /// Modbus从机读取保持寄存器中的值
        /// </summary>
        /// <param name="ms">Modbus从机</param>
        /// <param name="address">地址</param>
        /// <param name="length">长度</param>
        /// <returns></returns>
        public static string ReadHoldingRegisterToAscii(this ModbusServer ms, int address, int length = 32)
        {
            try
            {
                var registers = new ushort[length];
                for (int i = 0; i < length; i++)
                {
                    registers[i] = (ushort)ms.holdingRegisters[address + i];
                }
                return registers.RegistersToAsciiString();
            }
            catch
            {
                return "";
            }
        }

        #endregion

        /// <summary>
        /// ToString强化版
        /// </summary>
        /// <param name="obj">对象</param>
        /// <param name="defaultValue">为空时的默认值</param>
        /// <returns>对象转字符串的结果</returns>
        public static string ToStringEx(this object obj, string defaultValue = "")
        {
            return obj is null ? defaultValue : obj.ToString();
        }

        /// <summary>
        /// ConsoleWriteLine输出美化
        /// </summary>
        /// <param name="value">字符串</param>
        /// <param name="charValue">上下包裹的字符(默认-)</param>
        /// <returns></returns>
        public static void ToCwBeautify(this string value, char charValue = '-')
        {
            if (string.IsNullOrWhiteSpace(value)) return;
            Console.WriteLine("".PadLeft(value.Length, ' '));
            Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}]");
            Console.WriteLine("".PadLeft(value.Length, charValue));
            Console.WriteLine(value);
            Console.WriteLine("".PadLeft(value.Length, charValue));
            Console.WriteLine("".PadLeft(value.Length, ' '));
        }

        /// <summary>
        /// 获得指定元素的所有子元素(可视化树)
        /// </summary>
        /// <typeparam name="T">子控件类型</typeparam>
        /// <param name="obj">主控件(查找域)</param>
        /// <param name="ignoreHidden">是否忽略隐藏的控件</param>
        /// <returns></returns>
        public static List<T> FindChildrenByVisualTree<T>(this DependencyObject obj, bool ignoreHidden = true) where T : FrameworkElement
        {
            try
            {
                List<T> lst = new List<T>();
                for (int i = 0; i <= VisualTreeHelper.GetChildrenCount(obj) - 1; i++)
                {
                    DependencyObject child = VisualTreeHelper.GetChild(obj, i);
                    if (child is T item)
                    {
                        if (ignoreHidden && item.Visibility != Visibility.Visible) continue;
                        lst.Add(item);
                    }
                    lst.AddRange(FindChildrenByVisualTree<T>(child));
                }
                return lst;
            }
            catch (Exception)
            {
                return new List<T>();
            }
        }

        /// <summary>
        /// 获得指定元素的所有子元素(逻辑树)
        /// </summary>
        /// <typeparam name="T">子控件类型</typeparam>
        /// <param name="obj">主控件(查找域)</param>
        /// <param name="ignoreHidden">是否忽略隐藏的控件</param>
        /// <returns></returns>
        public static List<T> FindChildrenByLogicalTree<T>(this object obj, bool ignoreHidden = true) where T : FrameworkElement
        {
            try
            {
                List<T> lst = new List<T>();
                if (obj is DependencyObject dependencyObject)
                {
                    foreach (var child in LogicalTreeHelper.GetChildren(dependencyObject))
                    {
                        if (child is T item)
                        {
                            if (ignoreHidden && item.Visibility != Visibility.Visible) continue;
                            lst.Add(item);
                        }
                        lst.AddRange(FindChildrenByLogicalTree<T>(child));
                    }
                }
                else
                {
                    return lst;
                }
                return lst;
            }
            catch (Exception)
            {
                return new List<T>();
            }
        }

        /// <summary>
        /// 获取指定类型的父类控件
        /// </summary>
        /// <typeparam name="T">指定类型</typeparam>
        /// <param name="obj">起始控件</param>
        /// <returns></returns>
        public static List<T> FindParents<T>(this DependencyObject obj) where T : FrameworkElement
        {
            try
            {
                List<T> list = new List<T>();
                DependencyObject parent = VisualTreeHelper.GetParent(obj);
                if (parent is T item)
                {
                    return new List<T> { item };
                }
                else if (parent != null)
                {
                    List<T> parentOfParent = FindParents<T>(parent);
                    if (parentOfParent != null) list.AddRange(parentOfParent);
                }
                return list;
            }
            catch (Exception)
            {
                return new List<T>();
            }
        }

        /// <summary>
        /// 对象克隆
        /// </summary>
        /// <typeparam name="T">对象类型</typeparam>
        /// <param name="obj">对象</param>
        /// <returns></returns>
        public static T Clone<T>(this object obj)
        {
            return JsonConvert.DeserializeObject<T>(JsonConvert.SerializeObject(obj), new JsonSerializerSettings()
            {
                PreserveReferencesHandling = PreserveReferencesHandling.All
            });
        }

        /// <summary>
        /// 对象转Json
        /// </summary>
        /// <param name="obj">对象</param>
        /// <returns></returns>
        public static string ToJson(this object obj)
        {
            if (obj is null) return "";
            try
            {
                return JsonConvert.SerializeObject(obj);
            }
            catch { }
            return "";
        }

        /// <summary>
        /// Json转对象
        /// </summary>
        /// <param name="json">Json</param>
        /// <returns></returns>
        public static T ToObject<T>(this string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return Activator.CreateInstance<T>();
            try
            {
                return JsonConvert.DeserializeObject<T>(json);
            }
            catch { }
            return Activator.CreateInstance<T>();
        }

        /// <summary>
        /// 字符串转Brush
        /// </summary>
        /// <param name="color">字符串</param>
        /// <returns>转换失败则默认为透明色</returns>
        public static Brush ToBrush(this string color)
        {
            if (string.IsNullOrWhiteSpace(color)) return Brushes.Transparent;
            return (Brush)(new BrushConverter().ConvertFromString(color) ?? Brushes.Transparent);
        }

        /// <summary>
        /// MD5加密
        /// </summary>
        /// <param name="value">字符串</param>
        /// <param name="confound">混淆字符串</param>
        /// <returns></returns>
        public static string ToMd5(this string value, string confound = "singo")
        {
            StringBuilder sb = new StringBuilder();
            MD5 md5 = MD5.Create(); //实例化一个md5对像
            // 加密后是一个字节类型的数组，这里要注意编码UTF8/Unicode等的选择　
            byte[] s = md5.ComputeHash(Encoding.UTF8.GetBytes($"{value}{confound}"));
            // 通过使用循环，将字节类型的数组转换为字符串，此字符串是常规字符格式化所得
            foreach (var item in s)
            {
                // 将得到的字符串使用十六进制类型格式。格式后的字符是小写的字母，如果使用大写（X）则格式后的字符是大写字符 
                sb.Append(item.ToString("x2"));
            }
            return sb.ToString();
        }

        /// <summary>
        /// 获取App.Config配置文件中AppSettings节点下指定键对应的值
        /// </summary>
        /// <param name="key">键</param>
        /// <returns>对应的值</returns>
        public static string AppConfigValue(this string key)
        {
            return (ConfigurationManager.AppSettings[key] ?? "").ToLower();
        }

        /// <summary>
        /// 秒数转时分秒
        /// </summary>
        /// <param name="second">秒数</param>
        /// <param name="split">分隔符(默认:)</param>
        /// <returns></returns>
        public static string ToHMS(this double second, string split = ":")
        {
            int hour = (int)(second / 3600);
            int minute = (int)((second - 3600 * hour) / 60);
            double second2 = second - 3600 * hour - 60 * minute;
            string[] second3 = second2.ToString("f2").Split('.');
            return $"{hour.ToString().PadLeft(2, '0')}{split}{minute.ToString().PadLeft(2, '0')}{split}{second3[0].PadLeft(2, '0')}{(second3[1] == "00" ? "" : $".{second3[1]}")}";
        }

        /// <summary>
        /// 通用错误对象自动写入Log4Net日志
        /// </summary>
        /// <param name="aPResult">通用错误对象</param>
        /// <param name="hint">提示内容</param>
        public static void ToLog4Net(this object aPResult, string hint = "")
        {
            //Log4NetHelper.Error($"{hint}(Code:{aPResult.Code},{aPResult.Message})");
        }

        public delegate void AlertSureHandler();
        public delegate void AlertCancelHandler();
        /// <summary>
        /// 弹窗提示/确认
        /// </summary>
        /// <param name="content">提示内容</param>
        /// <param name="title">提示标题</param>
        /// <param name="onlyHint">是否仅提示</param>
        /// <param name="alertSureHandler">确认事件</param>
        /// <param name="alertCancelHandler">取消事件</param>
        public static void Alert(this IDialogService dialogService, string content, string title = "系统提示", bool onlyHint = true, AlertSureHandler alertSureHandler = null, AlertCancelHandler alertCancelHandler = null)
        {
            dialogService.ShowDialog("Alert", new DialogParameters {
                { "content", content },
                { "title", title },
                { "onlyHint", onlyHint }
            }, callback =>
            {
                if (callback.Result == ButtonResult.OK)
                {
                    alertSureHandler?.Invoke();
                }
                if (callback.Result == ButtonResult.Cancel)
                {
                    alertCancelHandler?.Invoke();
                }
            });
        }

        /// <summary>
        /// 写入CSV
        /// </summary>
        /// <param name="fileName">文件名</param>
        /// <param name="colNames">列名</param>
        /// <param name="lst">数据</param>
        /// <param name="productData">压装结果</param>
        public static void WriteCsv(this string fileName, List<string> colNames, List<Tuple<DateTime, double, double>> lst, ProductData productData)
        {
            if (lst.Count == 0) return;
            FileStream fs = new FileStream(fileName, FileMode.Create, FileAccess.Write);
            StreamWriter sw = new StreamWriter(fs, Encoding.UTF8);
            //压装结果
            //sw.WriteLine($"工位,产品编号,工艺文件,压装时间,节拍时间s,接触位置mm,终止位置mm,最大位置mm,终止压力{productData.LoadUnit},最大压力{productData.LoadUnit},压力单位,压装温度,质量判断");
            //sw.WriteLine($"{productData.StationText},{productData.Name},{productData.TechnologyTitle},{productData.CreateTime:yyyy-MM-dd HH:mm:ss},{productData.RunTime:0.0}s,{productData.ContactPosition:0.000}mm,{productData.EndPosition:0.000}mm,{productData.MaxPosition:0.000}mm,{productData.EndPressure:0.00}{productData.LoadUnit},{productData.MaxPressure:0.00}{productData.LoadUnit},{productData.LoadUnit},{productData.Temperature},{productData.ResultText}");
            //列名称
            sw.WriteLine(string.Join(",", colNames));
            //写出各行数据
            foreach (Tuple<DateTime, double, double> item in lst)
            {
                sw.WriteLine($"{item.Item1:yyyy-MM-dd HH:mm:ss.fff},{item.Item2},{item.Item3}");
            }
            sw.Close();
            fs.Close();
        }

        /// <summary>
        /// 根据模板导出带曲线的单条生产数据Excel
        /// </summary>
        /// <param name="path">Excel保存路径</param>
        /// <param name="tempPath">Excel模板路径</param>
        /// <param name="productData">生产数据</param>
        /// <param name="lst">曲线数据</param>
        /// <param name="deviceNo">设备编号</param>
        /// <returns></returns>
        public static bool ToExcelByTemp(this string path, string tempPath, ProductData productData, List<Tuple<DateTime, double, double>> lst, string deviceNo = "")
        {
            if (productData is null) return false;
            try
            {
                //构建字典
                //var loadFormat = "0.".PadRight(productData.LoadDigits + 2, '0');
                //var posiFormat = "0.".PadRight(productData.PosiDigits + 2, '0');
                double target = 0;
                //var steps = productData.Technology.TechnologyProcesses.OrderByDescending(m => m.Sort).ToArray();
                //if (steps.Length > 1)
                {
                    //目标扭力=工艺步骤中除回退步骤外的最后一步中的目标扭矩
                    //target = steps[1].LoadTarget;
                }
                var dict = new Dictionary<string, string>
                {
                { "{设备编号}", deviceNo },
                { "{产品编号}", productData.Number },
                { "{压装时间}", productData.CreateTime.ToString("yyyy-MM-dd HH:mm:ss") },
                //{ "{工艺名称}", productData.TechnologyTitle },
                //{ "{目标压力}", $"{target.ToString(loadFormat)}{productData.LoadUnit}" },
                //{ "{终止位移}", $"{productData.EndPosition.ToString(posiFormat)}mm" },
                //{ "{实际压力}", $"{productData.EndPressure.ToString(loadFormat)}{productData.LoadUnit}" },
                };
                using (var fs = new FileStream(tempPath, FileMode.Open))
                {
                    XSSFWorkbook workbook = new XSSFWorkbook(fs);
                    //生产数据
                    var sheet = workbook.GetSheetAt(0);
                    if (!(sheet is null))
                    {
                        for (int i = 0; i <= sheet.LastRowNum; i++)
                        {
                            IRow row = sheet.GetRow(i);
                            if (!(row is null))
                            {
                                for (int j = 0; j < row.LastCellNum; j++)
                                {
                                    ICell cell = row.GetCell(j);
                                    if (!(cell is null))
                                    {
                                        string cellValue = cell.ToString();
                                        MatchCollection match = new Regex(@"{.*?}").Matches(cellValue);
                                        if (match.Count > 0)
                                        {
                                            foreach (var item in match)
                                            {
                                                if (!(item is Match child)) continue;
                                                string value = child.Value;
                                                if (dict.ContainsKey(value))
                                                {
                                                    cellValue = cellValue.Replace(value, dict[value]);
                                                    cell.SetCellValue(cellValue);
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    //曲线数据
                    var sheet2 = workbook.GetSheetAt(1);
                    if (!(sheet2 is null))
                    {
                        for (int i = 1; i <= lst.Count; i++)
                        {
                            var item = lst[i - 1];
                            //创建行
                            IRow row = sheet2.GetRow(i) ?? sheet2.CreateRow(i);
                            //时间
                            ICell cell1 = row.GetCell(0) ?? row.CreateCell(0);
                            cell1.SetCellValue($"{item.Item1:yyyy-MM-dd HH:mm:ss}");
                            //角度
                            ICell cell2 = row.GetCell(1) ?? row.CreateCell(1);
                            cell2.SetCellType(CellType.Numeric);
                            //cell2.SetCellValue(Math.Round(item.Item3, productData.LoadDigits));
                            //扭矩
                            ICell cell3 = row.GetCell(2) ?? row.CreateCell(2);
                            cell3.SetCellType(CellType.Numeric);
                            //cell3.SetCellValue(Math.Round(item.Item2, productData.LoadDigits));
                        }
                    }
                    //保存成新的报告
                    string newPathDir = Path.GetDirectoryName(path);
                    if (!Directory.Exists(newPathDir))
                    {
                        Directory.CreateDirectory(newPathDir);
                    }
                    using (var fs2 = new FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite))
                    {
                        workbook.Write(fs2);
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Log4NetHelper.Error($"导出Excel失败：{ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 获取当前编号的下一个编号
        /// </summary>
        /// <param name="number">当前编号</param>
        /// <returns></returns>
        public static string NextNumber(this string number)
        {
            if (string.IsNullOrWhiteSpace(number)) return "1";
            List<char> chars = new List<char>();
            for (int i = number.Length - 1; i >= 0; i--)
            {
                if (!char.IsDigit(number[i])) break;
                chars.Insert(0, number[i]);
            }
            if (chars.Count == 0) return $"{number}1";
            return $"{number.Substring(0, number.Length - chars.Count)}{(Convert.ToInt32(string.Join("", chars)) + 1).ToString().PadLeft(chars.Count, '0')}";
        }

        /// <summary>
        /// 使用Key获取资源字典里的Value
        /// </summary>
        /// <param name="key">键</param>
        /// <returns></returns>
        public static object ToDictValue(this string key)
        {
            return Application.Current.TryFindResource(key);
        }

        /// <summary>
        /// 组装选择文件时的过滤类型字符串
        /// </summary>
        /// <param name="types">类型集合</param>
        /// <returns>过滤类型字符串</returns>
        public static string AssembleFilter(this string[] types)
        {
            return string.Join("|", types.Select(m => $"{m} files (*.{m})|*.{m}").ToList());
        }

        /// <summary>
        /// 将base64字符串转化为图片
        /// </summary>
        /// <param name="base64Str">base64字符串</param>
        /// <returns></returns>
        public static ImageSource ToImage(this string base64Str)
        {
            byte[] streamBase = Convert.FromBase64String(base64Str);
            BitmapImage bi = new BitmapImage();
            bi.BeginInit();
            bi.StreamSource = new MemoryStream(streamBase);
            bi.EndInit();
            return bi;
        }

        /// <summary>
        /// 根据压力校正公式获取校正后的值
        /// <see cref="ToCorrection"/>
        /// </summary>
        /// <param name="oldValue">原值</param>
        /// <param name="a">校正系数A</param>
        /// <param name="b">校正系数B</param>
        /// <param name="isReverse">是否反向计算</param>
        /// <returns></returns>
        public static double ToCorrection(this double oldValue, double a, double b, bool isReverse = false)
        {
            b = 0;
            if (isReverse)
            {
                if (a == 0) return 0;
                return (oldValue - b) / a;
            }
            return a * oldValue + b;
        }

        /// <summary>
        /// byte数组转IP
        /// </summary>
        /// <param name="bytes">数组</param>
        /// <returns></returns>
        public static string ToIp(this byte[] bytes)
        {
            if (bytes is null) return "";
            return string.Join(".", bytes);
        }

        /// <summary>
        /// IP转byte数组
        /// </summary>
        /// <param name="ip">IP</param>
        /// <returns></returns>
        public static byte[] ToIp(this string ip)
        {
            return ip.Split('.').Select(m => byte.TryParse(m, out byte n) ? n : byte.Parse("0")).ToArray();
        }

        /// <summary>
        /// byte数组转MAC地址
        /// </summary>
        /// <param name="bytes">数组</param>
        /// <returns></returns>
        public static string ToMac(this byte[] bytes)
        {
            return BitConverter.ToString(bytes).Replace("-", " ");
        }

        /// <summary>
        /// 开机自启动
        /// </summary>
        /// <param name="path">程序路径</param>
        /// <returns></returns>
        public static bool AutoStart(this string path)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(path) || !File.Exists(path)) return false;
                string strnewName = path.Substring(path.LastIndexOf("\\") + 1);//获取应用程序文件名，不包括路径
                RegistryKey registry = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", true);//检索指定的子项
                if (registry is null)//若指定的子项不存在
                {
                    //则创建指定的子项
                    registry = Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run");
                }
                registry.SetValue(strnewName, path);//设置该子项的新的“键值对”
                registry.Close();
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 取消开机自启动
        /// </summary>
        /// <param name="path">程序路径</param>
        /// <returns></returns>
        public static bool DisAutoStart(this string path)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(path) || !File.Exists(path)) return false;
                string strnewName = path.Substring(path.LastIndexOf("\\") + 1);//获取应用程序文件名，不包括路径
                RegistryKey registry = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", true);//检索指定的子项
                if (registry is null)//若指定的子项不存在
                {
                    //则创建指定的子项
                    registry = Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run");
                }
                registry.DeleteValue(strnewName, false);//删除指定“键名称”的键/值对
                registry.Close();
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 判断集合是否递增
        /// </summary>
        /// <typeparam name="T">集合类型</typeparam>
        /// <param name="collection">集合</param>
        /// <returns></returns>
        public static bool IsIncreasing<T>(this IEnumerable<T> collection) where T : IComparable<T>
        {
            using (var enumerator = collection.GetEnumerator())
            {
                if (!enumerator.MoveNext())
                {
                    return true; //空集合认定为递增
                }
                var previous = enumerator.Current;
                while (enumerator.MoveNext())
                {
                    var current = enumerator.Current;
                    if (current.CompareTo(previous) < 0)
                    {
                        return false; //发现递减就返回false
                    }
                    previous = current;
                }
            }
            return true; //所有比较都是递增的
        }

        /// <summary>
        /// 导出Excel(进度回调)
        /// </summary>
        /// <param name="schedule">已导出数量</param>
        public delegate void ToExcelScheduleHandler(int schedule);
        /// <summary>
        /// 导出Excel
        /// </summary>
        /// <param name="path">Excel保存路径</param>
        /// <param name="lst">数据源</param>
        /// <param name="colVis">列显示配置</param>
        /// <param name="toExcelScheduleHandler">导出Excel(进度回调)</param>
        /// <returns></returns>
        public static void ToExcel(this string path, List<ProductData> lst, ObservableCollection<ItemChecked> colVis = null, ToExcelScheduleHandler toExcelScheduleHandler = null)
        {
            if (lst is null || lst.Count == 0) return;
            try
            {
                using (var fs = new FileStream(path, FileMode.Create))
                {
                    XSSFWorkbook workbook = new XSSFWorkbook();
                    var sheet = workbook.CreateSheet(Path.GetFileNameWithoutExtension(path));
                    //首行
                    IRow row0 = sheet.GetRow(0) ?? sheet.CreateRow(0);
                    //所有列
                    string[] cols = new[] { "序号", "工位", "产品编号", "工艺文件", "压装时间", "节拍时间", "接触位置", "终止位置", "最大位置", "终止压力", "最大压力", "检测位置", "检测压力", "压装温度", "质量判断" };
                    foreach (var item in colVis)
                    {
                        if (item.IsChecked) continue;
                        //移除未勾选显示的列
                        cols = cols.Remove(item.Value);
                    }
                    //列
                    for (int i = 0; i < cols.Length; i++)
                    {
                        ICell col = row0.GetCell(i) ?? row0.CreateCell(i);
                        col.SetCellValue(cols[i]);
                    }
                    for (int i = 1; i <= lst.Count; i++)
                    {
                        //创建行
                        var item = lst[i - 1];
                        IRow row = sheet.GetRow(i) ?? sheet.CreateRow(i);
                        for (int ii = 0; ii < cols.Length; ii++)
                        {
                            ICell cell = row.GetCell(ii) ?? row.CreateCell(ii);
                            switch (cols[ii])
                            {
                                case "序号":
                                    cell.SetCellValue($"{i}");
                                    break;
                                case "工位":
                                    //cell.SetCellValue($"{item.StationText}");
                                    break;
                                case "产品编号":
                                    //cell.SetCellValue($"{item.Name}");
                                    break;
                                case "工艺文件":
                                    //cell.SetCellValue($"{item.TechnologyTitle}");
                                    break;
                                case "压装时间":
                                    cell.SetCellValue($"{item.CreateTime:yyyy-MM-dd HH:mm:ss}");
                                    break;
                                case "节拍时间"://运行时间
                                    //cell.SetCellValue($"{item.RunTime:0.0}s");
                                    break;
                                case "接触位置"://mm
                                    //cell.SetCellValue($"{item.ContactPosition:0.000}mm");
                                    break;
                                case "终止位置"://mm
                                    //cell.SetCellValue($"{item.EndPosition:0.000}mm");
                                    break;
                                case "最大位置"://mmk
                                    //cell.SetCellValue($"{item.MaxPosition:0.000}mm");
                                    break;
                                case "终止压力":
                                    //cell.SetCellValue($"{item.EndPressure:0.00}{item.LoadUnit}");
                                    break;
                                case "最大压力":
                                    //cell.SetCellValue($"{item.MaxPressure:0.00}{item.LoadUnit}");
                                    break;
                                case "压装温度":
                                    //cell.SetCellValue($"{item.Temperature:0.0}℃");
                                    break;
                                case "质量判断":
                                    //cell.SetCellValue($"{item.ResultText}");
                                    break;
                                case "检测位置":
                                    //cell.SetCellValue($"{item.DetectionDetail?.FirstOrDefault()?.DetectionDetailLine?.Point.X:0.000}mm");
                                    break;
                                case "检测压力":
                                    //cell.SetCellValue($"{item.DetectionDetail?.FirstOrDefault()?.DetectionDetailLine?.Point.Y:0.00}{item.LoadUnit}");
                                    break;
                            }
                        }
                        //更新进度
                        toExcelScheduleHandler.Invoke(i);
                    }
                    workbook.Write(fs);
                }
            }
            catch (Exception ex)
            {
                Log4NetHelper.Error($"导出Excel失败：{ex.Message}");
            }
        }

        #region 虚拟键盘

        /// <summary>
        /// 消息数据载体
        /// </summary>
        private struct COPYDATASTRUCT
        {
            public IntPtr dwData;  // 若发送较小数据可用此字段传输
            public int cbData;     // 发送数据的大小（以字节为单位）
            [MarshalAs(UnmanagedType.LPStr)]
            public string lpData;  // 发送数据
        }

        /// <summary>
        /// 当一个应用程序传递数据给另一个应用程序时发送此消息
        /// </summary>
        private static readonly int WM_COPYDATA = 0x004A;

        /// <summary>
        /// 查找窗口句柄
        /// </summary>
        /// <param name="lpClassName">类名</param>
        /// <param name="lpWindowName">窗口标题</param>
        /// <returns></returns>
        [DllImport("User32.dll", EntryPoint = "FindWindow")]
        private static extern int FindWindow(string lpClassName, string lpWindowName);

        /// <summary>
        /// 发送消息
        /// </summary>
        /// <param name="hWnd">发送窗口句柄</param>
        /// <param name="msg">发送的消息类型</param>
        /// <param name="wParam">附加消息,根据msg参数区分使用</param>
        /// <param name="lParam">发送数据</param>
        /// <returns></returns>
        [DllImport("User32.dll", EntryPoint = "SendMessage")]
        private static extern int SendMessage(int hWnd, int msg, int wParam, ref COPYDATASTRUCT lParam);

        /// <summary>
        /// 给虚拟键盘发送消息
        /// </summary>
        /// <param name="message">
        /// *3段,以空格分隔*
        /// <para>第一个是指示显示/隐藏(1/0) *该项如果为-1则结束程序</para>
        /// <para>第二个是指示类型(0=全键盘,1=数字键盘)</para>
        /// <para>第三个是指示显示坐标</para>
        /// </param>
        private static void SendMessage(string message)
        {
            int hWnd = FindWindow(null, "KeyboardDemo");
            COPYDATASTRUCT cds;
            cds.dwData = (IntPtr)0;
            cds.cbData = Encoding.Default.GetBytes(message).Length + 1;
            cds.lpData = message;
            // 发送
            var res = SendMessage(hWnd, WM_COPYDATA, 0, ref cds);
        }

        /// <summary>
        /// 显示虚拟键盘
        /// </summary>
        /// <param name="uIElement"></param>
        /// <returns></returns>
        public static int KbGotFocus(this FrameworkElement uIElement)
        {
            try
            {
                if (!(uIElement.FindParents<Window>().FirstOrDefault() is Window window)) return 0;
                Point point = uIElement.TransformToAncestor(window).Transform(new Point(0, 0));
                var showPoint = new Point(point.X + window.Left + 30, point.Y + window.Top + 40);
                if (false)
                {
                    //SendMessage($"1 {type} {showPoint.X},{showPoint.Y}");
                }
                else
                {
                    //Tag
                    //第一个参数 0=全键盘,1=数字键盘
                    //第二个参数 0=屏幕中央,1=屏幕下方中央,2=屏幕右边中央,3=屏幕左边中央
                    var param = new[] { 1, 2 };
                    if (!string.IsNullOrWhiteSpace(uIElement.Tag.ToStringEx()) && uIElement.Tag.ToStringEx().Contains(","))
                    {
                        param = uIElement.Tag.ToStringEx().Split(',').Select(m => m.ObjToInt()).ToArray();
                        if (param.Length != 2) param = new[] { 1, 2 };
                    }
                    SendMessage($"1 {param[0]} {param[1]}");
                }
            }
            catch (Exception ex)
            {
                Log4NetHelper.Error($"打开虚拟键盘失败：{ex.Message}");
            }
            return 0;
        }

        public static int StartKb()
        {
            string command = $"{AppDomain.CurrentDomain.BaseDirectory}KeyboardDemo.exe";
            // 使用Process启动cmd
            ProcessStartInfo startInfo = new ProcessStartInfo("cmd", $"/c \"{command}\"")
            {
                RedirectStandardOutput = true, // 重定向标准输出
                UseShellExecute = false, // 不使用系统外壳程序启动
                CreateNoWindow = true // 不创建新窗口
            };

            using (Process process = Process.Start(startInfo))
            {
                //using (StreamReader reader = process.StandardOutput)
                //{
                //    string result = reader.ReadToEnd(); // 读取标准输出流
                //    Console.WriteLine(result); // 打印结果
                //}
                return process.Handle.ToInt32();
            }
        }

        public static void KbLostFocus(this UIElement uIElement)
        {
            SendMessage($"0 0 0,0");
        }

        public static void StopKb()
        {
            SendMessage($"-1 0 0,0");
        }

        public static void KillKb()
        {
            string processName = "KeyboardDemo";
            if (Process.GetProcessesByName(processName).Length == 0) return;
            foreach (var process in Process.GetProcessesByName(processName))
            {
                try
                {
                    process.Kill(); //尝试关闭进程
                    process.WaitForExit(); //等待进程退出
                }
                catch (Exception ex)
                {
                    Log4NetHelper.Error($"无法关闭虚拟键盘：{ex.Message}");
                }
            }
        }

        #endregion

        /// <summary>
        /// 轴-读取寄存器值
        /// </summary>
        /// <param name="aPAxis">轴</param>
        /// <param name="address">寄存器地址</param>
        /// <returns></returns>
        public static float ReadRegisterToFloat(this object aPAxis, int address)
        {
            //if (aPAxis.ReadRegister((ushort)address, 2, out ushort[] value).Succeeded)
            //{
            //    return ModbusClient.ConvertRegistersToFloat(new int[] { value[1], value[0], });
            //}
            return 0;
        }

        /// <summary>
        /// 轴-读取寄存器值
        /// </summary>
        /// <param name="aPAxis">轴</param>
        /// <param name="address">寄存器地址</param>
        /// <param name="length">地址长度</param>
        /// <returns></returns>
        public static string ReadRegisterToAscii(this object aPAxis, int address, int length = 32)
        {
            //if (aPAxis.ReadRegister((ushort)address, (ushort)length, out byte[] values).Succeeded)
            //{
            //    return Encoding.ASCII.GetString(values).TrimEnd('\0');
            //}
            return "";
        }

        /// <summary>
        /// 轴-读取寄存器值
        /// </summary>
        /// <param name="aPAxis">轴</param>
        /// <param name="address">寄存器地址</param>
        /// <param name="length">地址长度</param>
        /// <returns></returns>
        public static int ReadRegisterToInt(this object aPAxis, int address, int length = 1)
        {
            //if (aPAxis.ReadRegister((ushort)address, (ushort)length, out ushort[] value).Succeeded)
            //{
            //    return length == 1 ? value[0] : ModbusClient.ConvertRegistersToInt(new int[] { value[1], value[0] });
            //}
            return 0;
        }

        /// <summary>
        /// 轴-写入寄存器值
        /// </summary>
        /// <param name="aPAxis">轴</param>
        /// <param name="address">寄存器地址</param>
        /// <param name="value">值</param>
        /// <param name="length">地址长度</param>
        /// <returns></returns>
        public static bool WriteRegister(this object aPAxis, int address, int value, int length = 1)
        {
            return true;
            //if (length == 1) return aPAxis.WriteRegister((ushort)address, new ushort[] { (ushort)value }).Succeeded;
            //else
            //{
            //    var values = ModbusClient.ConvertIntToRegisters(value);
            //    return aPAxis.WriteRegister((ushort)address, new ushort[] { (ushort)values[1], (ushort)values[0] }).Succeeded;
            //}
        }

        /// <summary>
        /// 轴-写入寄存器值
        /// </summary>
        /// <param name="aPAxis">轴</param>
        /// <param name="address">寄存器地址</param>
        /// <param name="value">值</param>
        /// <returns></returns>
        public static bool WriteRegister(this object aPAxis, int address, float value)
        {
            return true;
            //var values = ModbusClient.ConvertFloatToRegisters(value);
            //return aPAxis.WriteRegister((ushort)address, new ushort[] { (ushort)values[1], (ushort)values[0] }).Succeeded;
        }

        /// <summary>
        /// 重排序控件的间隙倍数
        /// </summary>
        private const double _spaceRate = 1;
        /// <summary>
        /// 重排列区域内的所有子控件
        /// </summary>
        /// <param name="sp">区域</param>
        /// <param name="index">欲拖放进的区域索引 -1：全新重排列</param>
        public static void RealignControls(this StackPanel sp, int index = -1)
        {
            for (int i = 0; i < sp.Children.Count; i++)
            {
                double bottom = 0;
                if (i == sp.Children.Count - 1)
                {
                    bottom = 10 * _spaceRate;
                    if (index == sp.Children.Count) bottom = 20 * _spaceRate;
                    else if (sp.Orientation == Orientation.Horizontal) bottom = 10;
                }
                if (!(sp.Children[i] is UserControl uc)) continue;
                if (sp.Orientation == Orientation.Vertical) uc.Margin = new Thickness(10, i == index ? 20 * _spaceRate : 10 * _spaceRate, 10, bottom);
                if (sp.Orientation == Orientation.Horizontal && sp.AllowDrop) uc.Margin = new Thickness(i == index ? 20 * _spaceRate : 10, 10 * _spaceRate, bottom, 10 * _spaceRate);
            }
        }

        /// <summary>
        /// 控件拖入结束
        /// </summary>
        /// <param name="sp">区域</param>
        /// <param name="point">拖放结束时的鼠标位置</param>
        /// <returns></returns>
        public static int DragOverEx(this StackPanel sp, Point point)
        {
            int curIndex = 0;
            foreach (UserControl uc in sp.Children)
            {
                var curPoint = VisualTreeHelper.GetOffset(uc);
                if (sp.Orientation == Orientation.Vertical && point.Y <= curPoint.Y) break;
                if (sp.Orientation == Orientation.Horizontal && point.X <= curPoint.X) break;
                curIndex++;
            }
            return curIndex;
        }

        /// <summary>
        /// 秒转时间(天时分秒)
        /// </summary>
        /// <param name="value">秒</param>
        /// <returns></returns>
        public static (int, int, int, int) SecondToTime(this int value)
        {
            var day = value / 86400;
            var hour = (value - day * 86400) / 3600;
            var minute = (value - day * 86400 - hour * 3600) / 60;
            var second = value - day * 86400 - hour * 3600 - minute * 60;
            return (day, hour, minute, second);
        }

        /// <summary>
        /// 秒转时间(天时分秒)
        /// </summary>
        /// <param name="value">秒</param>
        /// <returns></returns>
        public static (int, int, int, int) SecondToTime(this double value)
        {
            return Convert.ToInt32(value).SecondToTime();
        }

        /// <summary>
        /// 秒转时间(天时分秒)
        /// </summary>
        /// <param name="value">秒</param>
        /// <returns></returns>
        public static (int, int, int, int) SecondToTime(this float value)
        {
            return Convert.ToInt32(value).SecondToTime();
        }

        /// <summary>
        /// 补全时间显示(时分秒显示2位)
        /// </summary>
        /// <param name="value">时分秒数值</param>
        /// <returns></returns>
        public static string CompletionTime(this double value)
        {
            var values = value.ToString().Split('.');
            if (values.Length == 1) return values[0].PadLeft(2, '0');
            if (values.Length == 2) return $"{values[0].PadLeft(2, '0')}.{values[1]}";
            return value.ToString();
        }

        /// <summary>
        /// 补全时间显示(时分秒显示2位)
        /// </summary>
        /// <param name="value">时分秒数值</param>
        /// <returns></returns>
        public static string CompletionTime(this int value)
        {
            return Convert.ToDouble(value).CompletionTime();
        }

        /// <summary>
        /// 启用装饰器
        /// </summary>
        /// <param name="uc">控件</param>
        public static void EnableAdorner(this UserControl uc)
        {
            //移除装饰器
            uc.DisableAdorner();
            //启用装饰器
            AdornerLayer.GetAdornerLayer(uc).Add(new ControlAdorner(uc));
        }

        /// <summary>
        /// 移除装饰器
        /// </summary>
        /// <param name="uc">控件</param>
        public static void DisableAdorner(this UserControl uc)
        {
            //移除装饰器
            AdornerLayer layer = AdornerLayer.GetAdornerLayer(uc);
            if (layer is null) return;
            var arr = layer.GetAdorners(uc);//获取该控件上所有装饰器
            if (!(arr is null))
            {
                for (int i = 0; i < arr.Length; i++)
                {
                    layer.Remove(arr[i]);
                }
            }
        }
    }

    class PointEx
    {
        public double X { get; set; }
        public double Y { get; set; }
    }
}
