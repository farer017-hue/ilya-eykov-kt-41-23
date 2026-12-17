namespace ilyaeykov_kt_41_23.Requests;

public class GradeWriteRequest
{
    public int StudentId { get; set; }
    public int DisciplineId { get; set; }
    public int Value { get; set; }
    public int Year { get; set; }
}
