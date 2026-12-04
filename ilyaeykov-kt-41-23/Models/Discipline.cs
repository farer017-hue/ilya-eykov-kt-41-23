namespace ilyaeykov_kt_41_23.Models;

public class Discipline
{
    public int DisciplineId { get; set; }
    public string DisciplineName { get; set; } = string.Empty;
    public bool IsHumanitarian { get; set; }
    public bool IsTechnical { get; set; }
    public bool IsDeleted { get; set; }

    public ICollection<Grade> Grades { get; set; } = new List<Grade>();
    public ICollection<Credit> Credits { get; set; } = new List<Credit>();
}
