namespace EduTrack.Api;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
public class DbContext
{
    public List<Student> Students { get; set; } = new List<Student>();
    public List<Subject> Subjects { get; set; } = new List<Subject>();
    public List<Grade> Grades { get; set; } = new List<Grade>();
}

public class DataService
{
    private const string DataFilePath = "data.json";
    private DbContext _context = new DbContext();
    private bool _isInitialized = false;
    private readonly object _lock = new object();

    public DataService()
    {
        // Ініціалізація відкладена до першого виклику
    }

    private async Task EnsureInitializedAsync()
    {
        if (_isInitialized) return;

        lock (_lock)
        {
            if (_isInitialized) return;
            _isInitialized = true;
        }

        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        if (File.Exists(DataFilePath))
        {
            var jsonString = await File.ReadAllTextAsync(DataFilePath);
            var loadedContext = JsonSerializer.Deserialize<DbContext>(jsonString);
            if (loadedContext != null)
            {
                _context = loadedContext;
            }
        }
        else
        {
            InitializeTestData();
            await SaveDataAsync();
        }
    }

    private async Task SaveDataAsync()
    {
        var jsonString = JsonSerializer.Serialize(_context, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(DataFilePath, jsonString);
    }

    private void InitializeTestData()
    {
        // 1. Предмети
        _context.Subjects.AddRange(new List<Subject>
        {
            new Subject { SubjectId = 1, Name = "Програмування на C#", Credits = 5 },
            new Subject { SubjectId = 2, Name = "Бази Даних", Credits = 4 },
            new Subject { SubjectId = 3, Name = "Англійська мова", Credits = 3 },
            new Subject { SubjectId = 4, Name = "Вища Математика", Credits = 5 }
        });

        // 2. Студенти
        _context.Students.AddRange(new List<Student>
        {
            new Student { StudentId = 101, FullName = "Іваненко Іван", Group = "ТК-21", Speciality = "121" },
            new Student { StudentId = 102, FullName = "Петренко Петро", Group = "ТК-21", Speciality = "121" },
            new Student { StudentId = 103, FullName = "Коваленко Анна", Group = "ТК-22", Speciality = "122" },
            new Student { StudentId = 104, FullName = "Сидоренко Максим", Group = "ТК-22", Speciality = "122" },
            new Student { StudentId = 105, FullName = "Бондар Олена", Group = "ТК-21", Speciality = "121" }
        });

        // 3. Оцінки
        _context.Grades.AddRange(new List<Grade>
        {
            // Іваненко 
            new Grade { GradeId = 1, StudentId = 101, SubjectId = 1, Score = 95, TypeOfControl = "Екзамен", IsPassed = true },
            new Grade { GradeId = 2, StudentId = 101, SubjectId = 2, Score = 90, TypeOfControl = "Залік", IsPassed = true },
            new Grade { GradeId = 3, StudentId = 101, SubjectId = 3, Score = 98, TypeOfControl = "Залік", IsPassed = true },

            // Петренко 
            new Grade { GradeId = 4, StudentId = 102, SubjectId = 1, Score = 65, TypeOfControl = "Екзамен", IsPassed = true },
            new Grade { GradeId = 5, StudentId = 102, SubjectId = 2, Score = 45, TypeOfControl = "Залік", IsPassed = false }, 

            // Коваленко
            new Grade { GradeId = 6, StudentId = 103, SubjectId = 1, Score = 82, TypeOfControl = "Екзамен", IsPassed = true },
            new Grade { GradeId = 7, StudentId = 103, SubjectId = 4, Score = 75, TypeOfControl = "Екзамен", IsPassed = true },

            // Сидоренко 
            new Grade { GradeId = 8, StudentId = 104, SubjectId = 4, Score = 20, TypeOfControl = "Екзамен", IsPassed = false }, 
            new Grade { GradeId = 9, StudentId = 104, SubjectId = 1, Score = 35, TypeOfControl = "Екзамен", IsPassed = false }, 
            
            //Бондар
            new Grade { GradeId = 8, StudentId = 105, SubjectId = 3, Score = 76, TypeOfControl = "Залік", IsPassed = false }, 
            new Grade { GradeId = 9, StudentId = 105, SubjectId = 2, Score = 80, TypeOfControl = "Екзамен", IsPassed = false } 
        });
    }

 
    public async Task<List<Student>> GetAllStudentsAsync()
    {
        await EnsureInitializedAsync();
        foreach (var student in _context.Students)
        {
            student.Grades = _context.Grades.Where(g => g.StudentId == student.StudentId)
                .Select(g => { g.Subject = _context.Subjects.FirstOrDefault(s => s.SubjectId == g.SubjectId); return g; })
                .ToList();
        }
        return _context.Students;
    }

    public async Task<Student?> GetStudentByIdAsync(int id)
    {
        await EnsureInitializedAsync();
        var student = _context.Students.FirstOrDefault(s => s.StudentId == id);
        if (student != null)
        {
            student.Grades = _context.Grades.Where(g => g.StudentId == id)
                .Select(g => { g.Subject = _context.Subjects.FirstOrDefault(s => s.SubjectId == g.SubjectId); return g; })
                .ToList();
        }
        return student;
    }

    public async Task AddStudentAsync(Student student)
    {
        await EnsureInitializedAsync();
        student.StudentId = _context.Students.Any() ? _context.Students.Max(s => s.StudentId) + 1 : 101;
        _context.Students.Add(student);
        await SaveDataAsync();
    }

    public async Task UpdateStudentAsync(Student updatedStudent)
    {
        await EnsureInitializedAsync();
        var existing = _context.Students.FirstOrDefault(s => s.StudentId == updatedStudent.StudentId);
        if (existing != null)
        {
            existing.FullName = updatedStudent.FullName;
            existing.Group = updatedStudent.Group;
            existing.Speciality = updatedStudent.Speciality;
            await SaveDataAsync();
        }
    }

    public async Task DeleteStudentAsync(int id)
    {
        await EnsureInitializedAsync();
        _context.Students.RemoveAll(s => s.StudentId == id);
        _context.Grades.RemoveAll(g => g.StudentId == id);
        await SaveDataAsync();
    }

    // ----------------------------------------------------------------------
    // CRUD для Subject
    // ----------------------------------------------------------------------
    public async Task<List<Subject>> GetAllSubjectsAsync()
    {
        await EnsureInitializedAsync();
        return _context.Subjects;
    }

    public async Task<Subject?> GetSubjectByIdAsync(int id)
    {
        await EnsureInitializedAsync();
        return _context.Subjects.FirstOrDefault(s => s.SubjectId == id);
    }

    public async Task AddSubjectAsync(Subject subject)
    {
        await EnsureInitializedAsync();
        subject.SubjectId = _context.Subjects.Any() ? _context.Subjects.Max(s => s.SubjectId) + 1 : 1;
        _context.Subjects.Add(subject);
        await SaveDataAsync();
    }

    public async Task UpdateSubjectAsync(Subject updatedSubject)
    {
        await EnsureInitializedAsync();
        var existing = _context.Subjects.FirstOrDefault(s => s.SubjectId == updatedSubject.SubjectId);
        if (existing != null)
        {
            existing.Name = updatedSubject.Name;
            existing.Credits = updatedSubject.Credits;
            await SaveDataAsync();
        }
    }

    public async Task DeleteSubjectAsync(int id)
    {
        await EnsureInitializedAsync();
        _context.Subjects.RemoveAll(s => s.SubjectId == id);
        _context.Grades.RemoveAll(g => g.SubjectId == id);
        await SaveDataAsync();
    }
    
    public async Task<List<Grade>> GetAllGradesAsync()
    {
        await EnsureInitializedAsync();
        foreach (var grade in _context.Grades)
        {
            grade.Student = _context.Students.FirstOrDefault(s => s.StudentId == grade.StudentId);
            grade.Subject = _context.Subjects.FirstOrDefault(s => s.SubjectId == grade.SubjectId);
        }
        return _context.Grades;
    }

    public async Task<Grade?> GetGradeByIdAsync(int id)
    {
        await EnsureInitializedAsync();
        var grade = _context.Grades.FirstOrDefault(g => g.GradeId == id);
        if (grade != null)
        {
            grade.Student = _context.Students.FirstOrDefault(s => s.StudentId == grade.StudentId);
            grade.Subject = _context.Subjects.FirstOrDefault(s => s.SubjectId == grade.SubjectId);
        }
        return grade;
    }

    public async Task<List<Grade>> GetGradesByStudentIdAsync(int studentId)
    {
        await EnsureInitializedAsync();
        return _context.Grades.Where(g => g.StudentId == studentId)
            .Select(g => { g.Subject = _context.Subjects.FirstOrDefault(s => s.SubjectId == g.SubjectId); return g; })
            .ToList();
    }

    public async Task AddGradeAsync(Grade grade)
    {
        await EnsureInitializedAsync();
        grade.GradeId = _context.Grades.Any() ? _context.Grades.Max(g => g.GradeId) + 1 : 1;
        grade.IsPassed = grade.Score >= 60; // Автоматично встановлюємо IsPassed
        _context.Grades.Add(grade);
        await SaveDataAsync();
    }

    public async Task UpdateGradeAsync(Grade updatedGrade)
    {
        await EnsureInitializedAsync();
        var existing = _context.Grades.FirstOrDefault(g => g.GradeId == updatedGrade.GradeId);
        if (existing != null)
        {
            existing.Score = updatedGrade.Score;
            existing.TypeOfControl = updatedGrade.TypeOfControl;
            existing.Status = updatedGrade.Status;
            existing.IsPassed = updatedGrade.Score >= 60;
            await SaveDataAsync();
        }
    }

    public async Task DeleteGradeAsync(int id)
    {
        await EnsureInitializedAsync();
        _context.Grades.RemoveAll(g => g.GradeId == id);
        await SaveDataAsync();
    }
}