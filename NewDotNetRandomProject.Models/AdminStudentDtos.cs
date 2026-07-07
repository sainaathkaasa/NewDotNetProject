using System.ComponentModel.DataAnnotations;

namespace NewDotNetRandomProject.Models;

public sealed record StudentSearchRequest(
    string? Department,
    [Range(1, 4)] byte? CurrentYear,
    bool? IsActive,
    string? FeeStatus);

public sealed record StudentProfileResponse(
    int StudentId,
    int UserId,
    string RollNumber,
    string AdmissionNumber,
    string FullName,
    string Email,
    string? PhoneNumber,
    string Department,
    byte CurrentYear,
    bool IsActive,
    DateTime CreatedAtUtc,
    DateTime? DateOfBirth,
    string? Gender,
    string? Address,
    string? GuardianName,
    string? GuardianPhone,
    DateTime? AdmissionDate,
    string FeeStatus,
    decimal TotalFee,
    decimal PaidAmount,
    decimal BalanceAmount);

public sealed record UpdateStudentRequest(
    [Required, StringLength(160)] string FullName,
    [Required, EmailAddress, StringLength(160)] string Email,
    [StringLength(20)] string? PhoneNumber,
    [Required, StringLength(80)] string Department,
    [Range(1, 4)] byte CurrentYear,
    DateTime? DateOfBirth,
    [StringLength(20)] string? Gender,
    [StringLength(500)] string? Address,
    [StringLength(160)] string? GuardianName,
    [StringLength(20)] string? GuardianPhone,
    DateTime? AdmissionDate,
    bool IsActive = true);
