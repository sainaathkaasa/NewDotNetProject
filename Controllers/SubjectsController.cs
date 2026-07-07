using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewDotNetRandomProject.Models;
using NewDotNetRandomProject.Repositories;

namespace NewDotNetRandomProject.Controllers;

[ApiController]
[Authorize]
[Route("api/subjects")]
public sealed class SubjectsController(IStudentRepository repository) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyCollection<SubjectResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<SubjectResponse>>> GetSubjects([FromQuery] int? academicYear)
    {
        var subjects = await repository.GetSubjectsAsync(academicYear);
        return Ok(subjects);
    }
}
