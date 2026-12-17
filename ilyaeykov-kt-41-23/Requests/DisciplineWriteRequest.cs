namespace ilyaeykov_kt_41_23.Requests;

public class DisciplineWriteRequest
{
    public string DisciplineName { get; set; } = string.Empty;
    public bool IsHumanitarian { get; set; }
    public bool IsTechnical { get; set; }
}
