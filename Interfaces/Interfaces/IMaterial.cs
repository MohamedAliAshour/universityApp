using Interfaces.Base;
using Interfaces.Helpers;
using Interfaces.ViewModels.MaterialVM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.Interfaces
{
    public interface IMaterial : ICoreBase
    {
        Task<List<GetMaterialsWithPaginationViewModel>> GetWithPaginations(UserParam param);
        Task<bool> Add(SaveMaterialViewModel model);
        Task<bool> Update(SaveMaterialViewModel model, int id);
        Task<bool> Delete(int id);
        Task<bool> CheckNameExist(string name);
        Entities.Models.Material GetById(int id);
        SaveMaterialViewModel GetDetailsById(int id);
    }
}
