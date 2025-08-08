using Entities.Models;
using Interfaces.Helpers;
using Interfaces.ViewModels.GradVM;
using Interfaces.ViewModels.UserRolesVM;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Services.Model;
using universityApp.Areas.Identity.Data;

namespace universityApp.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class UsersRolesController : Controller
    {
        private readonly UserManager<UserSample> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly DataContext _context;

        public UsersRolesController(UserManager<UserSample> userManager, RoleManager<IdentityRole> roleManager, DataContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
        }

        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Index()
        {

            var users = await _userManager.Users.ToListAsync();

            var userList = new List<GetUserViewModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);

                // Fetch the related entities (Grade and Specialization)
                var grad = await _context.Grads.FindAsync(user.GradId); // Assuming `Grades` is the DbSet
                var specialization = await _context.Specializations.FindAsync(user.SpecializationId); // Assuming `Specializations` is the DbSet


                userList.Add(new GetUserViewModel
                {
                    Id = user.Id,
                    StudentName = user.StudentName,
                    Email = user.Email,
                    SpecializationId = user.SpecializationId,
                    SpecializationName = specialization.Name,
                    GradId = user.GradId,
                    GradName = grad.Name,
                    Roles = roles
                });
            }

            return View(userList);

        }

        [HttpPost("/UsersRoles/get-UserRoles-with-pagination")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> GetUserRolesWithPagination()
        {
            try
            {
                // Datatable Pagination Server Side Properties
                var draw = Request.Form["draw"].FirstOrDefault();
                var start = Request.Form["start"].FirstOrDefault();
                var length = Request.Form["length"].FirstOrDefault();
                var searchValue = Request.Form["search[value]"].FirstOrDefault();
                int pageSize = length != null ? Convert.ToInt32(length) : 0;
                int pageNumber = (int.Parse(start) / pageSize);

                // Query users
                var users = await _userManager.Users.ToListAsync();

                // Prepare user view models with roles, grades, and specializations
                var userList = new List<GetUserViewModel>();
                foreach (var user in users)
                {
                    var roles = await _userManager.GetRolesAsync(user);
                    var grad = await _context.Grads.FindAsync(user.GradId);
                    var specialization = await _context.Specializations.FindAsync(user.SpecializationId);

                    userList.Add(new GetUserViewModel
                    {
                        Id = user.Id,
                        StudentName = user.StudentName,
                        Email = user.Email,
                        SpecializationId = user.SpecializationId,
                        SpecializationName = specialization?.Name,
                        GradId = user.GradId,
                        GradName = grad?.Name,
                        Roles = roles
                    });
                }

                // Apply search filter if needed
                if (!string.IsNullOrEmpty(searchValue))
                {
                    userList = userList.Where(u =>
                        u.StudentName.Contains(searchValue, StringComparison.OrdinalIgnoreCase) ||
                        u.Email.Contains(searchValue, StringComparison.OrdinalIgnoreCase) ||
                        u.GradName.Contains(searchValue, StringComparison.OrdinalIgnoreCase) ||
                        u.SpecializationName.Contains(searchValue, StringComparison.OrdinalIgnoreCase) ||
                        u.Roles.Any(r => r.Contains(searchValue, StringComparison.OrdinalIgnoreCase))
                    ).ToList();
                }

                // Paginate the result
                var paginatedUserList = userList
                    .Skip(pageNumber * pageSize)
                    .Take(pageSize)
                    .ToList();

                // Total number of filtered users
                var totalRecords = userList.Count();

                // Return the JSON data required by DataTables
                var jsonData = new
                {
                    draw = draw,
                    recordsFiltered = totalRecords,
                    recordsTotal = totalRecords,
                    data = paginatedUserList
                };

                return Ok(jsonData);
            }
            catch (Exception ex)
            {
                return BadRequest();
            }
        }



        //[HttpPost("/UsersRoles/get-UserRoles-with-pagination")]
        //public async Task<IActionResult> GetUserRolesWithPagination()
        //{
        //    try
        //    {
        //        // Datatable Pagination Server Side Properties
        //        var draw = Request.Form["draw"].FirstOrDefault();
        //        var start = Request.Form["start"].FirstOrDefault();
        //        var length = Request.Form["length"].FirstOrDefault();
        //        var searchValue = Request.Form["search[value]"].FirstOrDefault();
        //        int pageSize = length != null ? Convert.ToInt32(length) : 0;
        //        int pageNumber = (int.Parse(start) / pageSize);

        //        // Query Users with search and pagination
        //        var usersQuery = _userManager.Users.AsQueryable();

        //        // Apply search filter if needed
        //        if (!string.IsNullOrEmpty(searchValue))
        //        {
        //            usersQuery = usersQuery.Where(u =>
        //                u.StudentName.Contains(searchValue) ||
        //                u.Email.Contains(searchValue));
        //        }

        //        // Get paginated users
        //        var users = await usersQuery
        //            .Skip(pageNumber * pageSize)
        //            .Take(pageSize)
        //            .ToListAsync();

        //        // Prepare user view models with roles, grades, and specializations
        //        var userList = new List<GetUserViewModel>();
        //        foreach (var user in users)
        //        {
        //            var roles = await _userManager.GetRolesAsync(user);
        //            var grad = await _context.Grads.FindAsync(user.GradId);
        //            var specialization = await _context.Specializations.FindAsync(user.SpecializationId);

        //            userList.Add(new GetUserViewModel
        //            {
        //                Id = user.Id,
        //                StudentName = user.StudentName,
        //                Email = user.Email,
        //                SpecializationId = user.SpecializationId,
        //                SpecializationName = specialization?.Name,
        //                GradId = user.GradId,
        //                GradName = grad?.Name,
        //                Roles = roles
        //            });
        //        }

        //        // Total number of users for pagination
        //        var totalRecords = await _userManager.Users.CountAsync();

        //        // Return the JSON data required by DataTables
        //        var jsonData = new
        //        {
        //            draw = draw,
        //            recordsFiltered = totalRecords,
        //            recordsTotal = totalRecords,
        //            data = userList
        //        };

        //        return Ok(jsonData);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest();
        //    }
        //}


        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Add()
        {
            var roles = await _roleManager.Roles.Select(r => new UserRoleViewModel { RoleId = r.Id, RoleName = r.Name }).ToListAsync();

            var ViewModel = new AddUserViewModel
            {
                Roles = roles
            };
            ViewData["GradId"] = new SelectList(_context.Grads, "GradId", "Name");
            ViewData["SpecializationId"] = new SelectList(_context.Specializations, "SpecializationId", "Name");
            return View(ViewModel);
        }

        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(AddUserViewModel model)
        {
            if (!ModelState.IsValid)
            {
                if (!model.Roles.Any(r => r.IsSelected))
                {
                    ModelState.AddModelError("Roles", "Please Select Role");
                    ViewData["GradId"] = new SelectList(_context.Grads, "GradId", "Name");
                    ViewData["SpecializationId"] = new SelectList(_context.Specializations, "SpecializationId", "Name");
                    return View(model);
                }

                if (await _userManager.FindByEmailAsync(model.Email) != null)
                {
                    ModelState.AddModelError("Email", "Email is Exist");
                    ViewData["GradId"] = new SelectList(_context.Grads, "GradId", "Name");
                    ViewData["SpecializationId"] = new SelectList(_context.Specializations, "SpecializationId", "Name");
                    return View(model);
                }

                if (await _userManager.FindByNameAsync(model.StudentName) != null)
                {
                    ModelState.AddModelError("StudentName", "StudentName is Exist");
                    ViewData["GradId"] = new SelectList(_context.Grads, "GradId", "Name");
                    ViewData["SpecializationId"] = new SelectList(_context.Specializations, "SpecializationId", "Name");
                    return View(model);
                }

                var user = new UserSample
                {
                    StudentName = model.StudentName,
                    UserName = model.StudentName,
                    Email = model.Email,
                    SpecializationId = model.SpecializationId,
                    GradId = model.GradId,
                };

                var result = await _userManager.CreateAsync(user, model.Password);

                if (!result.Succeeded)
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError("Roles", error.Description);
                    }
                    return View(model);
                }

                await _userManager.AddToRolesAsync(user, model.Roles.Where(r => r.IsSelected).Select(r => r.RoleName));
            }

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Edit(string Id)
        {
            var user = await _userManager.FindByIdAsync(Id);

            if (user == null)
                return NotFound();

            var roles = await _roleManager.Roles.ToListAsync();

            var roleViewModels = new List<UserRoleViewModel>();
            foreach (var role in roles)
            {
                var isSelected = await _userManager.IsInRoleAsync(user, role.Name);
                roleViewModels.Add(new UserRoleViewModel
                {
                    RoleId = role.Id,
                    RoleName = role.Name,
                    IsSelected = isSelected
                });
            }

            var ViewModel = new EditUserViewModel
            {
                Id = user.Id,
                StudentName = user.StudentName,
                Email = user.Email,
                SpecializationId = user.SpecializationId,
                GradId = user.GradId,
                Roles = roleViewModels
            };

            ViewData["GradId"] = new SelectList(_context.Grads, "GradId", "Name");
            ViewData["SpecializationId"] = new SelectList(_context.Specializations, "SpecializationId", "Name");
            return View(ViewModel);
        }

        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditUserViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var user = await _userManager.FindByIdAsync(model.Id);

                if (user == null)
                    return NotFound();

                var trimmedEmail = model.Email.Trim();
                var userWithSameEmail = await _userManager.FindByEmailAsync(model.Email);
                if(userWithSameEmail != null && userWithSameEmail.Id != model.Id)
                {
                    ModelState.AddModelError("Email", "Email is Exist");
                    ViewData["GradId"] = new SelectList(_context.Grads, "GradId", "Name");
                    ViewData["SpecializationId"] = new SelectList(_context.Specializations, "SpecializationId", "Name");
                    return View(model);
                }
                var trimmedStudentName = model.StudentName.Trim();
                var userWithSameStunedName = await _userManager.FindByNameAsync(model.StudentName);

                if (userWithSameStunedName != null && userWithSameStunedName.Id != model.Id)
                {
                    ModelState.AddModelError("StudentName", "StudentName is Exist");
                    ViewData["GradId"] = new SelectList(_context.Grads, "GradId", "Name");
                    ViewData["SpecializationId"] = new SelectList(_context.Specializations, "SpecializationId", "Name");
                    return View(model);
                }

                var userRoles = await _userManager.GetRolesAsync(user);

                if (!model.Roles.Any(r => r.IsSelected))
                {
                    ModelState.AddModelError("Roles", "Please Select Role");
                    ViewData["GradId"] = new SelectList(_context.Grads, "GradId", "Name");
                    ViewData["SpecializationId"] = new SelectList(_context.Specializations, "SpecializationId", "Name");
                    return View(model);
                }


                user.StudentName = model.StudentName;
                user.UserName = model.StudentName;
                user.Email = model.Email;
                user.SpecializationId = model.SpecializationId;
                user.GradId = model.GradId;

                foreach (var Role in model.Roles)
                {
                    // في حاله ان اليوزر كان معاه الصلاحيه و بقا مش مع الصلاحيه
                    if (userRoles.Any(r => r == Role.RoleName) && !Role.IsSelected)
                        await _userManager.RemoveFromRoleAsync(user, Role.RoleName);
                    // في حاله اليوزر مكنش معاه الصلاحيه و بقا معاه الصلاحيه
                    if (!userRoles.Any(r => r == Role.RoleName) && Role.IsSelected)
                        await _userManager.AddToRoleAsync(user, Role.RoleName);
                }
                await _userManager.UpdateAsync(user);
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> ManageRoles(string Id)
        {
            var user = await _userManager.FindByIdAsync(Id);

            if (user == null)
                return NotFound();

            var roles = await _roleManager.Roles.ToListAsync();


            var ViewModel = new EditUserRoleViewModel
            {
                UserId = user.Id,
                StudentName = user.StudentName,
                Roles = roles.Select(role => new UserRoleViewModel
                {
                    RoleId = role.Id,
                    RoleName = role.Name,
                    IsSelected = _userManager.IsInRoleAsync(user, role.Name).Result
                }).ToList()
            };

            return View(ViewModel);
        }

        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ManageRoles(EditUserRoleViewModel model)
        {
            var user = await _userManager.FindByIdAsync(model.UserId);

            if (user == null)
                return NotFound();

            var userRoles = await _userManager.GetRolesAsync(user);

            foreach (var Role in model.Roles)
            {
                // في حاله ان اليوزر كان معاه الصلاحيه و بقا مش مع الصلاحيه
                if (userRoles.Any(r => r == Role.RoleName) && !Role.IsSelected)
                    await _userManager.RemoveFromRoleAsync(user, Role.RoleName);
                // في حاله اليوزر مكنش معاه الصلاحيه و بقا معاه الصلاحيه
                if (!userRoles.Any(r => r == Role.RoleName) && Role.IsSelected)
                    await _userManager.AddToRoleAsync(user, Role.RoleName);
            }


            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> DeleteConfirmed(string userId)
        {
            // Logic to delete the user
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user != null)
            {
                var result = await _userManager.DeleteAsync(user);
                if (result.Succeeded)
                {
                    TempData["SuccessMessage"] = "User deleted successfully.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Error deleting user.";
                }
            }

            return RedirectToAction("Index");
        }

    }
}
