using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewDotNetRandomProject.Models;
using NewDotNetRandomProject.Repositories;

namespace NewDotNetRandomProject.Controllers;

[ApiController]
[Authorize]
[Route("api/departments")]
public sealed class DepartmentsController(IDepartmentRepository repository) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyCollection<DepartmentResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<DepartmentResponse>>> GetDepartments(
        [FromQuery] bool includeInactive = false)
    {
        var departments = await repository.GetDepartmentsAsync(includeInactive);
        return Ok(departments);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(DepartmentResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<DepartmentResponse>> CreateDepartment(UpsertDepartmentRequest request)
    {
        var department = await repository.UpsertDepartmentAsync(null, request);
        return CreatedAtAction(nameof(GetDepartments), new { includeInactive = true }, department);
    }

    [HttpPut("{departmentId:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(DepartmentResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<DepartmentResponse>> UpdateDepartment(
        int departmentId,
        UpsertDepartmentRequest request)
    {
        var department = await repository.UpsertDepartmentAsync(departmentId, request);
        return Ok(department);
    }
}
