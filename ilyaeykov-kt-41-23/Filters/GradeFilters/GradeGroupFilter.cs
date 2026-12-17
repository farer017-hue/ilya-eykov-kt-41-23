using System.ComponentModel.DataAnnotations;

namespace ilyaeykov_kt_41_23.Filters.GradeFilters;

public class GradeGroupFilter
{
    [Range(1, int.MaxValue)]
    public int GroupId { get; set; }

    [Range(1, int.MaxValue)]
    public int DisciplineId { get; set; }
}
