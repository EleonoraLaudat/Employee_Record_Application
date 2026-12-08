
using Employee_Record_Application.Data;
using Employee_Record_Application.Models;
using Employee_Record_Application.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

//Add services to the container (dependency injection).
builder.Services.AddControllersWithViews();

//Db connection
var connectionString = builder.Configuration.GetConnectionString("EmpManagementConnection");

builder.Services.AddDbContext<appDBContext>(options =>
    options.UseSqlServer(connectionString));

//Register repositories
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();

//Register password hashing service
builder.Services.AddScoped<IPasswordHasher<Employee>,
    PasswordHasher<Employee>>();

//register cookie authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Home/Index";
        options.AccessDeniedPath = "/Home/AccessDenied";

        options.Cookie.Name = "EmployeeRecordAuth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;

        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();

    var context = scope.ServiceProvider
        .GetRequiredService<appDBContext>();

    var passwordHasher = scope.ServiceProvider
        .GetRequiredService<IPasswordHasher<Employee>>();

    //await DbInitializer.InitializeAsync(
        //context, passwordHasher);
}

//HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication(); //Identifies the logged-in user
app.UseAuthorization();  //checks the user's permissions

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
