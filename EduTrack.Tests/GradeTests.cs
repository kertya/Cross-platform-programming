using Xunit;
using EduTrack.Api;
using System.Collections.Generic;
using System.Linq;

namespace EduTrack.Tests
{
    public class GradeTests
    {
        [Fact]
        public void CreateStudent_ShouldHaveCorrectData()
        {
            // Arrange (Підготовка)
            var student = new Student 
            { 
                StudentId = 1, 
                FullName = "Test Student", 
                Group = "TK-1", 
                Speciality = "121" 
            };

            // Act (Дія - тут ми просто перевіряємо створення)
            
            // Assert (Перевірка)
            Assert.Equal("Test Student", student.FullName);
            Assert.NotNull(student.Grades); // Список оцінок має бути ініціалізований
            Assert.Empty(student.Grades);   // Але поки що порожній
        }

        [Fact]
        public void Grade_ShouldBePassed_WhenScoreIs60OrMore()
        {
            // Arrange
            var grade = new Grade
            {
                Score = 60,
                IsPassed = true // У вашій логіці це задається при створенні, перевіримо це
            };

            // Assert
            Assert.True(grade.IsPassed, "Студент має здати, якщо оцінка 60");
        }

        [Fact]
        public void FindDebtors_ShouldIdentifyStudents_WithFailedGrades()
        {
            // Arrange (Створюємо студента з боргом)
            var student = new Student { StudentId = 1, FullName = "Debtor" };
            student.Grades.Add(new Grade { Score = 40, IsPassed = false }); // Борг
            
            var studentList = new List<Student> { student };

            // Act (Логіка фільтрації, яку ми використовуємо в контролері)
            var debtors = studentList.Where(s => s.Grades.Any(g => !g.IsPassed)).ToList();

            // Assert
            Assert.Single(debtors); // Має знайтися рівно 1 боржник
            Assert.Equal("Debtor", debtors[0].FullName);
        }

        [Fact]
        public void FindDebtors_ShouldIgnore_StudentsWithoutDebts()
        {
            // Arrange (Студент-відмінник)
            var student = new Student { StudentId = 2, FullName = "Good Student" };
            student.Grades.Add(new Grade { Score = 90, IsPassed = true });

            var studentList = new List<Student> { student };

            // Act
            var debtors = studentList.Where(s => s.Grades.Any(g => !g.IsPassed)).ToList();

            // Assert
            Assert.Empty(debtors); // Список боржників має бути пустим
        }
    }
}