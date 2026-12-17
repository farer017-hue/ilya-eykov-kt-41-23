using ilyaeykov_kt_41_23.Database;
using ilyaeykov_kt_41_23.Filters.GradeFilters;
using ilyaeykov_kt_41_23.Models;
using ilyaeykov_kt_41_23.Requests;
using Microsoft.EntityFrameworkCore;

namespace ilyaeykov_kt_41_23.Interfaces;

public interface IGradeService
{
    Task<double?> GetAverageByGroupAsync(GradeGroupFilter filter, CancellationToken cancellationToken);
    Task<Grade[]> GetByStudentAsync(StudentGradeFilter filter, CancellationToken cancellationToken);
    Task<double?> GetAverageByYearAsync(GradeYearFilter filter, CancellationToken cancellationToken);
    Task<(GradeWriteResult Result, int GradeId)> AddGradeAsync(
        GradeWriteRequest request, CancellationToken cancellationToken);
    Task<GradeWriteResult> UpdateGradeAsync(
        int gradeId, GradeWriteRequest request, CancellationToken cancellationToken);
}

public enum GradeWriteResult
{
    Success,
    InvalidInput,
    GradeNotFound,
    StudentNotFound,
    DisciplineNotFound,
    RelatedRecordDeleted
}

public class GradeService : IGradeService
{
    private readonly StudentDbContext _context;

    public GradeService(StudentDbContext context)
    {
        _context = context;
    }

    public Task<double?> GetAverageByGroupAsync(
        GradeGroupFilter filter, CancellationToken cancellationToken)
    {
        return CurrentGrades()
            .Where(grade => grade.Student.GroupId == filter.GroupId && grade.DisciplineId == filter.DisciplineId)
            .AverageAsync(grade => (double?)grade.Value, cancellationToken);
    }

    public Task<Grade[]> GetByStudentAsync(StudentGradeFilter filter, CancellationToken cancellationToken)
    {
        var grades = CurrentGrades().Where(grade => grade.StudentId == filter.StudentId);

        if (filter.DisciplineId is int disciplineId)
        {
            grades = grades.Where(grade => grade.DisciplineId == disciplineId);
        }

        if (filter.Year is int year)
        {
            grades = grades.Where(grade => grade.Year == year);
        }

        return grades.ToArrayAsync(cancellationToken);
    }

    public Task<double?> GetAverageByYearAsync(GradeYearFilter filter, CancellationToken cancellationToken)
    {
        return CurrentGrades()
            .Where(grade => grade.Year == filter.Year)
            .AverageAsync(grade => (double?)grade.Value, cancellationToken);
    }

    public async Task<(GradeWriteResult Result, int GradeId)> AddGradeAsync(
        GradeWriteRequest request, CancellationToken cancellationToken)
    {
        if (!IsValid(request))
        {
            return (GradeWriteResult.InvalidInput, 0);
        }

        var validation = await CheckRelatedRecordsAsync(request, cancellationToken);
        if (validation != GradeWriteResult.Success)
        {
            return (validation, 0);
        }

        var grade = new Grade
        {
            StudentId = request.StudentId,
            DisciplineId = request.DisciplineId,
            Value = request.Value,
            Year = request.Year
        };

        _context.Grades.Add(grade);
        await _context.SaveChangesAsync(cancellationToken);
        return (GradeWriteResult.Success, grade.GradeId);
    }

    public async Task<GradeWriteResult> UpdateGradeAsync(
        int gradeId, GradeWriteRequest request, CancellationToken cancellationToken)
    {
        if (gradeId <= 0 || !IsValid(request))
        {
            return GradeWriteResult.InvalidInput;
        }

        var existing = await _context.Grades
            .Where(grade => grade.GradeId == gradeId)
            .Select(grade => new
            {
                Grade = grade,
                HasDeletedReference = grade.Student.IsDeleted
                    || grade.Student.Group.IsDeleted || grade.Discipline.IsDeleted
            })
            .SingleOrDefaultAsync(cancellationToken);
        if (existing is null)
        {
            return GradeWriteResult.GradeNotFound;
        }

        if (existing.HasDeletedReference)
        {
            return GradeWriteResult.RelatedRecordDeleted;
        }

        var validation = await CheckRelatedRecordsAsync(request, cancellationToken);
        if (validation != GradeWriteResult.Success)
        {
            return validation;
        }

        existing.Grade.StudentId = request.StudentId;
        existing.Grade.DisciplineId = request.DisciplineId;
        existing.Grade.Value = request.Value;
        existing.Grade.Year = request.Year;
        await _context.SaveChangesAsync(cancellationToken);
        return GradeWriteResult.Success;
    }

    private IQueryable<Grade> CurrentGrades()
    {
        return _context.Grades.AsNoTracking().Where(grade =>
            !grade.Student.IsDeleted && !grade.Student.Group.IsDeleted && !grade.Discipline.IsDeleted);
    }

    private async Task<GradeWriteResult> CheckRelatedRecordsAsync(
        GradeWriteRequest request, CancellationToken cancellationToken)
    {
        var student = await _context.Students
            .Where(student => student.StudentId == request.StudentId)
            .Select(student => new { IsDeleted = student.IsDeleted || student.Group.IsDeleted })
            .SingleOrDefaultAsync(cancellationToken);
        if (student is null)
        {
            return GradeWriteResult.StudentNotFound;
        }

        var discipline = await _context.Disciplines
            .Where(discipline => discipline.DisciplineId == request.DisciplineId)
            .Select(discipline => new { discipline.IsDeleted })
            .SingleOrDefaultAsync(cancellationToken);
        if (discipline is null)
        {
            return GradeWriteResult.DisciplineNotFound;
        }

        return student.IsDeleted || discipline.IsDeleted
            ? GradeWriteResult.RelatedRecordDeleted
            : GradeWriteResult.Success;
    }

    private static bool IsValid(GradeWriteRequest request)
    {
        return request.StudentId > 0 && request.DisciplineId > 0
            && request.Value is >= 2 and <= 5 && request.Year > 0;
    }
}
