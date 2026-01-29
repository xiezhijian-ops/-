using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp1.Entities;

namespace WpfApp1.Services
{
    public interface IHistoryService
    {
        List<HistoryModel> FindAllHistorys();
        HistoryModel FindHistoryById(string machinecode,string cabinetId);

        HistoryModel FIndHistoryByTime(DateTime startTime, DateTime endTime);
        int AddHistory(HistoryModel model);
    }
}
