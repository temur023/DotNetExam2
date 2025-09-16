using ExamDotnet2.Data.Entities;
namespace ExamDotnet2.Services;

public interface IMemberService
{
    public Task<List<Member>> GetAllMembers();
    public Task<bool> UpdateMembers(Member member);
    public Task<bool> DeleteMember(int id);
    public Task<int> AddMember(Member member);
}