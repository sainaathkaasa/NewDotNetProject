using NewDotNetRandomProject.Models;

namespace NewDotNetRandomProject.Caching;

public static class CacheKeys
{
    public const string KeyIndex = "cache:index";
    public const string DepartmentsPrefix = "departments:";
    public const string SubjectsPrefix = "subjects:";
    public const string StudentsPrefix = "students:";
    public const string FeesPrefix = "fees:";

    public static string Departments(bool includeInactive)
    {
        return $"{DepartmentsPrefix}includeInactive:{includeInactive}";
    }

    public static string Subjects(int? academicYear)
    {
        return $"{SubjectsPrefix}year:{academicYear?.ToString() ?? "all"}";
    }

    public static string Students(StudentSearchRequest request)
    {
        return $"{StudentsPrefix}list:department:{request.Department ?? "all"}:year:{request.CurrentYear?.ToString() ?? "all"}:active:{request.IsActive?.ToString() ?? "all"}:fee:{request.FeeStatus ?? "all"}";
    }

    public static string StudentProfile(int studentId)
    {
        return $"{StudentsPrefix}profile:{studentId}";
    }

    public static string StudentFees(int? studentId)
    {
        return $"{FeesPrefix}student:{studentId?.ToString() ?? "all"}";
    }

    public static string FeeDashboard()
    {
        return $"{FeesPrefix}dashboard";
    }
}
