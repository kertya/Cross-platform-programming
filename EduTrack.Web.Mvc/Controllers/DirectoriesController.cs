using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EduTrack.Web.Mvc.Data;

namespace EduTrack.Web.Mvc.Controllers
{
    public class DirectoriesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DirectoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Список студентів
        public async Task<IActionResult> Students() => View(await _context.Students.ToListAsync());

        // Детальніше про студента
        public async Task<IActionResult> StudentDetails(int id)
        {
            var student = await _context.Students
                .Include(s => s.Grades)
                    .ThenInclude(g => g.Subject) // JOIN трьох таблиць: Student + Grade + Subject
                .FirstOrDefaultAsync(s => s.StudentId == id);

            if (student == null) return NotFound();
            return View(student);
        }

        // Список предметів
        public async Task<IActionResult> Subjects() => View(await _context.Subjects.ToListAsync());

        // Список оцінок (З JOIN-ами)
        public async Task<IActionResult> Grades()
        {
            var grades = await _context.Grades
                .Include(g => g.Student) // JOIN 1
                .Include(g => g.Subject) // JOIN 2
                .ToListAsync();
            return View(grades);
        }

        public async Task<IActionResult> Search(string? nameStart, string? subjectEnd, DateTime? date, int[]? scores)
        {
            var query = _context.Grades
                .Include(g => g.Student) // JOIN 1
                .Include(g => g.Subject) // JOIN 2
                .AsQueryable();

            // i. Пошук за датою та часом
            if (date.HasValue)
                query = query.Where(g => g.DateCreated.Date == date.Value.Date);

            // ii. Пошук за списком (наприклад, тільки оцінки 90, 95, 100)
            if (scores != null && scores.Length > 0)
                query = query.Where(g => scores.Contains(g.Score));

            // iii. Початок значення (Студент) та кінець значення (Предмет)
            if (!string.IsNullOrEmpty(nameStart))
                query = query.Where(g => g.Student.FullName.StartsWith(nameStart));

            if (!string.IsNullOrEmpty(subjectEnd))
                query = query.Where(g => g.Subject.Name.EndsWith(subjectEnd));

            return View(await query.ToListAsync());
        }
    }
}