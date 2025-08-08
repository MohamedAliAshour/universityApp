using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Interfaces.Helpers;
using Entities.Models;
using Interfaces.Interfaces;
using Interfaces.ViewModels.FilesVM;
using Services.Model;
using System.IO.Compression;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;

namespace universityApp.Controllers
{
    [Authorize(Roles = "User")]
    public class FilterController : Controller
    {
        private readonly DataContext _context;
        private IFiles _repoIFiles;

        private readonly string _fileDirectory = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");

        public FilterController(DataContext context, IFiles repoIFiles)
        {
            _context = context;
            _repoIFiles = repoIFiles;
        }

        //GET: Files
        [Authorize(Roles = "User")]
        public async Task<IActionResult> Index()
        {
            //var universityAppContext = _context.Files.Include(m => m.Material);

            //var viewModel = await universityAppContext
            //   .Select(m => new GetFilessWithPaginationViewModel
            //   {
            //       FilesId = m.FilesId,
            //       Name = m.Name,
            //       Description = m.Description,
            //   }).ToListAsync();

            var Ifiles = await _repoIFiles.GetWithPaginations(new UserParam());

            ViewData["MaterialId"] = new SelectList(_context.Materials, "MaterialId", "Name");

            return View(Ifiles);



            //return View(await universityAppContext.ToListAsync());
        }


        [HttpPost]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> DownloadSelectedFiles([Bind("selectedFiles")] List<int> selectedFiles)
        {
            if (selectedFiles == null || !selectedFiles.Any())
            {
                TempData["ErrorMessage"] = "يجب اختيار ملف لتتم عملية التحميل";
                return RedirectToAction("Index"); // Replace "Index" with your desired view action
            }

            // Retrieve files based on selected IDs
            var files = GetFilesByIds(selectedFiles);

            

            // Create a temporary memory stream for the ZIP archive
            using (var memoryStream = new MemoryStream())
            {
                using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
                {
                    foreach (var file in files)
                    {
                        var filePath = Path.Combine(_fileDirectory, file.FileGuid.ToString());

                        if (System.IO.File.Exists(filePath))
                        {
                            var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
                            var entry = archive.CreateEntry(file.Name);

                            using (var entryStream = entry.Open())
                            {
                                await entryStream.WriteAsync(fileBytes, 0, fileBytes.Length);
                            }
                        }
                    }
                }

                // Reset the memory stream position to the beginning
                memoryStream.Position = 0;

                // Return the ZIP archive as a file result
                return File(memoryStream.ToArray(), "application/zip", "Downloads.zip");
            }
        }

        private List<GetFilesViewModel> GetFilesByIds(IEnumerable<int> fileIds)
        {
            return _context.Files
            .Where(f => fileIds.Contains(f.FilesId))
            .Select(f => new GetFilesViewModel
            {
                FilesId = f.FilesId,
                Name = f.Name,
                Material = f.Material,
                FileGuid = f.FileGuid.ToString()
                
            }).ToList();

        }



        [HttpPost("/Filter/get-Files-with-pagination")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> GetFilterWithPagiation()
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
                        c.FileYear,
                        c.GradName,
                        c.Semester,
                        c.Specialization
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
