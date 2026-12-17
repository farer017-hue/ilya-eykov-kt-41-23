using ilyaeykov_kt_41_23.Database;
using ilyaeykov_kt_41_23.Filters.GroupFilters;
using ilyaeykov_kt_41_23.Models;
using ilyaeykov_kt_41_23.Requests;
using Microsoft.EntityFrameworkCore;

namespace ilyaeykov_kt_41_23.Interfaces;

public interface IGroupService
{
    Task<Group[]> GetGroupsAsync(GroupFilter filter, CancellationToken cancellationToken);
    Task<(GroupWriteResult Result, int GroupId)> AddGroupAsync(
        GroupWriteRequest request, CancellationToken cancellationToken);
    Task<GroupWriteResult> UpdateGroupAsync(
        int groupId, GroupWriteRequest request, CancellationToken cancellationToken);
    Task<GroupWriteResult> DeleteGroupAsync(int groupId, CancellationToken cancellationToken);
}

public enum GroupWriteResult
{
    Success,
    InvalidInput,
    GroupNotFound,
    GroupDeleted
}

public class GroupService : IGroupService
{
    private const int MaxTextLength = 100;
    private readonly StudentDbContext _context;

    public GroupService(StudentDbContext context)
    {
        _context = context;
    }

    public Task<Group[]> GetGroupsAsync(GroupFilter filter, CancellationToken cancellationToken)
    {
        IQueryable<Group> groups = _context.Groups;

        if (filter.Specialty is { Length: > 0 } specialty)
        {
            groups = groups.Where(group => group.Specialty == specialty);
        }

        if (filter.Year is int year)
        {
            groups = groups.Where(group => group.Year == year);
        }

        if (filter.IsDeleted is bool isDeleted)
        {
            groups = groups.Where(group => group.IsDeleted == isDeleted);
        }

        return groups.ToArrayAsync(cancellationToken);
    }

    public async Task<(GroupWriteResult Result, int GroupId)> AddGroupAsync(
        GroupWriteRequest request, CancellationToken cancellationToken)
    {
        if (!IsValid(request))
        {
            return (GroupWriteResult.InvalidInput, 0);
        }

        var group = new Group
        {
            GroupName = request.GroupName,
            Specialty = request.Specialty,
            Year = request.Year,
            IsDeleted = false
        };

        _context.Groups.Add(group);
        await _context.SaveChangesAsync(cancellationToken);
        return (GroupWriteResult.Success, group.GroupId);
    }

    public async Task<GroupWriteResult> UpdateGroupAsync(
        int groupId, GroupWriteRequest request, CancellationToken cancellationToken)
    {
        if (groupId <= 0 || !IsValid(request))
        {
            return GroupWriteResult.InvalidInput;
        }

        var group = await _context.Groups
            .SingleOrDefaultAsync(group => group.GroupId == groupId, cancellationToken);
        if (group is null)
        {
            return GroupWriteResult.GroupNotFound;
        }

        if (group.IsDeleted)
        {
            return GroupWriteResult.GroupDeleted;
        }

        group.GroupName = request.GroupName;
        group.Specialty = request.Specialty;
        group.Year = request.Year;
        await _context.SaveChangesAsync(cancellationToken);
        return GroupWriteResult.Success;
    }

    public async Task<GroupWriteResult> DeleteGroupAsync(int groupId, CancellationToken cancellationToken)
    {
        if (groupId <= 0)
        {
            return GroupWriteResult.InvalidInput;
        }

        var group = await _context.Groups
            .Include(group => group.Students)
            .SingleOrDefaultAsync(group => group.GroupId == groupId, cancellationToken);
        if (group is null)
        {
            return GroupWriteResult.GroupNotFound;
        }

        group.IsDeleted = true;
        foreach (var student in group.Students)
        {
            student.IsDeleted = true;
        }

        await _context.SaveChangesAsync(cancellationToken);
        return GroupWriteResult.Success;
    }

    private static bool IsValid(GroupWriteRequest request)
    {
        return request.Year > 0
            && !string.IsNullOrWhiteSpace(request.GroupName)
            && request.GroupName.Length <= MaxTextLength
            && !string.IsNullOrWhiteSpace(request.Specialty)
            && request.Specialty.Length <= MaxTextLength;
    }
}
