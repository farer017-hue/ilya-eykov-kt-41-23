namespace ilyaeykov_kt_41_23.Models;

public class Group
{
    public int GroupId { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public int Year { get; set; }
    public bool IsDeleted { get; set; }

    public ICollection<Student> Students { get; set; } = new List<Student>();
}
