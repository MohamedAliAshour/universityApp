using Entities.Models;
using Interfaces.Base;
using Interfaces.Helpers;
using Interfaces.Interfaces;
using Interfaces.ViewModels.GradVM;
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
    public class Gradervice : BaseService, IGrad
    {
        private DataContext _context;
        private ICoreBase _repoCore;

        public Gradervice(DataContext context, ICoreBase repoCore) : base(context)
        {
            _context = context;
            _repoCore = repoCore;
        }

        public async Task<List<GetGradsWithPaginationViewModel>> GetWithPaginations(UserParam userParam)
        {
            var model = await _context.Grads.ToListAsync();
            var grads = ObjectMapper.Mapper.Map<List<GetGradsWithPaginationViewModel>>(model);
            return grads;
        }

        public async Task<bool> Add(SaveGradViewModel model)
        {
            var grads = ObjectMapper.Mapper.Map<Grad>(model);
            _context.Add(grads);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> Update(SaveGradViewModel model, int id)
        {
            throw new NotImplementedException();
            //var item = GetById(id);
            //item.Name = model.Name;         

            //return await _repoCore.SaveAll();
        }

        public async Task<bool> Delete(int id)
        {
            var grads = GetById(id);
            _context.Remove(grads);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> CheckNameExist(string name)
        {
            throw new NotImplementedException();
            //return await _context.Grad.AnyAsync(c => c.Name == name || c.Name == name);
        }

        public Grad GetById(int id)
        {
            var grad = _context.Grads
              .FirstOrDefault(m => m.GradId == id);
            return grad;
        }

        public SaveGradViewModel GetDetailsById(int id)
        {
            var grads = GetById(id);
            var gra = ObjectMapper.Mapper.Map<SaveGradViewModel>(grads);
            return gra;

        }


    }
}
