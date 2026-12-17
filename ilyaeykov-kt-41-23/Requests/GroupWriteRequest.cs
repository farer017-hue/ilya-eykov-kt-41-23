namespace ilyaeykov_kt_41_23.Requests;

public class GroupWriteRequest
{
    public string GroupName { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public int Year { get; set; }
}
