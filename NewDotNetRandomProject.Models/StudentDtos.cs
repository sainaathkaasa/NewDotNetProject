using System.ComponentModel.DataAnnotations;

namespace NewDotNetRandomProject.Models;

public sealed record LoginRequest(
    [Required] string UserName,
    [Required] string Password);

public sealed record LoginResponse(
    string AccessToken,
    DateTime ExpiresAtUtc,
    string TokenType = "Bearer");

public sealed record RegisterStudentRequest(
    [Required, StringLength(160)] string FullName,
    [Required, EmailAddress, StringLength(160)] string Email,
    [StringLength(20)] string? PhoneNumber,
    [Required, StringLength(80)] string Department,
    [Range(1, 4)] int CurrentYear,
    [Required, StringLength(30)] string RollNumber,
    [Required, StringLength(30)] string AdmissionNumber,
    [Required, StringLength(80)] string UserName,
    [Required, MinLength(8)] string Password);

public sealed record StudentResponse(
    int StudentId,
    int UserId,
    string RollNumber,
    string FullName,
    string Email,
    string Department,
    byte CurrentYear);

public sealed record SubjectResponse(
    int SubjectId,
    string SubjectCode,
    string SubjectName,
    byte AcademicYear,
    string Department);

public sealed record UpsertStudentMarkRequest(
    [Range(1, int.MaxValue)] int StudentId,
    [Range(1, int.MaxValue)] int SubjectId,
    [Range(0, 50)] decimal InternalMarks,
    [Range(0, 50)] decimal ExternalMarks);

public sealed record StudentMarkResponse(
    int MarkId,
    int StudentId,
    string StudentName,
    int SubjectId,
    string SubjectCode,
    string SubjectName,
    byte AcademicYear,
    decimal InternalMarks,
    decimal ExternalMarks,
    decimal TotalMarks,
    DateTime UpdatedAtUtc);

public sealed class AuthenticatedUser
{
    public int UserId { get; init; }
    public required string UserName { get; init; }
    public required string PasswordSalt { get; init; }
    public required string PasswordHash { get; init; }
    public required string FullName { get; init; }
    public required string RoleName { get; init; }
    public int? StudentId { get; init; }
    public int? CurrentYear { get; init; }
    public int? TeacherId { get; init; }
}
