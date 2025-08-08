using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Entities.Models;
using Interfaces.Helpers;
using Interfaces.Interfaces;
using Interfaces.ViewModels.SpecializationVM;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Services.Model;

namespace universityApp.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class SpecializationsController : Controller
    {
        private readonly DataContext _context;

        private ISpecialization _repoISpecialization;

        public SpecializationsController(DataContext context, ISpecialization repoISpecialization)
        {
            _context = context;
            _repoISpecialization = repoISpecialization;
        }

        // GET: Specializations
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Index()
        {
            var specialization = await _repoISpecialization.GetWithPaginations(new UserParam());
            return View(specialization);
        }

        // GET: Specializations/Details/5
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var specialization = await _context.Specializations
                .FirstOrDefaultAsync(m => m.SpecializationId == id);
            if (specialization == null)
            {
                return NotFound();
            }

            return View(specialization);
        }

        // GET: Specializations/Create
        [Authorize(Roles = "SuperAdmin")]
        public IActionResult Create()
        {
            SaveSpecializationViewModel viewModel = new SaveSpecializationViewModel();  
            return View(viewModel);
        }

        // POST: Specializations/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("SpecializationId,Name,Valid")] SaveSpecializationViewModel specialization)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (await _repoISpecialization.Add(specialization))
                    {
                        return RedirectToAction(nameof(Index));
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("An error occurred while deleting a Grad entity.", ex);
                }
            }
            return View(specialization);
        }

        // GET: Specializations/Edit/5
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var specialization = await _context.Specializations.FindAsync(id);
            if (specialization == null)
            {
                return NotFound();
            }
            var SpecializationEntity = new SaveSpecializationViewModel
            {
                SpecializationId = specialization.SpecializationId,
                Name = specialization.Name,
                Valid = specialization.Valid
            };


            return View(SpecializationEntity);
        }

        // POST: Specializations/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("SpecializationId,Name,Valid")] SaveSpecializationViewModel specialization)
        {
            if (id != specialization.SpecializationId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var SpecializationEntity = new Specialization
                    {
                        SpecializationId = specialization.SpecializationId,
                        Name = specialization.Name,
                        Valid = specialization.Valid
                    };

                    _context.Update(SpecializationEntity);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SpecializationExists(specialization.SpecializationId))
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
            return View(specialization);
        }

        // GET: Specializations/Delete/5
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var specialization = _repoISpecialization.GetDetailsById(id.Value);


            if (specialization == null)
            {
                return NotFound();
            }

            return View(specialization);
        }

        // POST: Specializations/Delete/5
        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "SuperAdmin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var specialization = _repoISpecialization.GetDetailsById(id);

            try
            {
                if (await _repoISpecialization.Delete(id))
                    return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while deleting a Grad entity.", ex);
            }


            return View(specialization);
        }

        private bool SpecializationExists(int id)
        {
            return _context.Specializations.Any(e => e.SpecializationId == id);
        }
    }
}
