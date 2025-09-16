namespace ExamDotnet2.Data.Entities;

public class Member
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public int Phone { get; set; }
    public string Email { get; set; }
    public DateTime JoinedAt { get; set; }
    public bool IsActive { get; set; }
}