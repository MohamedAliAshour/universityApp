using Interfaces.Base;
using Interfaces.Helpers;
using Interfaces.ViewModels.GradVM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.Interfaces
{
    public interface IGrad : ICoreBase
    {
        Task<List<GetGradsWithPaginationViewModel>> GetWithPaginations(UserParam userParam);
        Task<bool> Add(SaveGradViewModel model);
        Task<bool> Update(SaveGradViewModel model, int id);
        Task<bool> Delete(int id);
        Task<bool> CheckNameExist(string name);
        Entities.Models.Grad GetById(int id);
        SaveGradViewModel GetDetailsById(int id);
    }
}
