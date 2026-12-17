using System.ComponentModel.DataAnnotations;

namespace ilyaeykov_kt_41_23.Filters.GradeFilters;

public class StudentGradeFilter
{
    [Range(1, int.MaxValue)]
    public int StudentId { get; set; }

    [Range(1, int.MaxValue)]
    public int? DisciplineId { get; set; }

    [Range(1, int.MaxValue)]
    public int? Year { get; set; }
}
