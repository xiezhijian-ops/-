using Prism.Ioc;
using Prism.Unity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using WpfApp1.Services;
using WpfApp1.Services.ServicesImpl;
using WpfApp1.ViewModels;
using WpfApp1.ViewModels.Dialogs;
using WpfApp1.Views;
using WpfApp1.Views.Dialogs;

namespace WpfApp1
{
    /// <summary>
    /// App.xaml 的交互逻辑
    /// </summary>
    public partial class App : PrismApplication
    {
        protected override Window CreateShell()
        {
            return Container.Resolve<MainWindow>();
        }

        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            containerRegistry.Register<IUserService, UserService>();
            containerRegistry.Register<IRoleService, RoleService>();
            containerRegistry.Register<IChamParaService, ChamParaService>();
            containerRegistry.Register<ICabinetInfoService, CabinetInfoService>();
            containerRegistry.Register<IHistoryService, HistoryService>();

            containerRegistry.RegisterForNavigation<MainWindow, MainWindowViewModel>();

           
            containerRegistry.RegisterForNavigation<LoginRecordView, LoginRecordViewModel>();
            containerRegistry.RegisterForNavigation<ParameterSettingView, ParameterSettingViewModel>();
            containerRegistry.RegisterForNavigation<OperateMachineView, OperateMachineViewModel>();
            containerRegistry.RegisterForNavigation<ChambrierenView, ChambrierenViewModel>();
            containerRegistry.RegisterForNavigation<HistoryRecordView, HistoryRecordViewModel>();
            containerRegistry.RegisterForNavigation<AlarmRecordView, AlarmRecordViewModel>();
            containerRegistry.RegisterForNavigation<CurrentCabinetView, CurrentCabinetViewModel>();
     

            containerRegistry.RegisterDialog<AddUserView, AddUserViewModel>();
            containerRegistry.RegisterDialog<MessageView, MessageViewModel>();
            containerRegistry.RegisterDialog<WarningView, WarningViewModel>();
            containerRegistry.RegisterDialog<ErrorView, ErrorViewModel>();
        }
    }
}
