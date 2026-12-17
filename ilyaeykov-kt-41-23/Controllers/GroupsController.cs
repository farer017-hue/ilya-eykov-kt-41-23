using ilyaeykov_kt_41_23.Filters.GroupFilters;
using ilyaeykov_kt_41_23.Interfaces;
using ilyaeykov_kt_41_23.Models;
using ilyaeykov_kt_41_23.Requests;
using Microsoft.AspNetCore.Mvc;

namespace ilyaeykov_kt_41_23.Controllers;

[ApiController]
[Route("[controller]")]
public class GroupsController : ControllerBase
{
    private readonly ILogger<GroupsController> _logger;
    private readonly IGroupService _groupService;

    public GroupsController(ILogger<GroupsController> logger, IGroupService groupService)
    {
        _logger = logger;
        _groupService = groupService;
    }

    [HttpPost]
    public async Task<ActionResult<Group[]>> GetGroupsAsync(
        [FromBody] GroupFilter filter, CancellationToken cancellationToken)
    {
        var groups = await _groupService.GetGroupsAsync(filter, cancellationToken);
        return Ok(groups);
    }

    [HttpPost("add")]
    public async Task<IActionResult> AddGroupAsync(
        [FromBody] GroupWriteRequest request, CancellationToken cancellationToken)
    {
        var (result, groupId) = await _groupService.AddGroupAsync(request, cancellationToken);
        return result == GroupWriteResult.Success
            ? Created($"{Request.PathBase}/Groups/{groupId}", new { groupId })
            : WriteFailure(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateGroupAsync(
        int id, [FromBody] GroupWriteRequest request, CancellationToken cancellationToken)
    {
        var result = await _groupService.UpdateGroupAsync(id, request, cancellationToken);
        return result == GroupWriteResult.Success ? NoContent() : WriteFailure(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteGroupAsync(int id, CancellationToken cancellationToken)
    {
        var result = await _groupService.DeleteGroupAsync(id, cancellationToken);
        return result == GroupWriteResult.Success ? NoContent() : WriteFailure(result);
    }

    private IActionResult WriteFailure(GroupWriteResult result)
    {
        return result switch
        {
            GroupWriteResult.InvalidInput => BadRequest(new { message = "Некорректные данные группы." }),
            GroupWriteResult.GroupNotFound => NotFound(new { message = "Группа не найдена." }),
            GroupWriteResult.GroupDeleted => Conflict(new { message = "Удалённую группу нельзя редактировать." }),
            _ => throw new InvalidOperationException($"Unexpected group write result: {result}")
        };
    }
}
