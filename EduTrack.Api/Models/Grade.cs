namespace EduTrack.Api;
public enum ControlStatus
{
    NotStarted,  // Не здано / Не розпочато
    InProgress,  // В процесі
    Completed    // Здано
}

public class Grade
{
    public int GradeId { get; set; }
    public int StudentId { get; set; }
    public int SubjectId { get; set; }
    public int Score { get; set; } // Оцінка від 0 до 100
    public string TypeOfControl { get; set; } = string.Empty; // Наприклад: "Лабораторна", "Іспит", "Курсова"
    public ControlStatus Status { get; set; } = ControlStatus.NotStarted; // Статус виконання
    public bool IsPassed { get; set; } // True, якщо зараховано (автоматично на основі Score > 60)
    public DateTime DateCreated { get; set; } = DateTime.Now;

    // Навігаційні властивості
    public Student? Student { get; set; }
    public Subject? Subject { get; set; }
}