using ExamDotnet2.Data.Entities;
using ExamDotnet2.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("[controller]")]
public class BookController:ControllerBase
{
    private readonly IBookService _bconn;

    public BookController(IBookService bconn)
    {
        _bconn = bconn;
    }
    
    [HttpGet ("get-books")]
    public IActionResult GetBooks()
    {
        var response =  _bconn.GetAllBooks();
        return Ok(response);
    }

    [HttpPost("add-book")]
    public IActionResult AddBook(Book book)
    {
        var response =  _bconn.AddBook(book);
        return Ok(response);
    }

    [HttpPut("update-book")]
    public IActionResult UpdateBook(Book book)
    {
        var response = _bconn.UpdateBook(book);
        return Ok(response);
    }

    [HttpDelete("delete-book")]
    public IActionResult DeleteBook(int id)
    {
        var response = _bconn.DeleteBook(id);
        return Ok(response);
    }
}