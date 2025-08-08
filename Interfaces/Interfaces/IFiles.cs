using Interfaces.Base;
using Interfaces.Helpers;
using Interfaces.ViewModels.FilesVM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.Interfaces
{
    public interface IFiles : ICoreBase
    {
        Task<PagedList<GetFilessWithPaginationViewModel>> GetWithPaginations(UserParam userParam);
        Task<SaveFilesViewModel> Add(SaveFilesViewModel model);
        Task<bool> Update(SaveFilesViewModel model, int id);
        Task<bool> Delete(int id);
        Task<bool> CheckNameExist(string name);
        Entities.Models.Files GetById(int id);
        Task<SaveFilesViewModel> GetDetailsById(int id);
    }
}
