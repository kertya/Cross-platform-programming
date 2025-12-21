using EduTrack.Web.Mvc.Data;
using EduTrack.Web.Mvc.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// 1. Налаштування бази даних SQLite
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite("Data Source=edutrack.db"));

// 2. Налаштування Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options => {
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 8;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequireUppercase = true;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddControllersWithViews();

// Додаємо підтримку GitHub
builder.Services.AddAuthentication()
    .AddGitHub(options =>
    {
        options.ClientId = "Ov23liPMwuttk9foNdbV";
        options.ClientSecret = "fac7284633a719f4bd69a84820a68120915d6990";
        options.CallbackPath = "/signin-github"; // Має збігатися з тим, що вказали в GitHub
    });

// Вказуємо шлях до сторінки логіну (щоб не було помилок при переході в Tools)
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
});

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();  

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();