using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp1.Entities;

namespace WpfApp1.Services
{
     public interface IChamParaService
    {
        List<ChemicalParaModel> FindAllParas();
        ChemicalParaModel FindParaById(int id);
        int AddPara(ChemicalParaModel para);
        int EditPara(ChemicalParaModel para);
        int DeletePara(int id);
    }
}
