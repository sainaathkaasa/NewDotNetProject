using System.ComponentModel.DataAnnotations;

namespace NewDotNetRandomProject.Models;

public sealed record StudentFeeResponse(
    int StudentFeeId,
    int StudentId,
    string RollNumber,
    string StudentName,
    string Department,
    byte CurrentYear,
    decimal TotalAmount,
    decimal PaidAmount,
    decimal BalanceAmount,
    string FeeStatus,
    DateTime? LastPaymentDateUtc);

public sealed record RecordFeePaymentRequest(
    [Range(1, int.MaxValue)] int StudentId,
    [Range(0.01, double.MaxValue)] decimal Amount,
    [StringLength(40)] string? PaymentMode,
    [StringLength(80)] string? ReferenceNumber,
    [StringLength(300)] string? Remarks);

public sealed record FeeDashboardSummaryResponse(
    string FeeStatus,
    int StudentCount,
    decimal TotalFee,
    decimal PaidAmount,
    decimal BalanceAmount);
