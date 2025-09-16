using ExamDotnet2.Data.Entities;
using ExamDotnet2.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("[controller]")]
public class MemberController:ControllerBase
{
    private readonly IMemberService _conn;

    public MemberController(IMemberService conn)
    {
        _conn = conn;
    }

    [HttpGet("get-members")]
    public async Task<IActionResult> GetAllMembers()
    {
        var response = await _conn.GetAllMembers();
        return Ok(response);
    }
    [HttpPost("add-member")]
    public async Task<IActionResult> AddBook(Member member)
    {
        var response = await _conn.AddMember(member);
        return Ok(response);
    }

    [HttpPut("update-book")]
    public async  Task<IActionResult> UpdateBook(Member member)
    {
        var response = await _conn.UpdateMembers(member);
        return Ok(response);
    }

    [HttpDelete("delete-book")]
    public async Task<IActionResult> DeleteBook(int id)
    {
        var response = await _conn.DeleteMember(id);
        return Ok(response);
    }
}