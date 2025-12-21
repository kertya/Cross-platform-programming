namespace EduTrack.Api;
using System.Collections.Generic;

public class Student
{
    public int StudentId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Group { get; set; } = string.Empty;
    public string Speciality { get; set; } = string.Empty;

    // Навігаційна властивість для оцінок
    public List<Grade> Grades { get; set; } = new List<Grade>();
}