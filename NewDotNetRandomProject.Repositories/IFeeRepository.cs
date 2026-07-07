using NewDotNetRandomProject.Models;

namespace NewDotNetRandomProject.Repositories;

public interface IFeeRepository
{
    Task<IReadOnlyCollection<StudentFeeResponse>> GetStudentFeesAsync(int? studentId);
    Task<IReadOnlyCollection<StudentFeeResponse>> RecordPaymentAsync(int receivedByUserId, RecordFeePaymentRequest request);
    Task<IReadOnlyCollection<FeeDashboardSummaryResponse>> GetDashboardSummaryAsync();
}
