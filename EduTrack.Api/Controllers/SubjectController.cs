namespace EduTrack.Api;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

[ApiController]
[Route("[controller]")]
public class SubjectsController : ControllerBase
{
    private readonly DataService _dataService;

    public SubjectsController(DataService dataService)
    {
        _dataService = dataService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Subject>>> GetSubjects()
    {
        var subjects = await _dataService.GetAllSubjectsAsync();
        return Ok(subjects);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Subject>> GetSubject(int id)
    {
        var subject = await _dataService.GetSubjectByIdAsync(id);
        if (subject == null) return NotFound();
        return Ok(subject);
    }

    [HttpPost]
    public async Task<ActionResult<Subject>> AddSubject([FromBody] Subject subject)
    {
        if (subject == null) return BadRequest();
        await _dataService.AddSubjectAsync(subject);
        return CreatedAtAction(nameof(GetSubject), new { id = subject.SubjectId }, subject);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateSubject(int id, [FromBody] Subject subject)
    {
        if (id != subject.SubjectId) return BadRequest();
        var existing = await _dataService.GetSubjectByIdAsync(id);
        if (existing == null) return NotFound();
        await _dataService.UpdateSubjectAsync(subject);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteSubject(int id)
    {
        var existing = await _dataService.GetSubjectByIdAsync(id);
        if (existing == null) return NotFound();
        await _dataService.DeleteSubjectAsync(id);
        return NoContent();
    }
}