using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize] // Забезпечує Пункт 1.d
public class SubroutinesController : Controller
{
    public IActionResult Index() => View();
    public IActionResult Grades() => View();
    public IActionResult Attendance() => View();
    public IActionResult Credits() => View();
}