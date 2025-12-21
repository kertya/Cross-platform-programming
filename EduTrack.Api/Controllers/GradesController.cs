namespace EduTrack.Api;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

[ApiController]
[Route("[controller]")]
public class GradesController : ControllerBase
{
    private readonly DataService _dataService;

    public GradesController(DataService dataService)
    {
        _dataService = dataService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Grade>>> GetGrades()
    {
        var grades = await _dataService.GetAllGradesAsync();
        return Ok(grades);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Grade>> GetGrade(int id)
    {
        var grade = await _dataService.GetGradeByIdAsync(id);
        if (grade == null) return NotFound();
        return Ok(grade);
    }

    [HttpGet("student/{studentId}")]
    public async Task<ActionResult<List<Grade>>> GetGradesByStudent(int studentId)
    {
        var grades = await _dataService.GetGradesByStudentIdAsync(studentId);
        return Ok(grades);
    }

    [HttpPost]
    public async Task<ActionResult<Grade>> AddGrade([FromBody] Grade grade)
    {
        if (grade == null) return BadRequest();
        await _dataService.AddGradeAsync(grade);
        return CreatedAtAction(nameof(GetGrade), new { id = grade.GradeId }, grade);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateGrade(int id, [FromBody] Grade grade)
    {
        if (id != grade.GradeId) return BadRequest();
        var existing = await _dataService.GetGradeByIdAsync(id);
        if (existing == null) return NotFound();
        await _dataService.UpdateGradeAsync(grade);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteGrade(int id)
    {
        var existing = await _dataService.GetGradeByIdAsync(id);
        if (existing == null) return NotFound();
        await _dataService.DeleteGradeAsync(id);
        return NoContent();
    }
}