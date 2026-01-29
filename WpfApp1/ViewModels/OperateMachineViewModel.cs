using HslCommunication;
using Prism.Commands;
using Prism.Mvvm;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using WpfApp1.Entities;
using WpfApp1.Services;

namespace WpfApp1.ViewModels
{
    public class OperateMachineViewModel:BindableBase
    {
        private readonly ICabinetInfoService _cabinetInfoService;
        private readonly IChamParaService _chamParaService;
        private readonly IDialogService _dialogService;
        private readonly IHistoryService _historyService;

        public OperateMachineViewModel(ICabinetInfoService cabinetInfoService,
            IChamParaService chamParaService,
            IDialogService dialogService,
            IHistoryService historyService)
        {
            _cabinetInfoService = cabinetInfoService;
            _chamParaService = chamParaService;
            _dialogService = dialogService;
            _historyService = historyService;
        }

        private string? machineId;
        public string? MachineId
        {
            get { return machineId; }
            set { machineId = value; RaisePropertyChanged(); }
        }

        private string? count;
        public string? Count
        {
            get { return count; }
            set { count = value; RaisePropertyChanged(); }
        }


        public ICommand OpenCabinetCommand
        {
            get => new DelegateCommand(async () =>
            {
                try
                {
                    List<ChemicalParaModel> chemicalParaModels = _chamParaService.FindAllParas();
                    if (chemicalParaModels == null || chemicalParaModels.Count == 0)
                    {
                        _dialogService.ShowDialog("MessageView", new DialogParameters() { { "Content", "请先设置化学品参数" } }, null);

                    }


                    List<CabinetInfoModel> cabinetInfoModels = _cabinetInfoService.FindAllCabinetInfos();
                    if (string.IsNullOrEmpty(machineId) || string.IsNullOrEmpty(Count))
                    {
                        _dialogService.ShowDialog("MessageView", new DialogParameters() { { "Content", "请填写完整信息！" } }, null);
                        return;
                    }
                    
                    List<CabinetInfoModel> InfoModels = cabinetInfoModels.Where(x=>x.MachineId == machineId).ToList();
                    if(InfoModels.Count == 0)
                    {
                        _dialogService.ShowDialog("MessageView", new DialogParameters() { { "Content", "未查询到该批次工匠品" } }, null);
                        return ;
                    }


                    InfoModels = InfoModels.Where(P=>!P.IsTemperaturing).Take(int.Parse(count)).ToList();
                    if(InfoModels.Count<int.Parse(Count))
                    {
                        _dialogService.ShowDialog("MessageView", new DialogParameters() { { "Content", "柜子中没有这么多回温完成数量的该工匠品!" } }, null);
                        return;
                    }
                    else
                    {
                        _dialogService.ShowDialog("MessageView", new DialogParameters() { { "Content", "请取出工匠品!" } }, null);


                        foreach (var model in InfoModels)
                        {
                            OverAllContext.ModbusTcpLock.WriteAsync(model.LockAddress, true);
                            Thread.Sleep(200);
                            OverAllContext.ModbusTcpLock.WriteAsync(model.LockAddress,false);

                            string ChamName = model.ChamName;
                            string PNCode = model.PNCode;
                            string MachineId = model.MachineId;

                            model.ChamName = string .Empty;
                            model.PNCode = string.Empty;
                            model.MachineId = string.Empty;
                            model.IsTemperaturing = false;
                            model.IsNull = true;
                            model.TemperatureStartTime = DateTime.MinValue;
                            model.TemperatureEndTime = DateTime.MinValue;
                            model.ExpirationDate = DateTime.MinValue;

                            _cabinetInfoService.EditCabinetInfo(model);

                            HistoryModel historyModel = new HistoryModel();
                            historyModel.CabinetId = model.CabinetId.ToString();
                            historyModel.MachineId = MachineId;
                            historyModel.PNCode = PNCode;
                            historyModel.Name = ChamName;
                            historyModel.Message = "回温结束取出工匠品";
                            if (OverAllContext.User !=null)
                            {
                                historyModel.Operater = OverAllContext.User.UserName;

                            }
                            historyModel.OpenCabinetTime =  DateTime.Now;

                            _historyService.AddHistory(historyModel);

                        }

                        await Task.Run(async () =>
                        {
                            await Task.Delay(1000 * 60);
                            bool isExistOpen = false;

                            foreach (var model in InfoModels)
                            {
                                OperateResult<bool> operateResult = OverAllContext.ModbusTcpDoor.ReadBool(model.CabinetId.ToString());
                                var isOpen = operateResult.Content;
                                if (isOpen)
                                {
                                    isExistOpen = true;

                                }
                            }

                            if (isExistOpen)
                            {
                                await OverAllContext.ModbusTcpLock.WriteAsync("27", true);
                            }
                        });
                    }

                }
                catch (Exception ex)
                {
                    _dialogService.ShowDialog("MessageView",new DialogParameters() { { "Content", $"出现异常，请联系开发人员。详情:{ex.ToString()}!" } }, null);
                }
            });
        }

    }
}
