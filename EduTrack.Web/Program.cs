using EduTrack.Api;

var builder = WebApplication.CreateBuilder(args);

// Додаємо підтримку контролерів та Views (сторінок)
builder.Services.AddControllersWithViews();

// Реєструємо наші сервіси (щоб вони працювали в контролерах)
builder.Services.AddSingleton<DataService>();
builder.Services.AddSingleton<AcademicService>();

var app = builder.Build();

// Налаштування для обробки помилок (стандартне)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// ВАЖЛИВО: Правила маршрутизації
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();