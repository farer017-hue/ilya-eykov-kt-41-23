using ilyaeykov_kt_41_23.Filters.DisciplineFilters;
using ilyaeykov_kt_41_23.Interfaces;
using ilyaeykov_kt_41_23.Models;
using ilyaeykov_kt_41_23.Requests;
using Microsoft.AspNetCore.Mvc;

namespace ilyaeykov_kt_41_23.Controllers;

[ApiController]
[Route("[controller]")]
public class DisciplinesController : ControllerBase
{
    private readonly ILogger<DisciplinesController> _logger;
    private readonly IDisciplineService _disciplineService;

    public DisciplinesController(ILogger<DisciplinesController> logger, IDisciplineService disciplineService)
    {
        _logger = logger;
        _disciplineService = disciplineService;
    }

    [HttpPost]
    public async Task<ActionResult<Discipline[]>> GetDisciplinesAsync(
        [FromBody] DisciplineFilter filter, CancellationToken cancellationToken)
    {
        var disciplines = await _disciplineService.GetDisciplinesAsync(filter, cancellationToken);
        return Ok(disciplines);
    }

    [HttpPost("add")]
    public async Task<IActionResult> AddDisciplineAsync(
        [FromBody] DisciplineWriteRequest request, CancellationToken cancellationToken)
    {
        var (result, disciplineId) = await _disciplineService.AddDisciplineAsync(request, cancellationToken);
        return result == DisciplineWriteResult.Success
            ? Created($"{Request.PathBase}/Disciplines/{disciplineId}", new { disciplineId })
            : WriteFailure(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateDisciplineAsync(
        int id, [FromBody] DisciplineWriteRequest request, CancellationToken cancellationToken)
    {
        var result = await _disciplineService.UpdateDisciplineAsync(id, request, cancellationToken);
        return result == DisciplineWriteResult.Success ? NoContent() : WriteFailure(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteDisciplineAsync(int id, CancellationToken cancellationToken)
    {
        var result = await _disciplineService.DeleteDisciplineAsync(id, cancellationToken);
        return result == DisciplineWriteResult.Success ? NoContent() : WriteFailure(result);
    }

    private IActionResult WriteFailure(DisciplineWriteResult result)
    {
        return result switch
        {
            DisciplineWriteResult.InvalidInput => BadRequest(new { message = "Некорректные данные дисциплины." }),
            DisciplineWriteResult.DisciplineNotFound => NotFound(new { message = "Дисциплина не найдена." }),
            DisciplineWriteResult.DisciplineDeleted => Conflict(new { message = "Удалённую дисциплину нельзя редактировать." }),
            _ => throw new InvalidOperationException($"Unexpected discipline write result: {result}")
        };
    }
}
