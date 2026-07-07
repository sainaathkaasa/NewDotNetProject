using System.Data;
using Dapper;
using NewDotNetRandomProject.Caching;
using NewDotNetRandomProject.Data;
using NewDotNetRandomProject.Models;

namespace NewDotNetRandomProject.Repositories;

public sealed class DepartmentRepository(
    IDbConnectionFactory connectionFactory,
    ICacheService cacheService) : IDepartmentRepository
{
    public async Task<IReadOnlyCollection<DepartmentResponse>> GetDepartmentsAsync(bool includeInactive)
    {
        return await cacheService.GetOrCreateAsync(
            CacheKeys.Departments(includeInactive),
            async () =>
            {
                using var connection = connectionFactory.CreateConnection();
                var departments = await connection.QueryAsync<DepartmentResponse>(
                    "dbo.usp_GetDepartments",
                    new { IncludeInactive = includeInactive },
                    commandType: CommandType.StoredProcedure);

                return departments.AsList();
            });
    }

    public async Task<DepartmentResponse> UpsertDepartmentAsync(int? departmentId, UpsertDepartmentRequest request)
    {
        using var connection = connectionFactory.CreateConnection();
        var department = await connection.QuerySingleAsync<DepartmentResponse>(
            "dbo.usp_UpsertDepartment",
            new
            {
                DepartmentId = departmentId,
                request.DepartmentCode,
                request.DepartmentName,
                request.IsActive
            },
            commandType: CommandType.StoredProcedure);

        await cacheService.RemoveByPrefixAsync(CacheKeys.DepartmentsPrefix);
        await cacheService.RemoveByPrefixAsync(CacheKeys.SubjectsPrefix);
        await cacheService.RemoveByPrefixAsync(CacheKeys.StudentsPrefix);
        return department;
    }
}
