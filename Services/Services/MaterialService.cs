using Entities.Models;
using Interfaces.Base;
using Interfaces.Helpers;
using Interfaces.Interfaces;
using Interfaces.ViewModels.GradVM;
using Interfaces.ViewModels.MaterialVM;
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
    public class Materialervice : BaseService, IMaterial
    {
        private DataContext _context;
        private ICoreBase _repoCore;

        public Materialervice(DataContext context, ICoreBase repoCore) : base(context)
        {
            _context = context;
            _repoCore = repoCore;
        }

        public async Task<List<GetMaterialsWithPaginationViewModel>> GetWithPaginations(UserParam param)
        {
            var model = await _context.Materials
                .Include(m => m.Grad)
                .Include(m => m.Specialization)
                .Include(m => m.Semester)
                .ToListAsync();
            var materials = ObjectMapper.Mapper.Map<List<GetMaterialsWithPaginationViewModel>>(model);
            return materials;
        }

        public async Task<bool> Add(SaveMaterialViewModel model)
        {
            var materials = ObjectMapper.Mapper.Map<Material>(model);

            // Ensure to set existing Grad, Semester, and Specialization by their IDs
            materials.Grad = await _context.Grads.FindAsync(model.GradId);
            materials.Semester = await _context.Semesters.FindAsync(model.SemesterId);
            materials.Specialization = await _context.Specializations.FindAsync(model.SpecializationId);

            _context.Add(materials);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> Update(SaveMaterialViewModel model, int id)
        {
            throw new NotImplementedException();
            //var item = GetById(id);
            //item.Name = model.Name;         

            //return await _repoCore.SaveAll();
        }


        public async Task<bool> CheckNameExist(string name)
        {
            throw new NotImplementedException();
            //return await _context.Material.AnyAsync(c => c.Name == name || c.Name == name);
        }

        public async Task<bool> Delete(int id)
        {
            var materials = GetById(id);
            _context.Remove(materials);
            return await _context.SaveChangesAsync() > 0;
        }


        public Material GetById(int id)
        {
            var materials =  _context.Materials
                .Include(m => m.Grad)
                .Include(m => m.Specialization)
                .Include(m => m.Semester)
                .FirstOrDefault(m => m.MaterialId == id);
            return materials;
        }

        public SaveMaterialViewModel GetDetailsById(int id)
        {
            var materials = GetById(id);
            var materia = ObjectMapper.Mapper.Map<SaveMaterialViewModel>(materials);
            return materia;
        }



    }
}
