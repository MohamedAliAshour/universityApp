using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Entities.Models;
using Interfaces.Helpers;
using Interfaces.Interfaces;
using Interfaces.ViewModels.MaterialVM;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Services.Model;

namespace universityApp.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class MaterialsController : Controller
    {
        private readonly DataContext _context;

        private IMaterial _repoIMaterial;

        public MaterialsController(DataContext context, IMaterial repoIMaterial)
        {
            _context = context;
            _repoIMaterial = repoIMaterial;
        }

        // GET: Materials
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Index()
        {
            var materials = await _repoIMaterial.GetWithPaginations(new UserParam());
            return View(materials);
        }

        // GET: Materials/Details/5
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var material = await _context.Materials
                .Include(m => m.Grad)
                .Include(m => m.Semester)
                .Include(m => m.Specialization)
                .FirstOrDefaultAsync(m => m.MaterialId == id);
            if (material == null)
            {
                return NotFound();
            }

            return View(material);
        }

        // GET: Materials/Create
        [Authorize(Roles = "SuperAdmin")]
        public IActionResult Create()
        {
            SaveMaterialViewModel viewModel = new SaveMaterialViewModel();
            ViewData["GradId"] = new SelectList(_context.Grads, "GradId", "Name");
            ViewData["SemesterId"] = new SelectList(_context.Semesters, "SemesterId", "Name");
            ViewData["SpecializationId"] = new SelectList(_context.Specializations, "SpecializationId", "Name");
            return View(viewModel);
        }

        // POST: Materials/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaterialId,Name,Valid,GradId,SemesterId,SpecializationId")] SaveMaterialViewModel material)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (await _repoIMaterial.Add(material))
                    {
                        return RedirectToAction(nameof(Index));
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("An error occurred while deleting a Grad entity.", ex);
                }
            }

            ViewData["GradId"] = new SelectList(_context.Grads, "GradId", "Name", material.GradId);
            ViewData["SemesterId"] = new SelectList(_context.Semesters, "SemesterId", "Name", material.SemesterId);
            ViewData["SpecializationId"] = new SelectList(_context.Specializations, "SpecializationId", "Name", material.SpecializationId);
            return View(material);
        }

        // GET: Materials/Edit/5
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var material = await _context.Materials.FindAsync(id);
            if (material == null)
            {
                return NotFound();
            }

            // Map the Material entity to SaveMaterialViewModel
            var viewModel = new SaveMaterialViewModel
            {
                MaterialId = material.MaterialId,
                Name = material.Name,
                Valid = material.Valid,
                GradId = material.GradId,
                SemesterId = material.SemesterId,
                SpecializationId = material.SpecializationId,
                // Add other properties as needed
            };

            ViewData["GradId"] = new SelectList(_context.Grads, "GradId", "Name", material.GradId);
            ViewData["SemesterId"] = new SelectList(_context.Semesters, "SemesterId", "Name", material.SemesterId);
            ViewData["SpecializationId"] = new SelectList(_context.Specializations, "SpecializationId", "Name", material.SpecializationId);
            return View(viewModel);
        }

        // POST: Materials/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaterialId,Name,Valid,GradId,SemesterId,SpecializationId")] SaveMaterialViewModel material)
        {
            if (id != material.MaterialId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var viewModel = new Material
                    {
                        MaterialId = material.MaterialId,
                        Name = material.Name,
                        Valid = material.Valid,
                        GradId = material.GradId,
                        SemesterId = material.SemesterId,
                        SpecializationId = material.SpecializationId,
                        // Add other properties as needed
                    };
                    _context.Update(viewModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MaterialExists(material.MaterialId))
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
            ViewData["GradId"] = new SelectList(_context.Grads, "GradId", "Name", material.GradId);
            ViewData["SemesterId"] = new SelectList(_context.Semesters, "SemesterId", "Name", material.SemesterId);
            ViewData["SpecializationId"] = new SelectList(_context.Specializations, "SpecializationId", "Name", material.SpecializationId);
            return View(material);
        }

        // GET: Materials/Delete/5
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var material = _repoIMaterial.GetDetailsById(id.Value);

            if (material == null)
            {
                return NotFound();
            }        

            return View(material);
        }

        // POST: Materials/Delete/5
        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "SuperAdmin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var material = _repoIMaterial.GetDetailsById(id);


            try
            {
                if (await _repoIMaterial.Delete(id))
                    return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while deleting a Grad entity.", ex);
            }


            return View(material);
        }

        private bool MaterialExists(int id)
        {
            return _context.Materials.Any(e => e.MaterialId == id);
        }
    }
}
