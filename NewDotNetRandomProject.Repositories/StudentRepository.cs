using System.Data;
using Dapper;
using NewDotNetRandomProject.Caching;
using NewDotNetRandomProject.Data;
using NewDotNetRandomProject.Models;

namespace NewDotNetRandomProject.Repositories;

public sealed class StudentRepository(
    IDbConnectionFactory connectionFactory,
    ICacheService cacheService) : IStudentRepository
{
    public async Task<StudentResponse> RegisterStudentAsync(
        RegisterStudentRequest request,
        string passwordSalt,
        string passwordHash)
    {
        using var connection = connectionFactory.CreateConnection();
        var student = await connection.QuerySingleAsync<StudentResponse>(
            "dbo.usp_RegisterStudent",
            new
            {
                request.FullName,
                request.Email,
                request.PhoneNumber,
                request.Department,
                request.CurrentYear,
                request.RollNumber,
                request.AdmissionNumber,
                request.UserName,
                PasswordSalt = passwordSalt,
                PasswordHash = passwordHash
            },
            commandType: CommandType.StoredProcedure);

        await InvalidateStudentCachesAsync(student.StudentId);
        return student;
    }

    public async Task<IReadOnlyCollection<StudentProfileResponse>> GetStudentsAsync(StudentSearchRequest request)
    {
        return await cacheService.GetOrCreateAsync(
            CacheKeys.Students(request),
            async () =>
            {
                using var connection = connectionFactory.CreateConnection();
                var students = await connection.QueryAsync<StudentProfileResponse>(
                    "dbo.usp_GetStudents",
                    new
                    {
                        request.Department,
                        request.CurrentYear,
                        request.IsActive,
                        request.FeeStatus
                    },
                    commandType: CommandType.StoredProcedure);

                return students.AsList();
            });
    }

    public async Task<StudentProfileResponse?> GetStudentProfileAsync(int studentId)
    {
        return await cacheService.GetOrCreateAsync(
            CacheKeys.StudentProfile(studentId),
            async () =>
            {
                using var connection = connectionFactory.CreateConnection();
                return await connection.QuerySingleOrDefaultAsync<StudentProfileResponse>(
                    "dbo.usp_GetStudentProfile",
                    new { StudentId = studentId },
                    commandType: CommandType.StoredProcedure);
            });
    }

    public async Task<StudentProfileResponse> UpdateStudentAsync(int studentId, UpdateStudentRequest request)
    {
        using var connection = connectionFactory.CreateConnection();
        var student = await connection.QuerySingleAsync<StudentProfileResponse>(
            "dbo.usp_UpdateStudent",
            new
            {
                StudentId = studentId,
                request.FullName,
                request.Email,
                request.PhoneNumber,
                request.Department,
                request.CurrentYear,
                request.DateOfBirth,
                request.Gender,
                request.Address,
                request.GuardianName,
                request.GuardianPhone,
                request.AdmissionDate,
                request.IsActive
            },
            commandType: CommandType.StoredProcedure);

        await InvalidateStudentCachesAsync(studentId);
        return student;
    }

    public async Task DeactivateStudentAsync(int studentId)
    {
        using var connection = connectionFactory.CreateConnection();
        await connection.ExecuteAsync(
            "dbo.usp_DeactivateStudent",
            new { StudentId = studentId },
            commandType: CommandType.StoredProcedure);

        await InvalidateStudentCachesAsync(studentId);
    }

    public async Task<StudentMarkResponse> UpsertMarkAsync(int teacherUserId, UpsertStudentMarkRequest request)
    {
        using var connection = connectionFactory.CreateConnection();
        var mark = await connection.QuerySingleAsync<StudentMarkResponse>(
            "dbo.usp_UpsertStudentMark",
            new
            {
                TeacherUserId = teacherUserId,
                request.StudentId,
                request.SubjectId,
                request.InternalMarks,
                request.ExternalMarks
            },
            commandType: CommandType.StoredProcedure);

        await cacheService.RemoveByPrefixAsync(CacheKeys.StudentsPrefix);
        return mark;
    }

    public async Task<IReadOnlyCollection<StudentMarkResponse>> GetMarksAsync(
        int requestingUserId,
        string requestingRole,
        int? studentId)
    {
        using var connection = connectionFactory.CreateConnection();
        var marks = await connection.QueryAsync<StudentMarkResponse>(
            "dbo.usp_GetStudentMarks",
            new
            {
                RequestingUserId = requestingUserId,
                RequestingRole = requestingRole,
                StudentId = studentId
            },
            commandType: CommandType.StoredProcedure);

        return marks.AsList();
    }

    public async Task<IReadOnlyCollection<SubjectResponse>> GetSubjectsAsync(int? academicYear)
    {
        return await cacheService.GetOrCreateAsync(
            CacheKeys.Subjects(academicYear),
            async () =>
            {
                using var connection = connectionFactory.CreateConnection();
                var subjects = await connection.QueryAsync<SubjectResponse>(
                    "dbo.usp_GetSubjectsForYear",
                    new { AcademicYear = academicYear },
                    commandType: CommandType.StoredProcedure);

                return subjects.AsList();
            });
    }

    private async Task InvalidateStudentCachesAsync(int studentId)
    {
        await cacheService.RemoveAsync(CacheKeys.StudentProfile(studentId));
        await cacheService.RemoveByPrefixAsync(CacheKeys.StudentsPrefix);
        await cacheService.RemoveByPrefixAsync(CacheKeys.FeesPrefix);
    }
}
