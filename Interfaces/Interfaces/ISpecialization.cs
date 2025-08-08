using Interfaces.Base;
using Interfaces.Helpers;
using Interfaces.ViewModels.SpecializationVM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.Interfaces
{
    public interface ISpecialization : ICoreBase
    {
        Task<List<GetSpecializationsWithPaginationViewModel>> GetWithPaginations(UserParam userParam);
        Task<bool> Add(SaveSpecializationViewModel model);
        Task<bool> Update(SaveSpecializationViewModel model, int id);
        Task<bool> Delete(int id);
        Task<bool> CheckNameExist(string name);
        Entities.Models.Specialization GetById(int id);
        SaveSpecializationViewModel GetDetailsById(int id);
    }
}
