using ExamDotnet2.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExamDotnet2.Controllers;

[ApiController]
[Route("[controller]")]
public class BorrowingController:ControllerBase
{
    private readonly IBorrowingService _conn;

    public BorrowingController(IBorrowingService conn)
    {
        _conn = conn;
    }

    [HttpPut]
    public async Task<IActionResult> CreateBorrowing(int bookid)
    {
        var response = await _conn.CreateBorrowing(bookid);
        return Ok(response);
    }

    [HttpPut]
    public async Task<IActionResult> ReturnBorrowing(int borrowingid)
    {
        var response = await _conn.ReturnBorrowing(borrowingid);
        return Ok(response);
    }

    [HttpGet]
    public IActionResult Fillters()
    {
        var response = _conn.Fillters();
        return Ok(response);
    }
}