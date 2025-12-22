using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Asp.Versioning;
using EduTrack.Web.Mvc.Data;

namespace EduTrack.Web.Mvc.Controllers.Api.V2
{
    [ApiVersion("2.0")]
    [Route("api/v{version:apiVersion}/students")]
    [ApiController]
    public class StudentsApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public StudentsApiController(ApplicationDbContext context) => _context = context;

        [HttpGet]
        public async Task<IActionResult> Get() 
        {
            var data = await _context.Students.ToListAsync();
            // Це "Latest Version" формат: об'єкт з метаданими
            return Ok(new { 
                items = data, 
                totalCount = data.Count, 
                apiVersion = "2.0-stable" 
            });
        }
    }
}