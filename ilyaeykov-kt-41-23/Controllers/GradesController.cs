using ilyaeykov_kt_41_23.Filters.GradeFilters;
using ilyaeykov_kt_41_23.Interfaces;
using ilyaeykov_kt_41_23.Models;
using ilyaeykov_kt_41_23.Requests;
using Microsoft.AspNetCore.Mvc;

namespace ilyaeykov_kt_41_23.Controllers;

[ApiController]
[Route("[controller]")]
public class GradesController : ControllerBase
{
    private readonly ILogger<GradesController> _logger;
    private readonly IGradeService _gradeService;

    public GradesController(ILogger<GradesController> logger, IGradeService gradeService)
    {
        _logger = logger;
        _gradeService = gradeService;
    }

    [HttpPost("average-by-group")]
    public async Task<IActionResult> GetAverageByGroupAsync(
        [FromBody] GradeGroupFilter filter, CancellationToken cancellationToken)
    {
        var averageGrade = await _gradeService.GetAverageByGroupAsync(filter, cancellationToken);
        return Ok(new { averageGrade });
    }

    [HttpPost("by-student")]
    public async Task<ActionResult<Grade[]>> GetByStudentAsync(
        [FromBody] StudentGradeFilter filter, CancellationToken cancellationToken)
    {
        var grades = await _gradeService.GetByStudentAsync(filter, cancellationToken);
        return Ok(grades);
    }

    [HttpPost("average-by-year")]
    public async Task<IActionResult> GetAverageByYearAsync(
        [FromBody] GradeYearFilter filter, CancellationToken cancellationToken)
    {
        var averageGrade = await _gradeService.GetAverageByYearAsync(filter, cancellationToken);
        return Ok(new { averageGrade });
    }

    [HttpPost("add")]
    public async Task<IActionResult> AddGradeAsync(
        [FromBody] GradeWriteRequest request, CancellationToken cancellationToken)
    {
        var (result, gradeId) = await _gradeService.AddGradeAsync(request, cancellationToken);
        return result == GradeWriteResult.Success
            ? Created($"{Request.PathBase}/Grades/{gradeId}", new { gradeId })
            : WriteFailure(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateGradeAsync(
        int id, [FromBody] GradeWriteRequest request, CancellationToken cancellationToken)
    {
        var result = await _gradeService.UpdateGradeAsync(id, request, cancellationToken);
        return result == GradeWriteResult.Success ? NoContent() : WriteFailure(result);
    }

    private IActionResult WriteFailure(GradeWriteResult result)
    {
        return result switch
        {
            GradeWriteResult.InvalidInput => BadRequest(new { message = "Некорректные данные оценки." }),
            GradeWriteResult.GradeNotFound => NotFound(new { message = "Оценка не найдена." }),
            GradeWriteResult.StudentNotFound => NotFound(new { message = "Студент не найден." }),
            GradeWriteResult.DisciplineNotFound => NotFound(new { message = "Дисциплина не найдена." }),
            GradeWriteResult.RelatedRecordDeleted => Conflict(new
            {
                message = "Операция недоступна для оценки, связанной с удалённым студентом, группой или дисциплиной."
            }),
            _ => throw new InvalidOperationException($"Unexpected grade write result: {result}")
        };
    }
}
