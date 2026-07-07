using NewDotNetRandomProject.Models;

namespace NewDotNetRandomProject.Repositories;

public interface IDepartmentRepository
{
    Task<IReadOnlyCollection<DepartmentResponse>> GetDepartmentsAsync(bool includeInactive);
    Task<DepartmentResponse> UpsertDepartmentAsync(int? departmentId, UpsertDepartmentRequest request);
}
