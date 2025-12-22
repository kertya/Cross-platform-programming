using Microsoft.AspNetCore.Mvc;

namespace EduTrack.Web.Mvc.Controllers;

public class ApiDemoController : Controller
{
    // Сторінка 1: Сумісна зі старим інтерфейсом (Lab 4 style)
    public IActionResult LegacyInterface() => View();

    // Сторінка 2: Новий інтерфейс (Lab 5 style)
    public IActionResult ModernInterface() => View();
}