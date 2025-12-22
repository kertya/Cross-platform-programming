using EduTrack.Web.Mvc.Data;
using EduTrack.Web.Mvc.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Asp.Versioning;
using Microsoft.OpenApi.Models;
using EduTrack.Api; 

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);
var dbProvider = builder.Configuration["DbSettings:Provider"];

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    switch (dbProvider)
    {
        case "SqlServer":
            options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer"));
            break;
        case "Postgres":
            options.UseNpgsql(builder.Configuration.GetConnectionString("Postgres"));
            break;
        case "InMemory":
            options.UseInMemoryDatabase("EduTrack_InMemory_Db");
            break;
        default: // За замовчуванням Sqlite
            options.UseSqlite(builder.Configuration.GetConnectionString("Sqlite"));
            break;
    }
    options.ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning));

});

// Налаштування Identity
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

builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
    options.ApiVersionReader = new UrlSegmentApiVersionReader();
}).AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo 
    { 
        Title = "EduTrack API", 
        Version = "v1",
        Description = "Стара версія API для сумісності" 
    });

    options.SwaggerDoc("v2", new OpenApiInfo 
    { 
        Title = "EduTrack API", 
        Version = "v2", 
        Description = "Нова версія API з розширеними даними" 
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try 
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        
        /*context.Database.EnsureDeleted();*/
        context.Database.EnsureCreated();

        // Додаємо тестові дані, якщо порожньо
        if (!context.Students.Any())
        {
            context.Students.Add(new Student 
            { 
                FullName = "Test Student", 
                Group = "IT-21", 
                Speciality = "Software Engineering" 
            });
            context.SaveChanges();
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Помилка при створенні бази даних.");
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1 API");
        options.SwaggerEndpoint("/swagger/v2/swagger.json", "v2 API");
    });
}
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();  

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();