using Microsoft.EntityFrameworkCore;
using Employee_Record_Application.Data;
using Employee_Record_Application.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString("EmpManagementConnection"); //from app settings.json
builder.Services.AddDbContext<appDBContext>(options => options.UseSqlServer //register the db context with the connection string
                (connectionString));


builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>(); //register the repository with the DI container
builder.Services.AddScoped<IRoleRepository, RoleRepository>(); //register the repository with the DI container//>

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
