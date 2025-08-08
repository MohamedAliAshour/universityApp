using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Entities.Models;
using Interfaces.Helpers;
using Interfaces.Interfaces;
using Interfaces.ViewModels.FilesVM;
using Interfaces.ViewModels.GradVM;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Services.Model;

namespace universityApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class FilesController : Controller
    {
        private readonly DataContext _context;
        private IFiles _repoIFiles;

        private readonly string _fileDirectory = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");

        public FilesController(DataContext context, IFiles repoFiles)
        {
            _context = context;
            _repoIFiles = repoFiles;
        }

        // GET: Files
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
        {


            var Ifiles = await _repoIFiles.GetWithPaginations(new UserParam());

            return View(Ifiles);
            //return View(await universityAppContext.ToListAsync());
        }

        // GET: Files/Details/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }


            var files = await _repoIFiles.GetDetailsById(id.Value);

            if (files == null)
            {
                return NotFound();
            }

            var fil = ObjectMapper.Mapper.Map<GetFilesViewModel>(files);

            return View(fil);
        }

        // GET: Files/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            SaveFilesViewModel model = new SaveFilesViewModel();
            ViewData["MaterialId"] = new SelectList(_context.Materials, "MaterialId", "Name");
            return View(model);
        }

        // POST: Files/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FilesId,Name,Description,MaterialId,FileYear")] SaveFilesViewModel @file, IFormFile uploadedFile)
        {
            if (ModelState.IsValid)
            {
                if (uploadedFile != null && uploadedFile.Length > 0)
                {
                   

                    var randomFileName = Guid.NewGuid();


                    var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads", randomFileName.ToString());

                    // Check if a file with the same name already exists in the directory
                    if (System.IO.File.Exists(path))
                    {
                        // Add a model error if the file already exists
                        ModelState.AddModelError("Name", "اسم الملف موجود سابقا");
                        ViewData["MaterialId"] = new SelectList(_context.Materials, "MaterialId", "Name", @file.MaterialId);
                        return View(@file);
                    }

                    @file.Name = uploadedFile.FileName;

                    @file.FileGuid = randomFileName.ToString();


                    using (var stream = new FileStream(path, FileMode.Create))
                    {
                        await uploadedFile.CopyToAsync(stream);
                    }

                    //Assuming you have a FileName property in your File model
                }

                var saveFiles = new Files
                {
                    FilesId = @file.FilesId,
                    Name = @file.Name,
                    Description = @file.Description,
                    MaterialId = @file.MaterialId,
                    FileYear = @file.FileYear,
                    FileGuid = @file.FileGuid
                };

                _context.Add(saveFiles);
                await _context.SaveChangesAsync();

                // Set TempData to show a success message
                TempData["SuccessMessage"] = "تم رفع الملف بنجاح";

                return RedirectToAction(nameof(Index));
            }
            ViewData["MaterialId"] = new SelectList(_context.Materials, "MaterialId", "Name", @file.MaterialId);
            return View(@file);
        }

        // GET: Files/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Fetch the file from the database with FileGuid as a string
            var file = await _context.Files
                .Include(f => f.Material)
                .Where(f => f.FilesId == id).FirstOrDefaultAsync();

            if (@file == null)
            {
                return NotFound();
            }


            var viewModel = new SaveFilesViewModel
            {
                FilesId = file.FilesId,
                Name = file.Name,
                Description = file.Description,
                MaterialId = file.MaterialId,
                FileYear = @file.FileYear,
                FileGuid = file.FileGuid, 

            };
            ViewData["MaterialId"] = new SelectList(_context.Materials, "MaterialId", "Name", @file.MaterialId);
            return View(viewModel);

        }

        // POST: Files/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("FilesId,Name,Description,MaterialId,FileYear")] SaveFilesViewModel @file, IFormFile uploadedFile)
        {
            if (id != @file.FilesId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var files = await _context.Files.FindAsync(id);

                    if (files == null)
                    {
                        return NotFound();
                    }

                    // Update file properties
                    files.Name = @file.Name;
                    files.Description = @file.Description;
                    files.MaterialId = @file.MaterialId;
                

                    // Handle file upload if necessary
                    if (uploadedFile != null && uploadedFile.Length > 0)
                    {
                        // Implement file handling logic
                    }

                    _context.Update(file);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FileExists(@file.FilesId))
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



            ViewData["MaterialId"] = new SelectList(_context.Materials, "MaterialId", "Name", @file.MaterialId);

            return View(@file);

        }

        // GET: Files/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? filesId)
        {
            if (filesId == null)
            {
                return NotFound();
            }

            var file = await _context.Files
                .Include(m => m.Material)
                .FirstOrDefaultAsync(m => m.FilesId == filesId);
            if (file == null)
            {
                return NotFound();
            }

            // Map the Files entity to SaveFilesViewModel
            var saveFilesViewModel = new SaveFilesViewModel
            {
                FilesId = file.FilesId,
                Name = file.Name,
                Description = file.Description,
                Material = file.Material,
                //Material = file.Material // If Material is a complex object, consider mapping relevant properties
            };

            return View(saveFilesViewModel);
        }

        // POST: Files/Delete/5
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int filesId)
        {
            try
            {
                // Retrieve the file to be deleted based on the provided file ID
                var fileToDelete = await _context.Files.FindAsync(filesId);

                if (fileToDelete == null)
                {
                    return NotFound("File not found.");
                }

                // Construct the file path using the FileGuid and the directory
                var filePath = Path.Combine(_fileDirectory, fileToDelete.FileGuid.ToString());

                // Check if the file exists and delete it from the file system
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }

                // Remove the file entry from the database
                _context.Files.Remove(fileToDelete);

                // Save changes to the database
                await _context.SaveChangesAsync();

                // Set TempData to show a success message
                TempData["SuccessDelete"] = "تم حذف الملف";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                // Handle and log errors (if logging is implemented)
                return StatusCode(500, "An error occurred while deleting the file.");
            }

        }

        private bool FileExists(int id)
        {
            return _context.Files.Any(e => e.FilesId == id);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("/Files/get-Files-with-pagination")]
        public async Task<IActionResult> GetFilesWithPagiation()
        {
            try
            {
                // Datatable Pagination Server Side Properties
                var draw = Request.Form["draw"].FirstOrDefault();
                var start = Request.Form["start"].FirstOrDefault();
                var length = Request.Form["length"].FirstOrDefault();
                var searchValue = Request.Form["search[value]"].FirstOrDefault();
                int pageSize = length != null ? Convert.ToInt32(length) : 0;
                int PageNumber = (int.Parse(start) / pageSize);
                // Datatable Properties End

                var categories = await _repoIFiles.GetWithPaginations(new UserParam
                {
                    PageNumber = PageNumber,
                    PageSize = pageSize,
                    Key = searchValue
                });


                // Send to View 
                var jsonData = new
                {
                    recordsFiltered = categories.TotalCount,
                    recordsTotal = categories.TotalCount,
                    data = categories.Select(c => new
                    {
                        c.FilesId,       // Ensure this is included for checkbox values
                        c.Name,
                        c.Description,
                        c.MaterialName, // Ensure Material.Name is mapped to MaterialName
                        c.FileYear
                    })
                };
                // Send to View End

                return Ok(jsonData);
            }
            catch (Exception ex)
            {

                //ErrorHelper.LogError(new SetErrorHelperParameters
                //{
                //    Exception = ex,
                //    Logger = logger,
                //    ServiceName = "[/Controllers/Files/get-Files-with-pagination]"
                //});

                return BadRequest();
            }
        }
    }
}
