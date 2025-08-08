using Entities.Models;
using Interfaces.Base;
using Interfaces.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Services.Base;
using Services.Model;
using Services.Services;
using System.Collections.Generic;
using System.Configuration;
using universityApp.Areas.Identity.Data;


var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DBContextSampleConnection") ?? throw new InvalidOperationException("Connection string 'DBContextSampleConnection' not found.");

builder.Services.AddDbContext<DBContextSample>(options => options.UseSqlServer(connectionString));

builder.Services.AddDbContext<DataContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("DBContextSampleConnection")));

builder.Services.AddScoped<ICoreBase, BaseService>();
builder.Services.AddScoped<IFiles, Fileservice>();
builder.Services.AddScoped<IGrad, Gradervice>();
builder.Services.AddScoped<IMaterial, Materialervice>();
builder.Services.AddScoped<ISemester, Semesterervice>();
builder.Services.AddScoped<ISpecialization, Specializationervice>();
builder.Services.AddTransient<IEmailSender, EmailSender>();


builder.Services.AddDefaultIdentity<UserSample>(options =>
{
    options.SignIn.RequireConfirmedAccount = true;

    // Password settings
    options.Password.RequireDigit = true; // Requires at least one digit (0-9)
    options.Password.RequireLowercase = false; // Requires at least one lowercase letter (a-z)
    options.Password.RequireNonAlphanumeric = false; // Requires at least one non-alphanumeric character (e.g., @, #, $)
    options.Password.RequireUppercase = false; // Requires at least one uppercase letter (A-Z)
    options.Password.RequiredLength = 6; // Minimum length of the password
    options.Password.RequiredUniqueChars = 0; // Requires at least three unique characters

})
.AddRoles<IdentityRole>() // Add this line to enable role management
.AddEntityFrameworkStores<DBContextSample>()
.AddDefaultTokenProviders(); // Ensure default token providers are added // ????? ??? ????? ?????? ?????


builder.Services.ConfigureApplicationCookie(options =>
{
    // Cookie settings
    options.LoginPath = "/Identity/Account/Login";  // Set the login page path
    options.AccessDeniedPath = "/Identity/Account/AccessDenied"; // Path for access denied
});




// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication(); // Ensure the authentication middleware is used

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Ensure Razor Pages are mapped (this is necessary for Identity Pages)
app.MapRazorPages();
app.Run();
