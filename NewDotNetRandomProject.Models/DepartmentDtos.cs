using System.ComponentModel.DataAnnotations;

namespace NewDotNetRandomProject.Models;

public sealed record DepartmentResponse(
    int DepartmentId,
    string DepartmentCode,
    string DepartmentName,
    bool IsActive);

public sealed record UpsertDepartmentRequest(
    [Required, StringLength(20)] string DepartmentCode,
    [Required, StringLength(120)] string DepartmentName,
    bool IsActive = true);
