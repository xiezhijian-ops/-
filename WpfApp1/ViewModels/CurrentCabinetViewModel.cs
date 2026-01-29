using Prism.Mvvm;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using WpfApp1.Entities;
using WpfApp1.Services;

namespace WpfApp1.ViewModels
{
    public class CurrentCabinetViewModel:BindableBase
    {
        private readonly ICabinetInfoService _cabinetInfoService;
        private readonly IDialogService _dialogService;
        private CancellationTokenSource _cts = new CancellationTokenSource();
        private CancellationTokenSource _ctsRefresh = new CancellationTokenSource();

        public CurrentCabinetViewModel(ICabinetInfoService cabinetInfoService, IDialogService dialogService, CancellationTokenSource cts, CancellationTokenSource ctsResresh)
        {
            _cabinetInfoService = cabinetInfoService;
            _dialogService = dialogService;
            RefreshList();
            RefreshDateTime();
        }

        private ObservableCollection<Cabinfo> _dataList = new ObservableCollection<Cabinfo>();
        public ObservableCollection<Cabinfo> DataList
        {
            get { return _dataList; }
            set { _dataList = value; RaisePropertyChanged(); } 
        }


        private string _clock = string.Empty;
        public string Clock
        {
            get { return _clock; }
            set { _clock = value; RaisePropertyChanged(); }
        }


        private void RefreshDateTime()
        {
            Task.Run(async () =>
            {
                while (!_cts.IsCancellationRequested)
                {
                    await Task.Delay(1000);
                    if (Application.Current != null)
                    {
                        Application.Current.Dispatcher.Invoke(() =>
                        {
                            Clock = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                        });
                    }
                }
            }, _cts.Token);
        }


        private void RefreshList()
        {
            Task.Factory.StartNew(async () =>
            {
                while (!_ctsRefresh.IsCancellationRequested)
                {
                    try
                    {
                        List<CabinetInfoModel> lstInfoModels = _cabinetInfoService.FindAllCabinetInfos();
                        var group = lstInfoModels.GroupBy(x => x.PNCode);
                        if (group != null || group.Count() == 0)
                            continue;
                        Application.Current.Dispatcher.Invoke(() => { DataList.Clear(); });
                        List<Cabinfo> cabinfoList = new List<Cabinfo>();
                        foreach (var item in group)
                        {
                            Cabinfo cabinfo = new Cabinfo();
                            cabinfo.PNCode = item.Key;
                            foreach (var cabinetInfo in item)
                            {
                                if (cabinetInfo.IsTemperaturing)
                                    cabinfo.IsChambrieren++;
                                else
                                    cabinfo.Finished++;
                                cabinfo.ChemName = cabinetInfo.ChamName;
                            }
                            cabinfo.TotalCount = cabinfo.IsChambrieren + cabinfo.Finished;
                            cabinfoList.Add(cabinfo);
                        }


                        Application.Current.Dispatcher.Invoke(() =>
                        {
                            DataList = new ObservableCollection<Cabinfo>(cabinfoList);
                        });


                        foreach (var item in lstInfoModels)
                        {
                            if (item.IsNull) continue;

                            if (item.TemperatureEndTime<=DateTime.Now)
                            {
                                Application.Current.Dispatcher.Invoke(() =>
                                {
                                    _dialogService.ShowDialog("WarningView",
                                        new DialogParameters() { { "Text", $"机台码:{item.MachineId}结束回温!" } },
                                        null);
                                });
                            }

                            if (item.ExpirationDate <= DateTime.Now.AddDays(2) && OverAllContext.IsError)
                            {
                                DialogParameters keyValuePairs = new DialogParameters();
                                keyValuePairs.Add("ChemicalNum", item.ChamName);
                                keyValuePairs.Add("ExpirationTime", item.ExpirationDate);
                                keyValuePairs.Add("CabinetNum",item.ExpirationDate);
                                _dialogService.ShowDialog("ErrorView", keyValuePairs, null);
                            }
                        }

                        await Task.Delay(30 * 1000);
                    }
                    catch (Exception ex)
                    {

                        
                    }
                }
            },_ctsRefresh.Token, TaskCreationOptions.LongRunning,TaskScheduler.Default);
        }
    }


    public class Cabinfo : BindableBase
    {
        private string chemName;
        public string ChemName
        {
            get { return chemName; }
            set { chemName = value; RaisePropertyChanged(); }
        }

        private string pNCode;
        public string PNCode
        {
            get { return pNCode; }
            set { pNCode = value; RaisePropertyChanged(); }
        }


        private int finished;
        public int Finished
        {
            get { return finished; }
            set { finished = value; RaisePropertyChanged(); }
        }


        private int isChambrieren;
        public int IsChambrieren
        {
            get { return isChambrieren; }
            set { isChambrieren = value; RaisePropertyChanged(); }
        }

        private int totalCount;
        public int TotalCount
        {
            get { return totalCount; }
            set { totalCount = value; RaisePropertyChanged(); }
        }
    }
}
