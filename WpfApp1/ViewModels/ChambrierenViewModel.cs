using HslCommunication;
using Prism.Commands;
using Prism.Mvvm;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using WpfApp1.Entities;
using WpfApp1.Services;

namespace WpfApp1.ViewModels
{
    internal class ChambrierenViewModel : BindableBase

    {
        private readonly IChamParaService _chamParaService;
        private readonly ICabinetInfoService _cabinetInfoService;
        private readonly IDialogService _dialogService;
        private readonly IHistoryService _historyService;


        public ChambrierenViewModel(IChamParaService chamParaService, ICabinetInfoService cabinetInfoService, IDialogService dialogService, IHistoryService historyService)
        {
            _chamParaService = chamParaService;
            _cabinetInfoService = cabinetInfoService;
            _dialogService = dialogService;
            _historyService = historyService;
        }


        private string? pNCode;
        public string? PNCode
        {
            get { return pNCode; }
            set { pNCode = value; RaisePropertyChanged(); }
        }

        public string? serialNum;
        public string? SerialNum
        {
            get { return serialNum; }
            set { serialNum = value; RaisePropertyChanged(); }
        }

        public ICommand OpenCabinetCommand
        {
            get => new DelegateCommand(async () =>
            {
                try
                {
                    List<ChemicalParaModel> chemicalParaModels = _chamParaService.FindAllParas();

                    if (string.IsNullOrEmpty(PNCode) || string.IsNullOrEmpty(SerialNum))
                    {
                        _dialogService.ShowDialog("MessageView", new DialogParameters() { { "Content", "请输入工匠品料号和工匠品编号!" } }, null);
                        return;
                    }

                    if (chemicalParaModels == null || chemicalParaModels.Count == 0)
                    {
                        _dialogService.ShowDialog("MessageView", new DialogParameters() { { "Content", "请检查该工匠品有无设置参数!" } }, null);
                        return;
                    }

                    // 4. 根据输入的料号和编号，查询匹配的化学品参数
                    ChemicalParaModel? ChemicalParaModel = chemicalParaModels.Find(x => x.PNCode == PNCode && x.SerialNum == SerialNum);
                    if (ChemicalParaModel == null)
                    {
                        _dialogService.ShowDialog("MessageView", new DialogParameters() { { "Content", "请检查该工匠品有无设置参数!" } }, null);
                        return;
                    }

                    CabinetInfoModel? infoModel = _cabinetInfoService.FindCabinetInfoByCabinetCode(int.Parse(ChemicalParaModel.CabinetId));
                    if (infoModel == null)  // 未查询到机柜
                    {
                        _dialogService.ShowDialog("MessageView", new DialogParameters() { { "Content", "请检查该工匠品有无设置参数!" } }, null);
                        return;  // 终止命令执行
                    }

                    if (!infoModel.IsNull)
                    {
                        _dialogService.ShowDialog("MessageView", new DialogParameters() { { "Content", "该柜子正在使用中!" } }, null);
                        return;  // 终止命令执行
                    }

                    _dialogService.ShowDialog("MessageView", new DialogParameters() { { "Content", "开始回温" } }, null);


                    OverAllContext.ModbusTcpLock.WriteAsync(infoModel.LockAddress, true);
                    Thread.Sleep(200);
                    OverAllContext.ModbusTcpLock.WriteAsync(infoModel.LockAddress, false);


                    infoModel.ChamName = ChemicalParaModel.Name;
                    infoModel.PNCode = ChemicalParaModel.PNCode;
                    infoModel.MachineId = ChemicalParaModel.MachineId;
                    infoModel.IsNull = false;
                    infoModel.IsTemperaturing = true;
                    infoModel.TemperatureStartTime = DateTime.Now;
                    infoModel.TemperatureEndTime = DateTime.Now.AddHours(ChemicalParaModel.ReheatingTime);
                    infoModel.ExpirationDate = DateTime.Now.AddHours(ChemicalParaModel.ReheatingTime).AddDays(ChemicalParaModel.ExpirationDate);

                    _cabinetInfoService.EditCabinetInfo(infoModel);


                    HistoryModel historyModel = new HistoryModel();
                    historyModel.CabinetId = ChemicalParaModel.CabinetId;
                    historyModel.PNCode = ChemicalParaModel.PNCode;
                    historyModel.SerialNum = ChemicalParaModel.SerialNum;
                    historyModel.MachineId = ChemicalParaModel.MachineId;
                    historyModel.Name = ChemicalParaModel.Name;
                    historyModel.Message = "开始回温";
                    if (OverAllContext.User != null)
                    {
                        historyModel.Operater = OverAllContext.User.UserName;
                    }
                    historyModel.OpenCabinetTime = DateTime.Now;

                    _historyService.AddHistory(historyModel);

                    await Task.Run(async () =>
                    {
                        await Task.Delay(1000 * 60);
                        OperateResult<bool> operateResult = OverAllContext.ModbusTcpDoor.ReadBool(ChemicalParaModel.CabinetId);
                        var isOpen = operateResult.Content;
                        if (isOpen)
                        {
                            await OverAllContext.ModbusTcpLock.WriteAsync("27", true);
                        }
                    });


                }
                catch (Exception ex)
                {

                    _dialogService.ShowDialog("MessageView", new DialogParameters() { { "Content", $"出现异常，请联系开发人员。详情:{ex.ToString()}!" } }, null);
                }
            });
        }

    }
}
