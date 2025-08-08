using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Entities.Models;
using Interfaces.Helpers;
using Interfaces.Interfaces;
using Interfaces.ViewModels.SemesterVM;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Services.Model;

namespace universityApp.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class SemestersController : Controller
    {
        private readonly DataContext _context;
        private ISemester _repoISemester;


        public SemestersController(DataContext context, ISemester repoISemester)
        {
            _context = context;
            _repoISemester = repoISemester;
        }

        // GET: Semesters
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Index()
        {
            var semesterViewModels = await _repoISemester.GetWithPaginations(new UserParam());

            return View(semesterViewModels);

           // return View(await _context.Semesters.ToListAsync());
        }

        // GET: Semesters/Details/5
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var semester = await _context.Semesters
                .FirstOrDefaultAsync(m => m.SemesterId == id);
            if (semester == null)
            {
                return NotFound();
            }

            return View(semester);
        }

        // GET: Semesters/Create
        [Authorize(Roles = "SuperAdmin")]
        public IActionResult Create()
        {
            SaveSemesterViewModel saveSemesterViewModel = new SaveSemesterViewModel();
            return View(saveSemesterViewModel);
        }

        // POST: Semesters/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("SemesterId,Name,Valid")] SaveSemesterViewModel semester)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (await _repoISemester.Add(semester))
                    {
                        return RedirectToAction(nameof(Index));
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("An error occurred while deleting a Grad entity.", ex);
                }
            }
            return View(semester);
        }

        // GET: Semesters/Edit/5
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var semester = await _context.Semesters.FindAsync(id);
            if (semester == null)
            {
                return NotFound();
            }
            var SemestereEntity = new SaveSemesterViewModel
            {
                SemesterId = semester.SemesterId,
                Name = semester.Name,
                Valid = semester.Valid
            };


            return View(SemestereEntity);
        }

        // POST: Semesters/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("SemesterId,Name,Valid")] SaveSemesterViewModel semester)
        {
            if (id != semester.SemesterId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var SemestereEntity = new Semester
                    {
                        SemesterId = semester.SemesterId,
                        Name = semester.Name,
                        Valid = semester.Valid
                    };


                    _context.Update(SemestereEntity);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SemesterExists(semester.SemesterId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(semester);
        }

        // GET: Semesters/Delete/5
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var SemestereEntity = _repoISemester.GetDetailsById(id.Value);
            if (SemestereEntity == null)
            {
                return NotFound();
            }

         
            return View(SemestereEntity);
        }

        // POST: Semesters/Delete/5
        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "SuperAdmin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var SemestereEntity = _repoISemester.GetDetailsById(id);


            try
            {
                if (await _repoISemester.Delete(id))
                    return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while deleting a Grad entity.", ex);
            }


            return View(SemestereEntity);
        }

        private bool SemesterExists(int id)
        {
            return _context.Semesters.Any(e => e.SemesterId == id);
        }
    }
}
