using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Politician_MS.Data;
using Politician_MS.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("PoliticianMSConnection")));

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddEntityFrameworkStores<AppDbContext>();

//Register Department service
builder.Services.AddScoped<IDesignationRepository, DesignationRepository>();
//Register Employee service
builder.Services.AddScoped<IPoliticianRepository, PoliticianRepository>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages(); // 👈 Required for Identity UI

app.Run();
