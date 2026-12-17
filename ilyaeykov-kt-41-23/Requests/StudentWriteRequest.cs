namespace ilyaeykov_kt_41_23.Requests;

public class StudentWriteRequest
{
    public int GroupId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string MiddleName { get; set; } = string.Empty;
}
