using AutoMapper;
using Entities.Models;
using Interfaces.Base;
using Interfaces.Helpers;
using Interfaces.Interfaces;
using Interfaces.ViewModels.GradVM;
using Interfaces.ViewModels.SpecializationVM;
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
    public class Specializationervice : BaseService, ISpecialization
    {
        private DataContext _context;
        private ICoreBase _repoCore;

        public Specializationervice(DataContext context, ICoreBase repoCore) : base(context)
        {
            _context = context;
            _repoCore = repoCore;
        }

        public async Task<List<GetSpecializationsWithPaginationViewModel>> GetWithPaginations(UserParam param)
        {
            var model = await _context.Specializations.ToListAsync();
            var specialization = ObjectMapper.Mapper.Map<List<GetSpecializationsWithPaginationViewModel>>(model);
            return specialization;
        }

        public async Task<bool> Add(SaveSpecializationViewModel model)
        {
            var specialization = ObjectMapper.Mapper.Map<Specialization>(model);
            _context.Add(specialization);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> Update(SaveSpecializationViewModel model, int id)
        {
            throw new NotImplementedException();
            //var item = GetById(id);
            //item.Name = model.Name;         

            //return await _repoCore.SaveAll();
        }

        public async Task<bool> Delete(int id)
        {
            var specialization = GetById(id);
            _context.Remove(specialization);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> CheckNameExist(string name)
        {
            throw new NotImplementedException();
        }

        public Specialization GetById(int id)
        {
            var specialization = _context.Specializations
              .FirstOrDefault(m => m.SpecializationId == id);
            return specialization;
        }

        public  SaveSpecializationViewModel GetDetailsById(int id)
        {
            var specialization = GetById(id);
            var special = ObjectMapper.Mapper.Map<SaveSpecializationViewModel>(specialization);
            return special;
        }



    }
}
