using ilyaeykov_kt_41_23.Database;
using ilyaeykov_kt_41_23.Filters.DisciplineFilters;
using ilyaeykov_kt_41_23.Models;
using ilyaeykov_kt_41_23.Requests;
using Microsoft.EntityFrameworkCore;

namespace ilyaeykov_kt_41_23.Interfaces;

public interface IDisciplineService
{
    Task<Discipline[]> GetDisciplinesAsync(DisciplineFilter filter, CancellationToken cancellationToken);
    Task<(DisciplineWriteResult Result, int DisciplineId)> AddDisciplineAsync(
        DisciplineWriteRequest request, CancellationToken cancellationToken);
    Task<DisciplineWriteResult> UpdateDisciplineAsync(
        int disciplineId, DisciplineWriteRequest request, CancellationToken cancellationToken);
    Task<DisciplineWriteResult> DeleteDisciplineAsync(int disciplineId, CancellationToken cancellationToken);
}

public enum DisciplineWriteResult
{
    Success,
    InvalidInput,
    DisciplineNotFound,
    DisciplineDeleted
}

public class DisciplineService : IDisciplineService
{
    private const int MaxNameLength = 100;
    private readonly StudentDbContext _context;

    public DisciplineService(StudentDbContext context)
    {
        _context = context;
    }

    public Task<Discipline[]> GetDisciplinesAsync(
        DisciplineFilter filter, CancellationToken cancellationToken)
    {
        IQueryable<Discipline> disciplines = _context.Disciplines;

        if (filter.IsHumanitarian is bool isHumanitarian)
        {
            disciplines = disciplines.Where(discipline => discipline.IsHumanitarian == isHumanitarian);
        }

        if (filter.IsTechnical is bool isTechnical)
        {
            disciplines = disciplines.Where(discipline => discipline.IsTechnical == isTechnical);
        }

        if (filter.IsDeleted is bool isDeleted)
        {
            disciplines = disciplines.Where(discipline => discipline.IsDeleted == isDeleted);
        }

        return disciplines.ToArrayAsync(cancellationToken);
    }

    public async Task<(DisciplineWriteResult Result, int DisciplineId)> AddDisciplineAsync(
        DisciplineWriteRequest request, CancellationToken cancellationToken)
    {
        if (!IsValidName(request.DisciplineName))
        {
            return (DisciplineWriteResult.InvalidInput, 0);
        }

        var discipline = new Discipline
        {
            DisciplineName = request.DisciplineName,
            IsHumanitarian = request.IsHumanitarian,
            IsTechnical = request.IsTechnical,
            IsDeleted = false
        };

        _context.Disciplines.Add(discipline);
        await _context.SaveChangesAsync(cancellationToken);
        return (DisciplineWriteResult.Success, discipline.DisciplineId);
    }

    public async Task<DisciplineWriteResult> UpdateDisciplineAsync(
        int disciplineId, DisciplineWriteRequest request, CancellationToken cancellationToken)
    {
        if (disciplineId <= 0 || !IsValidName(request.DisciplineName))
        {
            return DisciplineWriteResult.InvalidInput;
        }

        var discipline = await _context.Disciplines.SingleOrDefaultAsync(
            discipline => discipline.DisciplineId == disciplineId, cancellationToken);
        if (discipline is null)
        {
            return DisciplineWriteResult.DisciplineNotFound;
        }

        if (discipline.IsDeleted)
        {
            return DisciplineWriteResult.DisciplineDeleted;
        }

        discipline.DisciplineName = request.DisciplineName;
        discipline.IsHumanitarian = request.IsHumanitarian;
        discipline.IsTechnical = request.IsTechnical;
        await _context.SaveChangesAsync(cancellationToken);
        return DisciplineWriteResult.Success;
    }

    public async Task<DisciplineWriteResult> DeleteDisciplineAsync(
        int disciplineId, CancellationToken cancellationToken)
    {
        if (disciplineId <= 0)
        {
            return DisciplineWriteResult.InvalidInput;
        }

        var discipline = await _context.Disciplines.SingleOrDefaultAsync(
            discipline => discipline.DisciplineId == disciplineId, cancellationToken);
        if (discipline is null)
        {
            return DisciplineWriteResult.DisciplineNotFound;
        }

        if (!discipline.IsDeleted)
        {
            discipline.IsDeleted = true;
            await _context.SaveChangesAsync(cancellationToken);
        }

        return DisciplineWriteResult.Success;
    }

    private static bool IsValidName(string? name)
    {
        return !string.IsNullOrWhiteSpace(name) && name.Length <= MaxNameLength;
    }
}
