using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewDotNetRandomProject.Exceptions;
using NewDotNetRandomProject.Models;
using NewDotNetRandomProject.Repositories;
using NewDotNetRandomProject.Services;

namespace NewDotNetRandomProject.Controllers;

[ApiController]
[Authorize]
[Route("api/students")]
public sealed class StudentsController(
    IStudentRepository repository,
    IPasswordHasher passwordHasher) : ControllerBase
{
    [HttpGet]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(IReadOnlyCollection<StudentProfileResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<StudentProfileResponse>>> GetStudents(
        [FromQuery] string? department,
        [FromQuery] byte? currentYear,
        [FromQuery] bool? isActive,
        [FromQuery] string? feeStatus)
    {
        var students = await repository.GetStudentsAsync(
            new StudentSearchRequest(department, currentYear, isActive, feeStatus));

        return Ok(students);
    }

    [HttpGet("{studentId:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(StudentProfileResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StudentProfileResponse>> GetStudentProfile(int studentId)
    {
        var student = await repository.GetStudentProfileAsync(studentId);
        return student is null
            ? throw new NotFoundException($"Student with id {studentId} was not found.")
            : Ok(student);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(StudentResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<StudentResponse>> RegisterStudent(RegisterStudentRequest request)
    {
        var salt = passwordHasher.CreateSalt();
        var hash = passwordHasher.HashPassword(salt, request.Password);
        var student = await repository.RegisterStudentAsync(request, salt, hash);

        return CreatedAtAction(nameof(GetStudentMarks), new { studentId = student.StudentId }, student);
    }

    [HttpPut("{studentId:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(StudentProfileResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<StudentProfileResponse>> UpdateStudent(
        int studentId,
        UpdateStudentRequest request)
    {
        var student = await repository.UpdateStudentAsync(studentId, request);
        return Ok(student);
    }

    [HttpDelete("{studentId:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeactivateStudent(int studentId)
    {
        await repository.DeactivateStudentAsync(studentId);
        return NoContent();
    }

    [HttpGet("{studentId:int}/marks")]
    [Authorize(Roles = "Admin,Teacher")]
    [ProducesResponseType(typeof(IReadOnlyCollection<StudentMarkResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<StudentMarkResponse>>> GetStudentMarks(int studentId)
    {
        var marks = await repository.GetMarksAsync(GetUserId(), GetRole(), studentId);
        return Ok(marks);
    }

    [HttpGet("me/marks")]
    [Authorize(Roles = "Student")]
    [ProducesResponseType(typeof(IReadOnlyCollection<StudentMarkResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<StudentMarkResponse>>> GetMyMarks()
    {
        var marks = await repository.GetMarksAsync(GetUserId(), "Student", null);
        return Ok(marks);
    }

    private int GetUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(value, out var userId)
            ? userId
            : throw new UnauthorizedException("User identifier claim is missing.");
    }

    private string GetRole()
    {
        return User.FindFirstValue(ClaimTypes.Role)
            ?? throw new UnauthorizedException("Role claim is missing.");
    }
}
