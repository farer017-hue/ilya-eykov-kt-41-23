using ilyaeykov_kt_41_23.Filters.StudentFilters;
using ilyaeykov_kt_41_23.Interfaces;
using ilyaeykov_kt_41_23.Models;
using ilyaeykov_kt_41_23.Requests;
using Microsoft.AspNetCore.Mvc;

namespace ilyaeykov_kt_41_23.Controllers;

[ApiController]
[Route("[controller]")]
public class StudentsController : ControllerBase
{
    private readonly ILogger<StudentsController> _logger;
    private readonly IStudentService _studentService;

    public StudentsController(
        ILogger<StudentsController> logger,
        IStudentService studentService)
    {
        _logger = logger;
        _studentService = studentService;
    }

    [HttpPost]
    public async Task<ActionResult<Student[]>> GetStudentsByGroupAsync(
        [FromBody] StudentGroupFilter filter,
        CancellationToken cancellationToken)
    {
        var students = await _studentService.GetStudentsByGroupAsync(filter, cancellationToken);
        return Ok(students);
    }

    [HttpPost("add")]
    public async Task<IActionResult> AddStudentAsync(
        [FromBody] StudentWriteRequest request, CancellationToken cancellationToken)
    {
        var (result, studentId) = await _studentService.AddStudentAsync(request, cancellationToken);
        return result == StudentWriteResult.Success
            ? Created($"{Request.PathBase}/Students/{studentId}", new { studentId })
            : WriteFailure(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateStudentAsync(
        int id, [FromBody] StudentWriteRequest request, CancellationToken cancellationToken)
    {
        var result = await _studentService.UpdateStudentAsync(id, request, cancellationToken);
        return result == StudentWriteResult.Success ? NoContent() : WriteFailure(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteStudentAsync(int id, CancellationToken cancellationToken)
    {
        var result = await _studentService.DeleteStudentAsync(id, cancellationToken);
        return result == StudentWriteResult.Success ? NoContent() : WriteFailure(result);
    }

    private IActionResult WriteFailure(StudentWriteResult result)
    {
        return result switch
        {
            StudentWriteResult.InvalidInput => BadRequest(new { message = "Некорректные данные студента." }),
            StudentWriteResult.GroupUnavailable => BadRequest(new { message = "Группа не найдена или удалена." }),
            StudentWriteResult.StudentNotFound => NotFound(new { message = "Студент не найден." }),
            StudentWriteResult.StudentDeleted => Conflict(new { message = "Удалённого студента нельзя редактировать." }),
            _ => throw new InvalidOperationException($"Unexpected student write result: {result}")
        };
    }
}
