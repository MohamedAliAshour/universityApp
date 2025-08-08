// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#nullable disable

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading;
using System.Threading.Tasks;
using Entities.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Logging;
using Services.Model;
using universityApp.Areas.Identity.Data;

namespace universityApp.Areas.Identity.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly SignInManager<UserSample> _signInManager;
        private readonly UserManager<UserSample> _userManager;
        private readonly IUserStore<UserSample> _userStore;
        private readonly IUserEmailStore<UserSample> _emailStore;
        private readonly ILogger<RegisterModel> _logger;
        private readonly IEmailSender _emailSender;
        private readonly DataContext _context;

        public RegisterModel(
            UserManager<UserSample> userManager,
            IUserStore<UserSample> userStore,
            SignInManager<UserSample> signInManager,
            ILogger<RegisterModel> logger,
            IEmailSender emailSender,
            DataContext context)
        {
            _userManager = userManager;
            _userStore = userStore;
            _emailStore = GetEmailStore();
            _signInManager = signInManager;
            _logger = logger;
            _emailSender = emailSender;
            _context = context;
        }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        [BindProperty]
        public InputModel Input { get; set; }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        public string ReturnUrl { get; set; }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        public IList<AuthenticationScheme> ExternalLogins { get; set; }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        public class InputModel
        {
            /// <summary>
            ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
            ///     directly from your code. This API may change or be removed in future releases.
            /// </summary>
            /// 
            [Required(ErrorMessage = "يجب ادخال الأسم")]
            [Display(Name = "StudentName")]
            public string StudentName { get; set; }

            [Required(ErrorMessage = "يجب ادخال السنة الدراسية")]
            [Display(Name = "Grad")]
            [Column("Grad_ID")]
            public int GradId { get; set; }

            [Required(ErrorMessage = "يجب ادخال التخصص")]
            [Display(Name = "Specialization")]
            [Column("Specialization_ID")] 
            public int SpecializationId { get; set; }

            [Required(ErrorMessage = "يجب ادخال الأيميل ")]
            [Display(Name = "Email")]
            public string Email { get; set; }


            /// <summary>
            ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
            ///     directly from your code. This API may change or be removed in future releases.
            /// </summary>
            [Required(ErrorMessage ="يجب ادخال كلمة سر")]
            [StringLength(100, ErrorMessage = "يجب ادخل ع الأقل 5 حروف و رقم", MinimumLength = 6)]
            [DataType(DataType.Password)]
            [Display(Name = "Password")]
            public string Password { get; set; }

            /// <summary>
            ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
            ///     directly from your code. This API may change or be removed in future releases.
            /// </summary>
            [DataType(DataType.Password)]
            [Required(ErrorMessage = "يجب ادخال تأكيد كلمة سر")]
            [Display(Name = "Confirm password")]
            [Compare("Password", ErrorMessage = "يجب تشابه كلمة السر مع تأكيد كلمة السر")]
            public string ConfirmPassword { get; set; }
        }


        public async Task OnGetAsync(InputModel model, string returnUrl = null)
        {
            ReturnUrl = returnUrl;
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
            ViewData["GradId"] = new SelectList(_context.Grads, "GradId", "Name");
            ViewData["SpecializationId"] = new SelectList(_context.Specializations, "SpecializationId", "Name");

        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {

            returnUrl ??= Url.Content("~/");
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

            if (ModelState.IsValid)
            {

                // Check if the StudentName already exists
                var existingUserWithUsername = await _userManager.FindByNameAsync(Input.StudentName);
                if (existingUserWithUsername != null)
                {
                    ModelState.AddModelError("Input.StudentName", "الأسم تم ادخاله سابقا ادخل اسم اخر");
                    ViewData["GradId"] = new SelectList(_context.Grads, "GradId", "Name");
                    ViewData["SpecializationId"] = new SelectList(_context.Specializations, "SpecializationId", "Name");
                    return Page();
                }


                // Check if the email already exists
                var existingUserWithEmail = await _userManager.FindByEmailAsync(Input.Email);
                if (existingUserWithEmail != null)
                {
                    ModelState.AddModelError("Input.Email", "الإميل تم ادخاله سابقا ادخل ايميل اخر");
                    ViewData["GradId"] = new SelectList(_context.Grads, "GradId", "Name");
                    ViewData["SpecializationId"] = new SelectList(_context.Specializations, "SpecializationId", "Name");
                    return Page();
                }


                var user = CreateUser();
                
                user.StudentName = Input.StudentName;
                user.GradId = Input.GradId;
                user.SpecializationId = Input.SpecializationId;

                await _userStore.SetUserNameAsync(user, Input.StudentName, CancellationToken.None);
                await _emailStore.SetEmailAsync(user, Input.Email, CancellationToken.None);
                var result = await _userManager.CreateAsync(user, Input.Password);

                if (result.Succeeded)
                {
                    _logger.LogInformation("User created a new account with password.");


                     await _userManager.AddToRoleAsync(user, "User");


                    var userId = await _userManager.GetUserIdAsync(user);
                    var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                    code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
                    var callbackUrl = Url.Page(
                        "/Account/ConfirmEmail",
                        pageHandler: null,
                        values: new { area = "Identity", userId = userId, code = code, returnUrl = returnUrl },
                        protocol: Request.Scheme
                    );

                    await _emailSender.SendEmailAsync(Input.Email, "تفعيل حسابك",
                        $"لتفعيل حسابك  <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>اضغط هنا</a>.");

                    if (_userManager.Options.SignIn.RequireConfirmedAccount)
                    {
                        return RedirectToPage("RegisterConfirmation", new { email = Input.Email, returnUrl = returnUrl });
                    }
                    else
                    {
                        await _signInManager.SignInAsync(user, isPersistent: false);
                        return LocalRedirect(returnUrl);
                    }
                }
                else
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                    ViewData["GradId"] = new SelectList(_context.Grads, "GradId", "Name");
                    ViewData["SpecializationId"] = new SelectList(_context.Specializations, "SpecializationId", "Name");
                }

            }

            // If we got this far, something failed, redisplay form
            return Page();
        }

        private UserSample CreateUser()
        {
            try
            {
                return Activator.CreateInstance<UserSample>();
            }
            catch
            {
                throw new InvalidOperationException($"Can't create an instance of '{nameof(UserSample)}'. " +
                    $"Ensure that '{nameof(UserSample)}' is not an abstract class and has a parameterless constructor, or alternatively " +
                    $"override the register page in /Areas/Identity/Pages/Account/Register.cshtml");
            }
        }

        private IUserEmailStore<UserSample> GetEmailStore()
        {
            if (!_userManager.SupportsUserEmail)
            {
                throw new NotSupportedException("The default UI requires a user store with email support.");
            }
            return (IUserEmailStore<UserSample>)_userStore;
        }
    }
}
