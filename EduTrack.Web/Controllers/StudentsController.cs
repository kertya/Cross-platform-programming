using Microsoft.AspNetCore.Mvc;
using EduTrack.Api; // Тут лежать наші моделі
using System.Linq;
using System.Threading.Tasks;

namespace EduTrack.Web.Controllers
{
    [Route("Students")] // Всі посилання цього контролера починаються з /Students
    public class StudentsController : Controller
    {
        private readonly DataService _data;
        private readonly AcademicService _academic;

        public StudentsController(DataService data, AcademicService academic)
        {
            _data = data;
            _academic = academic;
        }

        // Шлях: /Students (або просто клік на "Студенти")
        [HttpGet("")]
        [HttpGet("Index")] 
        public async Task<IActionResult> Index()
        {
            var students = await _data.GetAllStudentsAsync();
            ViewData["Title"] = "Всі студенти";
            return View(students);
        }

        // Шлях: /Students/Arrears (Окрема адреса для боржників)
        [HttpGet("Arrears")]
        public async Task<IActionResult> Arrears()
        {
            var allStudents = await _data.GetAllStudentsAsync();
            // Шукаємо тих, у кого IsPassed == false
            var debtors = allStudents.Where(s => s.Grades.Any(g => !g.IsPassed)).ToList();
            
            ViewData["Title"] = "⚠️ Боржники";
            // Використовуємо той самий файл Index.cshtml для відображення
            return View("Index", debtors);
        }

        // Шлях: /Students/Details/5 (Тут приймаємо ТІЛЬКИ число)
        [HttpGet("Details/{id:int}")]
        public async Task<IActionResult> Details(int id)
        {
            var student = await _data.GetStudentByIdAsync(id);
            if (student == null) return NotFound();
            return View(student);
        }
    }
}