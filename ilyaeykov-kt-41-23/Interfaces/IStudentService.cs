using ilyaeykov_kt_41_23.Database;
using ilyaeykov_kt_41_23.Filters.StudentFilters;
using ilyaeykov_kt_41_23.Models;
using ilyaeykov_kt_41_23.Requests;
using Microsoft.EntityFrameworkCore;

namespace ilyaeykov_kt_41_23.Interfaces;

public interface IStudentService
{
    Task<Student[]> GetStudentsByGroupAsync(StudentGroupFilter filter, CancellationToken cancellationToken);
    Task<(StudentWriteResult Result, int StudentId)> AddStudentAsync(
        StudentWriteRequest request, CancellationToken cancellationToken);
    Task<StudentWriteResult> UpdateStudentAsync(
        int studentId, StudentWriteRequest request, CancellationToken cancellationToken);
    Task<StudentWriteResult> DeleteStudentAsync(int studentId, CancellationToken cancellationToken);
}

public enum StudentWriteResult
{
    Success,
    InvalidInput,
    GroupUnavailable,
    StudentNotFound,
    StudentDeleted
}

public class StudentService : IStudentService
{
    private const int MaxNameLength = 100;
    private readonly StudentDbContext _context;

    public StudentService(StudentDbContext context)
    {
        _context = context;
    }

    public Task<Student[]> GetStudentsByGroupAsync(
        StudentGroupFilter filter, CancellationToken cancellationToken)
    {
        IQueryable<Student> students = _context.Students;

        if (filter.GroupName is { Length: > 0 } groupName)
        {
            students = students.Where(student => student.Group.GroupName == groupName);
        }

        if (!string.IsNullOrWhiteSpace(filter.FullName))
        {
            var name = filter.FullName.Trim()
                .Replace("\\", "\\\\")
                .Replace("%", "\\%")
                .Replace("_", "\\_");
            var pattern = $"%{name}%";
            students = students.Where(student => EF.Functions.ILike(
                student.LastName + " " + student.FirstName + " " + student.MiddleName,
                pattern, "\\"));
        }

        if (filter.IsDeleted is bool isDeleted)
        {
            students = students.Where(student => student.IsDeleted == isDeleted);
        }

        return students.ToArrayAsync(cancellationToken);
    }

    public async Task<(StudentWriteResult Result, int StudentId)> AddStudentAsync(
        StudentWriteRequest request, CancellationToken cancellationToken)
    {
        if (!IsValid(request))
        {
            return (StudentWriteResult.InvalidInput, 0);
        }

        if (!await IsGroupAvailableAsync(request.GroupId, cancellationToken))
        {
            return (StudentWriteResult.GroupUnavailable, 0);
        }

        var student = new Student
        {
            GroupId = request.GroupId,
            FirstName = request.FirstName,
            LastName = request.LastName,
            MiddleName = request.MiddleName,
            IsDeleted = false
        };
        _context.Students.Add(student);
        await _context.SaveChangesAsync(cancellationToken);
        return (StudentWriteResult.Success, student.StudentId);
    }

    public async Task<StudentWriteResult> UpdateStudentAsync(
        int studentId, StudentWriteRequest request, CancellationToken cancellationToken)
    {
        if (studentId <= 0 || !IsValid(request))
        {
            return StudentWriteResult.InvalidInput;
        }

        var student = await _context.Students
            .SingleOrDefaultAsync(student => student.StudentId == studentId, cancellationToken);
        if (student is null)
        {
            return StudentWriteResult.StudentNotFound;
        }

        if (student.IsDeleted)
        {
            return StudentWriteResult.StudentDeleted;
        }

        if (!await IsGroupAvailableAsync(request.GroupId, cancellationToken))
        {
            return StudentWriteResult.GroupUnavailable;
        }

        student.GroupId = request.GroupId;
        student.FirstName = request.FirstName;
        student.LastName = request.LastName;
        student.MiddleName = request.MiddleName;
        await _context.SaveChangesAsync(cancellationToken);
        return StudentWriteResult.Success;
    }

    public async Task<StudentWriteResult> DeleteStudentAsync(
        int studentId, CancellationToken cancellationToken)
    {
        if (studentId <= 0)
        {
            return StudentWriteResult.InvalidInput;
        }

        var student = await _context.Students
            .SingleOrDefaultAsync(student => student.StudentId == studentId, cancellationToken);
        if (student is null)
        {
            return StudentWriteResult.StudentNotFound;
        }

        if (!student.IsDeleted)
        {
            student.IsDeleted = true;
            await _context.SaveChangesAsync(cancellationToken);
        }

        return StudentWriteResult.Success;
    }

    private Task<bool> IsGroupAvailableAsync(int groupId, CancellationToken cancellationToken)
    {
        return _context.Groups.AnyAsync(group => group.GroupId == groupId && !group.IsDeleted, cancellationToken);
    }

    private static bool IsValid(StudentWriteRequest request)
    {
        return request.GroupId > 0
            && !string.IsNullOrWhiteSpace(request.FirstName)
            && request.FirstName.Length <= MaxNameLength
            && !string.IsNullOrWhiteSpace(request.LastName)
            && request.LastName.Length <= MaxNameLength
            && request.MiddleName is { Length: <= MaxNameLength };
    }
}
