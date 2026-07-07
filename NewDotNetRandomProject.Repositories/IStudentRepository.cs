using NewDotNetRandomProject.Models;

namespace NewDotNetRandomProject.Repositories;

public interface IStudentRepository
{
    Task<StudentResponse> RegisterStudentAsync(RegisterStudentRequest request, string passwordSalt, string passwordHash);
    Task<IReadOnlyCollection<StudentProfileResponse>> GetStudentsAsync(StudentSearchRequest request);
    Task<StudentProfileResponse?> GetStudentProfileAsync(int studentId);
    Task<StudentProfileResponse> UpdateStudentAsync(int studentId, UpdateStudentRequest request);
    Task DeactivateStudentAsync(int studentId);
    Task<StudentMarkResponse> UpsertMarkAsync(int teacherUserId, UpsertStudentMarkRequest request);
    Task<IReadOnlyCollection<StudentMarkResponse>> GetMarksAsync(int requestingUserId, string requestingRole, int? studentId);
    Task<IReadOnlyCollection<SubjectResponse>> GetSubjectsAsync(int? academicYear);
}
