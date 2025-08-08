using Entities.Models;
using Interfaces.Base;
using Interfaces.Helpers;
using Interfaces.Interfaces;
using Interfaces.ViewModels.FilesVM;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Services.Base;
using Services.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Services
{
    public class Fileservice : BaseService, IFiles
    {
        //private readonly UserManager<UserSample> _userManager;
        private DataContext _context;
        private ICoreBase _repoCore;

        public Fileservice(DataContext context, ICoreBase repoCore) : base(context)
        {
            _context = context;
            _repoCore = repoCore;
        }

        //public async Task<PagedList<GetFilessWithPaginationViewModel>> GetWithPaginations(UserParam param)
        //{
        //    throw new NotImplementedException();
        //    //var items = _context.Files
        //    //    .Where(c => c.IsDelete == false)
        //    //    .Select(c => new GetFilessWithPaginationViewModel
        //    //    {
        //    //        Id = c.Id,
        //    //        Name = c.Name,
        //    //    })
        //    //    .OrderBy(c => c.Name)
        //    //    .AsQueryable();

        //    //if (!string.IsNullOrEmpty(param.Key))
        //    //{
        //    //    items = items.Where(c => c.Name.Contains(param.Key)
        //    //        || c.Name.Contains(param.Key));
        //    //}

        //    //return await PagedList<GetFilessWithPaginationViewModel>
        //    //    .CreateAsync(items, param.PageNumber, param.PageSize);
        //}

        public async Task<SaveFilesViewModel> Add(SaveFilesViewModel model)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> Update(SaveFilesViewModel model, int id)
        {
            throw new NotImplementedException();
            //var item = GetById(id);
            //item.Name = model.Name;         

            //return await _repoCore.SaveAll();
        }

        public async Task<bool> Delete(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> CheckNameExist(string name)
        {
            throw new NotImplementedException();
            //return await _context.Files.AnyAsync(c => c.Name == name || c.Name == name);
        }

        public Files GetById(int id)
        {
            var files = _context.Files
                .Include(m => m.Material)
                .FirstOrDefault(m => m.FilesId == id);

            return files;

            //throw new NotImplementedException();
            //return _context.Files.Where(i => i.Id == id)
            //   .FirstOrDefault();
        }

        public async Task<SaveFilesViewModel> GetDetailsById(int id)
        {
            var files = GetById(id);
            var fil = ObjectMapper.Mapper.Map<SaveFilesViewModel>(files);

            return fil;

            throw new NotImplementedException();
            //var model = GetById(id);
            //var item = ObjectMapper.Mapper.Map<SaveFilesViewModel>(model);
            //return item;
        }


        public async Task<PagedList<GetFilessWithPaginationViewModel>> GetWithPaginations(UserParam userParam)
        {
            //// Retrieve current user information
            //var user = await _userManager.GetUserAsync(HttpContext.User);
            //if (user == null)
            //{
            //    // Handle the case where user is not found (e.g., not logged in)
            //    return null; // or throw an exception / return an empty list, etc.
            //}

            //// Assuming user has properties for Grad and Specialization
            //var userGrad = user.Grad;
            //var userSpecialization = user.Specialization;

            var items = _context.Files
                    .Include(m => m.Material)
                    //.Where(m => m.Material.Semester.Valid == true) // Only include valid semesters
                    //.Where(m => m.Material.Grad.Name == userGrad && m.Material.Specialization.Name == userSpecialization) // Filter based on user's grad and specialization
                    .Select(c => new GetFilessWithPaginationViewModel
                    {
                        FilesId = c.FilesId,
                        Name = c.Name,
                        Description = c.Description,
                        FileYear = c.FileYear,
                        Material = c.Material,
                        MaterialName = c.Material.Name,
                        GradName = c.Material.Grad.Name,
                        Semester = c.Material.Semester.Name,
                        Specialization = c.Material.Specialization.Name
                    })
                    .OrderBy(c => c.Name)
                    .AsQueryable();


            if (!string.IsNullOrEmpty(userParam.Key))
            {
                //Search
                items = items.Where(c => c.Name.Contains(userParam.Key)
                    || c.Name.Contains(userParam.Key) || c.Description.Contains(userParam.Key) || c.MaterialName.Contains(userParam.Key)
                    || c.GradName.Contains(userParam.Key) || c.Semester.Contains(userParam.Key) || c.Specialization.Contains(userParam.Key)) ;
            }

            return await PagedList<GetFilessWithPaginationViewModel>
                .CreateAsync(items, userParam.PageNumber, userParam.PageSize);

            //throw new NotImplementedException();
        }
    }
}
