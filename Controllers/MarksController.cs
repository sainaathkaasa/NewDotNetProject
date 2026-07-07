using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewDotNetRandomProject.Exceptions;
using NewDotNetRandomProject.Models;
using NewDotNetRandomProject.Repositories;

namespace NewDotNetRandomProject.Controllers;

[ApiController]
[Authorize(Roles = "Teacher")]
[Route("api/marks")]
public sealed class MarksController(IStudentRepository repository) : ControllerBase
{
    [HttpPut]
    [ProducesResponseType(typeof(StudentMarkResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<StudentMarkResponse>> UpsertMark(UpsertStudentMarkRequest request)
    {
        var result = await repository.UpsertMarkAsync(GetUserId(), request);
        return Ok(result);
    }

    private int GetUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(value, out var userId)
            ? userId
            : throw new UnauthorizedException("User identifier claim is missing.");
    }
}
