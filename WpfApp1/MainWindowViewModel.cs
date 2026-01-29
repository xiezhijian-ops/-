using Prism.Services.Dialogs;
using Prism.Mvvm;
using Prism.Regions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Prism.Commands;
using System.Windows.Input;
using WpfApp1.Services;

using HslCommunication.ModBus;
using WpfApp1.Entities;

namespace WpfApp1
{
    /// <summary>
    /// 主窗口视图模型
    /// 负责处理主窗口的业务逻辑和界面交互
    /// </summary>
    public class MainWindowViewModel : BindableBase
    {
        // 区域管理器，用于管理不同区域的导航
        private readonly IRegionManager _regionManager;
        // 对话框服务，用于显示弹出对话框
        private readonly IDialogService _dialogService;
        // 柜子信息服务，用于获取和操作柜子数据
        private readonly ICabinetInfoService _cabinetInfoService;
        // 取消令牌源，用于取消后台任务
        private CancellationTokenSource cts = new CancellationTokenSource();

        // 静态用户名字段，用于跨视图共享用户信息
        private static string _username;

        // 静态属性变更事件，用于通知静态属性变化
        public static event EventHandler<PropertyChangedEventArgs> StaticPropertyChanged;

        // 静态用户名属性，支持属性变更通知
        public static string Username
        {
            get { return _username; }
            set
            {
                _username = value;
                // 触发静态属性变更事件
                StaticPropertyChanged?.Invoke(null, new PropertyChangedEventArgs(nameof(Username)));
            }
        }

        /// <summary>
        /// 构造函数，初始化服务和设备连接
        /// </summary>
        public MainWindowViewModel(IRegionManager regionManager, ICabinetInfoService cabinetInfoService, IDialogService dialogService)
        {
            // 注入依赖服务
            _regionManager = regionManager;
            _dialogService = dialogService;
            _cabinetInfoService = cabinetInfoService;

            // 初始化Modbus TCP客户端连接（已注释的服务器代码）
            //OverAllContext.modbusTcpServer = new ModbusTcpServer();
            //OverAllContext.modbusTcpServer.ServerStart(502, true);

            // 创建三个Modbus TCP客户端，连接到不同的设备
            OverAllContext.ModbusTcpLock = new ModbusTcpNet("192.168.1.102", 502);     // 锁控制设备
            OverAllContext.ModbusTcpStatusLight = new ModbusTcpNet("192.168.1.101", 502); // 状态灯设备
            OverAllContext.ModbusTcpDoor = new ModbusTcpNet("192.168.1.100", 502);     // 门控制设备

            // 设置默认用户名显示
            Username = "当前无登录账户";

            // 启动后台任务
            RefreshLight();          // 定期刷新指示灯状态
            RefreshIsTemperaturing(); // 定期刷新回温状态
        }

        /// <summary>
        /// 每30秒更新柜子指示灯信号
        /// 柜子空的时候不亮灯，回温中亮红灯，回温结束亮绿灯
        /// 遍历所有柜子的回温信息，根据状态写入灯的状态
        /// </summary>
        private void RefreshLight()
        {
            Task.Factory.StartNew(async () =>
            {
                // 后台循环任务
                while (!cts.IsCancellationRequested)
                {
                    try
                    {
                        // TODO: 优化方案 - 根据历史柜子操作记录来更新灯信号
                        // 获取所有柜子信息
                        List<CabinetInfoModel> cabinetInfoModelList = _cabinetInfoService.FindAllCabinetInfos();
                        if (cabinetInfoModelList == null || cabinetInfoModelList.Count == 0)
                        {
                            // 如果没有柜子信息，等待30秒后继续检查
                            await Task.Delay(30 * 1000);
                            continue;
                        }

                        // 遍历每个柜子，更新对应的指示灯
                        foreach (var cabinetInfoModel in cabinetInfoModelList)
                        {
                            // TODO: 如何熄灭灯 - 当前代码可能需要完善灯的关闭逻辑
                            if (cabinetInfoModel.IsNull)
                            {
                                // 柜子为空时关闭绿灯
                                await OverAllContext.ModbusTcpLock.WriteAsync(cabinetInfoModel.GreenLightAddress, false);
                            }
                            else
                            {
                                // 柜子不为空时根据回温状态控制指示灯
                                if (cabinetInfoModel.IsTemperaturing)
                                {
                                    // 回温中：打开红灯
                                    await OverAllContext.ModbusTcpLock.WriteAsync(cabinetInfoModel.RedLightAddress, true);
                                }
                                else
                                {
                                    // 回温结束：打开绿灯
                                    await OverAllContext.ModbusTcpLock.WriteAsync(cabinetInfoModel.GreenLightAddress, true);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // 异常处理：这里应该记录日志
                        // 实际项目中应添加日志记录
                    }

                    // 每30秒执行一次
                    await Task.Delay(30 * 1000);
                }
            }, cts.Token, TaskCreationOptions.LongRunning, TaskScheduler.Default);
        }

        /// <summary>
        /// 每30秒刷新回温状态
        /// 检查回温时间是否结束，更新柜子的回温状态
        /// </summary>
        private void RefreshIsTemperaturing()
        {
            Task.Factory.StartNew(async () =>
            {
                while (!cts.IsCancellationRequested)
                {
                    try
                    {
                        // 获取所有非空的柜子信息
                        List<CabinetInfoModel> cabinetInfoModelList = _cabinetInfoService.FindAllCabinetInfos()
                            .Where(p => !p.IsNull).ToList();

                        if (cabinetInfoModelList == null || cabinetInfoModelList.Count == 0)
                        {
                            await Task.Delay(30 * 1000);
                            continue;
                        }

                        // 检查每个柜子的回温状态
                        foreach (var cabinetInfoModel in cabinetInfoModelList)
                        {
                            // 如果柜子正在回温且当前时间已超过回温结束时间
                            if (cabinetInfoModel.IsTemperaturing && DateTime.Now >= cabinetInfoModel.TemperatureEndTime)
                            {
                                // 更新回温状态为结束
                                cabinetInfoModel.IsTemperaturing = false;
                            }
                        }

                        // 保存更新后的柜子信息
                        await _cabinetInfoService.EditCabinetInfoList(cabinetInfoModelList);
                    }
                    catch (Exception ex)
                    {
                        // 异常处理：这里应该记录日志
                    }

                    // 每30秒执行一次
                    await Task.Delay(30 * 1000);
                }
            }, cts.Token, TaskCreationOptions.LongRunning, TaskScheduler.Default);
        }

        // ============ 命令属性（界面按钮绑定的命令） ============

        /// <summary>
        /// 页面加载命令 - 页面加载时自动跳转到实时柜子界面
        /// </summary>
        public ICommand PageLoaded
        {
            get => new DelegateCommand(() =>
            {
                var region = _regionManager.Regions["MainRegion"];
                // 给region添加导航完成事件监听
                region.NavigationService.Navigated += OnNavigated;
                // 请求导航到登录记录视图
                _regionManager.Regions["MainRegion"].RequestNavigate("LoginRecordView");
            });
        }

        /// <summary>
        /// 参数设置命令 - 导航到参数设置界面
        /// </summary>
        public ICommand ParaSettingCommand
        {
            get => new DelegateCommand(() =>
            {
                // 创建导航参数，用于清除验证状态
                var parameters = new NavigationParameters { { "ClearValidation", true } };
                // 导航到参数设置视图
                _regionManager.RequestNavigate("MainRegion", "ParameterSettingView", parameters);
            });
        }

        /// <summary>
        /// 登录命令 - 导航到登录记录界面
        /// </summary>
        public ICommand LoginCommand
        {
            get => new DelegateCommand(() =>
            {
                NavigationParameters keyValuePairs = new NavigationParameters();
                _regionManager.Regions["MainRegion"].RequestNavigate("LoginRecordView", keyValuePairs);
            });
        }

        /// <summary>
        /// 回温命令 - 导航到回温操作界面
        /// </summary>
        public ICommand ChambrierenCommand
        {
            get => new DelegateCommand(() =>
            {
                NavigationParameters keyValuePairs = new NavigationParameters();
                _regionManager.Regions["MainRegion"].RequestNavigate("ChambrierenView", keyValuePairs);
            });
        }

        /// <summary>
        /// 操作命令 - 导航到机器操作界面
        /// </summary>
        public ICommand OperateCommand
        {
            get => new DelegateCommand(() =>
            {
                NavigationParameters keyValuePairs = new NavigationParameters();
                _regionManager.Regions["MainRegion"].RequestNavigate("OperateMachineView", keyValuePairs);
            });
        }

        /// <summary>
        /// 历史记录命令 - 导航到历史记录界面
        /// </summary>
        public ICommand HistoryCommand
        {
            get => new DelegateCommand(() =>
            {
                NavigationParameters keyValuePairs = new NavigationParameters();
                _regionManager.Regions["MainRegion"].RequestNavigate("HistoryRecordView", keyValuePairs);
            });
        }

        /// <summary>
        /// 报警命令 - 导航到当前柜子视图（原报警记录界面）
        /// </summary>
        public ICommand AlarmCommand
        {
            get => new DelegateCommand(() =>
            {
                NavigationParameters keyValuePairs = new NavigationParameters();
                // 原计划导航到报警记录界面，现在改为导航到当前柜子视图
                _regionManager.Regions["MainRegion"].RequestNavigate("CurrentCabinetView", keyValuePairs);
            });
        }

        /// <summary>
        /// 导航完成事件处理程序
        /// 检查导航条件，如果未登录则跳转到登录界面
        /// </summary>
        private void OnNavigated(object sender, RegionNavigationEventArgs e)
        {
            // 检查是否应该取消导航
            if (ShouldCancelNavigation(e.Uri))
            {
                // 强制跳转到登录记录视图
                NavigationParameters keyValuePairs = new NavigationParameters();
                _regionManager.Regions["MainRegion"].RequestNavigate("LoginRecordView", keyValuePairs);

                // 显示提示对话框
                _dialogService.ShowDialog("MessageView",
                    new DialogParameters() { { "Content", "请登录账户!" } },
                    null);
            }
        }

        /// <summary>
        /// 判断是否应该取消导航
        /// 规则：账号为空并且目标页面不是登录界面时，取消导航
        /// </summary>
        private bool ShouldCancelNavigation(Uri uri)
        {
            // 检查全局用户上下文和导航目标
            if (OverAllContext.User == null && !uri.OriginalString.Equals("LoginRecordView"))
            {
                return true; // 需要取消导航
            }
            return false; // 允许导航
        }
    }
}
