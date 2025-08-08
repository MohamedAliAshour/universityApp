using Entities.Models;
using Interfaces.Base;
using Interfaces.Helpers;
using Interfaces.Interfaces;
using Interfaces.ViewModels.GradVM;
using Interfaces.ViewModels.SemesterVM;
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
    public class Semesterervice : BaseService, ISemester
    {
        private DataContext _context;
        private ICoreBase _repoCore;

        public Semesterervice(DataContext context, ICoreBase repoCore) : base(context)
        {
            _context = context;
            _repoCore = repoCore;
        }

        public async Task<List<GetSemestersWithPaginationViewModel>> GetWithPaginations(UserParam param)
        {
            var model = await _context.Semesters.ToListAsync();

            var semester = ObjectMapper.Mapper.Map<List<GetSemestersWithPaginationViewModel>>(model);

            return semester;
        }

        public async Task<bool> Add(SaveSemesterViewModel model)
        {
            var semester = ObjectMapper.Mapper.Map<Semester>(model);
            _context.Add(semester);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> Update(SaveSemesterViewModel model, int id)
        {
            throw new NotImplementedException();
            //var item = GetById(id);
            //item.Name = model.Name;         

            //return await _repoCore.SaveAll();
        }

        public async Task<bool> Delete(int id)
        {
            var semester = GetById(id);
            _context.Remove(semester);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> CheckNameExist(string name)
        {
            throw new NotImplementedException();
            //return await _context.Semester.AnyAsync(c => c.Name == name || c.Name == name);
        }

        public Semester GetById(int id)
        {
            var semester = _context.Semesters
              .FirstOrDefault(m => m.SemesterId == id);
            return semester;
        }

        public SaveSemesterViewModel GetDetailsById(int id)
        {
            var semesters = GetById(id);
            var semest = ObjectMapper.Mapper.Map<SaveSemesterViewModel>(semesters);
            return semest;
        }

    }
}
