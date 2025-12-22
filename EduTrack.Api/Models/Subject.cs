namespace EduTrack.Api;
public class Subject
{
    public int SubjectId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Credits { get; set; } // Кількість кредитів ECTS (за бажанням)
    public List<Grade> Grades { get; set; } = new();
}