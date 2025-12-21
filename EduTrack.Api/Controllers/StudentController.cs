namespace EduTrack.Api;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

[ApiController]
[Route("[controller]")]
public class StudentsController : ControllerBase
{
    private readonly AcademicService _academicService;
    private readonly DataService _dataService;

    public StudentsController(AcademicService academicService, DataService dataService)
    {
        _academicService = academicService;
        _dataService = dataService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Student>>> GetStudents()
    {
        var students = await _dataService.GetAllStudentsAsync();
        return Ok(students);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Student>> GetStudent(int id)
    {
        var student = await _dataService.GetStudentByIdAsync(id);
        if (student == null) return NotFound();
        return Ok(student);
    }

    [HttpPost]
    public async Task<ActionResult<Student>> AddStudent([FromBody] Student student)
    {
        if (student == null) return BadRequest();
        await _dataService.AddStudentAsync(student);
        return CreatedAtAction(nameof(GetStudent), new { id = student.StudentId }, student);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateStudent(int id, [FromBody] Student student)
    {
        if (id != student.StudentId) return BadRequest();
        var existing = await _dataService.GetStudentByIdAsync(id);
        if (existing == null) return NotFound();
        await _dataService.UpdateStudentAsync(student);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteStudent(int id)
    {
        var existing = await _dataService.GetStudentByIdAsync(id);
        if (existing == null) return NotFound();
        await _dataService.DeleteStudentAsync(id);
        return NoContent();
    }

    [HttpGet("{id}/average")]
    public async Task<ActionResult<double>> GetAverageScore(int id)
    {
        var student = await _dataService.GetStudentByIdAsync(id);
        if (student == null) return NotFound();
        var average = await _academicService.CalculateAverageScore(id);
        return Ok(average);
    }

    [HttpGet("{id}/arrears")]
    public async Task<ActionResult<List<string>>> GetArrears(int id)
    {
        var student = await _dataService.GetStudentByIdAsync(id);
        if (student == null) return NotFound();
        var arrears = await _academicService.CheckArrears(id);
        return Ok(arrears);
    }

    [HttpGet("arrears-report")]
    public async Task<ActionResult<Dictionary<string, List<string>>>> GetAllArrearsReport()
    {
        var report = await _academicService.GetAllArrearsReport();
        return Ok(report);
    }
}