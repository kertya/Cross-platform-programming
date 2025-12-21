namespace EduTrack.Api;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


public class AcademicService
{
    private readonly DataService _dataService;

    public AcademicService(DataService dataService)
    {
        _dataService = dataService;
    }

    /// Обчислює середній бал студента по всіх предметах
    public async Task<double> CalculateAverageScore(int studentId)
    {
        var student = await _dataService.GetStudentByIdAsync(studentId);
        if (student == null || !student.Grades.Any())
        {
            return 0.0;
        }

        return student.Grades.Average(g => g.Score);
    }

    /// Перевіряє наявність заборгованостей для студента (Score < passingScore або Status != Completed)
    public async Task<List<string>> CheckArrears(int studentId, int passingScore = 60)
    {
        var student = await _dataService.GetStudentByIdAsync(studentId);
        if (student == null)
        {
            return new List<string> { "Студента не знайдено." };
        }

        var arrears = student.Grades
            .Where(g => g.Score < passingScore || g.Status != ControlStatus.Completed)
            .Select(g => g.Subject?.Name ?? $"Предмет ID {g.SubjectId}")
            .Distinct()
            .ToList();

        return arrears;
    }

    /// Формування звіту: Список студентів з заборгованістю
    public async Task<Dictionary<string, List<string>>> GetAllArrearsReport(int passingScore = 60)
    {
        var students = await _dataService.GetAllStudentsAsync();
        var report = new Dictionary<string, List<string>>();

        foreach (var student in students)
        {
            var arrears = await CheckArrears(student.StudentId, passingScore);
            if (arrears.Any())
            {
                report[student.FullName] = arrears;
            }
        }

        return report;
    }
}