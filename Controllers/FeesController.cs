using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewDotNetRandomProject.Exceptions;
using NewDotNetRandomProject.Models;
using NewDotNetRandomProject.Repositories;

namespace NewDotNetRandomProject.Controllers;

[ApiController]
[Authorize]
[Route("api/fees")]
public sealed class FeesController(IFeeRepository repository) : ControllerBase
{
    [HttpGet("students/{studentId:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(IReadOnlyCollection<StudentFeeResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<StudentFeeResponse>>> GetStudentFees(int studentId)
    {
        var fees = await repository.GetStudentFeesAsync(studentId);
        return Ok(fees);
    }

    [HttpGet("me")]
    [Authorize(Roles = "Student")]
    [ProducesResponseType(typeof(IReadOnlyCollection<StudentFeeResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<StudentFeeResponse>>> GetMyFees()
    {
        var studentIdClaim = User.FindFirstValue("studentId");
        if (!int.TryParse(studentIdClaim, out var studentId))
        {
            throw new UnauthorizedException("Student identifier claim is missing.");
        }

        var fees = await repository.GetStudentFeesAsync(studentId);
        return Ok(fees);
    }

    [HttpGet("summary")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(IReadOnlyCollection<FeeDashboardSummaryResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<FeeDashboardSummaryResponse>>> GetSummary()
    {
        var summary = await repository.GetDashboardSummaryAsync();
        return Ok(summary);
    }

    [HttpPost("payments")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(IReadOnlyCollection<StudentFeeResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<StudentFeeResponse>>> RecordPayment(
        RecordFeePaymentRequest request)
    {
        var fees = await repository.RecordPaymentAsync(GetUserId(), request);
        return Ok(fees);
    }

    private int GetUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(value, out var userId)
            ? userId
            : throw new UnauthorizedException("User identifier claim is missing.");
    }
}
