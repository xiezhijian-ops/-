using Prism.Commands;
using Prism.Mvvm;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using WpfApp1.Entities;
using WpfApp1.Services;

namespace WpfApp1.ViewModels
{
    internal class ParameterSettingViewModel:BindableBase
    {
        private readonly IChamParaService _chamParaService;
        private readonly ICabinetInfoService _cabinetInfoService;
        private readonly IDialogService _dialogService;

        public ParameterSettingViewModel(IChamParaService chamParaService, ICabinetInfoService cabinetInfoService, IDialogService dialogService)
        {
            _chamParaService = chamParaService;
            _cabinetInfoService = cabinetInfoService;
            _dialogService = dialogService;

            ChemicalPara = new ChemicalParaModel();
        }


        #region Property
        private ChemicalParaModel? chemicalPara;

        public ChemicalParaModel? ChemicalPara
        {
            get { return chemicalPara; }
            set { chemicalPara = value; RaisePropertyChanged(); }
        }

        private ObservableCollection<string> cabinets = new ObservableCollection<string>();

        public ObservableCollection<string> Cabinets
        {
            get { return cabinets; }
            set { cabinets = value; RaisePropertyChanged(); }
        }

        #endregion


        public ICommand AddCommand
        {
            get => new DelegateCommand(async () =>
            {
                ChemicalPara.IsUse = false;
                if (!ChemicalPara.IsValidated)
                {
                    ChemicalPara.IsFormValid = true;
                    _dialogService.ShowDialog("MessageView", new DialogParameters() { { "Content", "请检查输入项" } }, null);
                    return;
                }

                int ret = _chamParaService.AddPara(ChemicalPara);
                await RefreshCabinets();

                if (ret >= 0)
                {
                    _dialogService.ShowDialog("MessageView", new DialogParameters() { { "Content", "操作成功" } }, null);
                }
            });
        }

        public ICommand PageLoaded
        {
            get => new DelegateCommand(async () =>
            {
                await RefreshCabinets();
            });
        }
        
        public ICommand PageUnLoaded
        {
            get => new DelegateCommand(() =>
            {

            });
        }

        private async Task RefreshCabinets()
        {
            await Task.Run(() =>
            {
                List<CabinetInfoModel> cabinetInfoModels = _cabinetInfoService.FindAllCabinetInfos();

                Application.Current.Dispatcher.Invoke(() =>
                {
                    if (cabinetInfoModels.Count > 0)
                    {
                        Cabinets.Clear();
                        for (int i = 0; i < cabinetInfoModels.Count; i++)
                        {
                            if (cabinetInfoModels[i].IsNull)
                                Cabinets.Add(cabinetInfoModels[i].CabinetId.ToString());
                        }
                    }
                });

            });
        }

    }
}
