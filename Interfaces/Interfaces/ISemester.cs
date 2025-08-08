using Interfaces.Base;
using Interfaces.Helpers;
using Interfaces.ViewModels.SemesterVM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.Interfaces
{
    public interface ISemester : ICoreBase
    {
        Task<List<GetSemestersWithPaginationViewModel>> GetWithPaginations(UserParam userParam);
        Task<bool> Add(SaveSemesterViewModel model);
        Task<bool> Update(SaveSemesterViewModel model, int id);
        Task<bool> Delete(int id);
        Task<bool> CheckNameExist(string name);
        Entities.Models.Semester GetById(int id);
        SaveSemesterViewModel GetDetailsById(int id);
    }
}
