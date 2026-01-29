using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp1.Services;
using WpfApp1.Entities;
using WpfApp1.Repository;

namespace WpfApp1.Services.ServicesImpl
{
    public class HistoryService : IHistoryService
    {
        public int AddHistory(HistoryModel model)
        {
            int nRet = 0;
            using (JccRepository hc = new JccRepository())
            {
                try
                {
                    hc.Historys?.Add(model);
                    hc.SaveChanges();
                }
                catch (Exception ex)
                {
                }
            }
            ;
            return nRet;
        }


        public List<HistoryModel> FindAllHistorys()
        {
            List<HistoryModel> result = new List<HistoryModel>();
            using (JccRepository hc = new JccRepository())
            {
                try
                {
                    result = hc.Historys?.Select(r => r).ToList();
                }
                catch (Exception ex)
                {
                }
            }
            ;
            return result;
        }

        public HistoryModel FindHistoryById(string machinecode, string cabinetId)
        {
            HistoryModel result = new HistoryModel();
            using (JccRepository hc = new JccRepository())
            {
                try
                {
                    result = hc.Historys?.
                        Where(r => r.CabinetId == cabinetId && r.MachineId == machinecode).FirstOrDefault();
                }
                catch (Exception ex)
                {
                }
            }
            ;
            return result;
        }

        public HistoryModel FIndHistoryByTime(DateTime startTime, DateTime endTime)
        {
            HistoryModel result = new HistoryModel();
            using (JccRepository hc = new JccRepository())
            {
                try
                {
                    result = hc.Historys?.Where(r => r.OpenCabinetTime >= startTime && r.OpenCabinetTime <= endTime).FirstOrDefault();
                }
                catch (Exception ex)
                {
                }
            }
            ;
            return result;
        }
    }
}
