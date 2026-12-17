using System.ComponentModel.DataAnnotations;

namespace ilyaeykov_kt_41_23.Filters.GradeFilters;

public class GradeYearFilter
{
    [Range(1, int.MaxValue)]
    public int Year { get; set; }
}
