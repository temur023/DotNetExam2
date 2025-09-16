using Dapper;
using ExamDotnet2.Data;
using ExamDotnet2.Data.Entities;

namespace ExamDotnet2.Services;

public class MemberService:IMemberService
{
    private readonly IDbContext _conn;

    public MemberService(IDbContext mconn)
    {
        _conn = mconn;
    }
    
    public async Task<int> AddMember(Member member)
    {
        var sql = @"INSERT INTO Members(Id, FullName, Phone, Email, JoinedAt , IsActive)
                        VALUES (@Id, @FullName, @Phone, @Email, @JoinedAt , @IsActive) RETURNING Id";
        var response = await _conn.GetConnection().ExecuteScalarAsync<Book>(sql, member);
        return member.Id;
    }

    
    public async Task<List<Member>> GetAllMembers()
    {
        var sql = @"SELECT * FROM Members";
        var response = (await _conn.GetConnection().QueryAsync<Member>(sql)).ToList();
        return new List<Member>(response);
    }

    public async Task<bool> UpdateMembers(Member member)
    {
        var sql = @"UPDATE Members 
                    SET Id = @Id, FullName = @FullName, Phone = @Phone, Email = @Email, JoinedAt = @JoinedAt, IsActive = @IsActive
                        where Id = @Id";
        var response = await _conn.GetConnection().ExecuteScalarAsync<int>(sql, member);
        return response > 0;
    }

    public async Task<bool> DeleteMember(int id)
    {
        var sql = @"DELETE FROM Members WHERE Id = @Id";
        var response = await _conn.GetConnection().ExecuteScalarAsync<int>(sql, new { Id = id });
        return response > 0;
    }


}