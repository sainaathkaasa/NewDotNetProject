using System.Data;
using Dapper;
using NewDotNetRandomProject.Caching;
using NewDotNetRandomProject.Data;
using NewDotNetRandomProject.Models;

namespace NewDotNetRandomProject.Repositories;

public sealed class FeeRepository(
    IDbConnectionFactory connectionFactory,
    ICacheService cacheService) : IFeeRepository
{
    public async Task<IReadOnlyCollection<StudentFeeResponse>> GetStudentFeesAsync(int? studentId)
    {
        return await cacheService.GetOrCreateAsync(
            CacheKeys.StudentFees(studentId),
            async () =>
            {
                using var connection = connectionFactory.CreateConnection();
                var fees = await connection.QueryAsync<StudentFeeResponse>(
                    "dbo.usp_GetStudentFeeSummary",
                    new { StudentId = studentId },
                    commandType: CommandType.StoredProcedure);

                return fees.AsList();
            },
            TimeSpan.FromMinutes(5));
    }

    public async Task<IReadOnlyCollection<StudentFeeResponse>> RecordPaymentAsync(
        int receivedByUserId,
        RecordFeePaymentRequest request)
    {
        using var connection = connectionFactory.CreateConnection();
        var fees = await connection.QueryAsync<StudentFeeResponse>(
            "dbo.usp_RecordFeePayment",
            new
            {
                request.StudentId,
                request.Amount,
                request.PaymentMode,
                request.ReferenceNumber,
                request.Remarks,
                ReceivedByUserId = receivedByUserId
            },
            commandType: CommandType.StoredProcedure);

        await cacheService.RemoveAsync(CacheKeys.StudentFees(request.StudentId));
        await cacheService.RemoveAsync(CacheKeys.StudentFees(null));
        await cacheService.RemoveAsync(CacheKeys.FeeDashboard());
        await cacheService.RemoveByPrefixAsync(CacheKeys.StudentsPrefix);

        return fees.AsList();
    }

    public async Task<IReadOnlyCollection<FeeDashboardSummaryResponse>> GetDashboardSummaryAsync()
    {
        return await cacheService.GetOrCreateAsync(
            CacheKeys.FeeDashboard(),
            async () =>
            {
                using var connection = connectionFactory.CreateConnection();
                var summary = await connection.QueryAsync<FeeDashboardSummaryResponse>(
                    "dbo.usp_GetFeeDashboardSummary",
                    commandType: CommandType.StoredProcedure);

                return summary.AsList();
            },
            TimeSpan.FromMinutes(5));
    }
}
