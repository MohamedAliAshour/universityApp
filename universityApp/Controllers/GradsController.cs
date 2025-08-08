using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Entities.Models;
using Interfaces.Helpers;
using Interfaces.Interfaces;
using Interfaces.ViewModels.GradVM;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Services.Model;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace universityApp.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class GradsController : Controller
    {
        private readonly DataContext _context;
        private IGrad _repoIGrad;

        public GradsController(DataContext context, IGrad repoIGrad)
        {
            _context = context;
            _repoIGrad = repoIGrad;
        }

        // GET: Grads
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Index()
        {

            var Grads = await _repoIGrad.GetWithPaginations(new UserParam());
            return View(Grads);
        }

        // GET: Grads/Details/5
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var grad = await _context.Grads
                .FirstOrDefaultAsync(m => m.GradId == id);
            if (grad == null)
            {
                return NotFound();
            }

            return View(grad);
        }

        // GET: Grads/Create
        [Authorize(Roles = "SuperAdmin")]
        public IActionResult Create()
        {
            SaveGradViewModel saveGradViewModel = new SaveGradViewModel();
            return View(saveGradViewModel);
        }

        // POST: Grads/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("GradId,Name,Valid")] SaveGradViewModel gradEntity)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (await _repoIGrad.Add(gradEntity))
                    {
                        return RedirectToAction(nameof(Index));
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("An error occurred while deleting a Grad entity.", ex);
                }
            }
            return View(gradEntity);
        }

        // GET: Grads/Edit/5
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var grad = await _context.Grads.FindAsync(id);
            if (grad == null)
            {
                return NotFound();
            }

            var gradEntity = new SaveGradViewModel
            {
                GradId = grad.GradId,
                Name = grad.Name,
                Valid = grad.Valid
            };


            return View(gradEntity);
        }

        // POST: Grads/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("GradId,Name,Valid")] SaveGradViewModel grad)
        {
            if (id != grad.GradId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var gradEntity = new Grad
                    {
                        GradId = grad.GradId,
                        Name = grad.Name,
                        Valid = grad.Valid
                    };
                    _context.Update(gradEntity);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!GradExists(grad.GradId))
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
            return View(grad);
        }

        // GET: Grads/Delete/5
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var grad = _repoIGrad.GetDetailsById(id.Value);


            if (grad == null)
            {
                return NotFound();
            }

            return View(grad);
        }

        // POST: Grads/Delete/5
        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "SuperAdmin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var grad = _repoIGrad.GetDetailsById(id);

            try
            {
                if (await _repoIGrad.Delete(id))
                    return RedirectToAction(nameof(Index));
            }
            catch(Exception ex)
            {
                throw new Exception("An error occurred while deleting a Grad entity.", ex);
            }


            return View(grad);
        }

        private bool GradExists(int id)
        {
            return _context.Grads.Any(e => e.GradId == id);
        }
    }
}
