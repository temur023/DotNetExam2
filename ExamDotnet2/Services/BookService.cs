using Dapper;
using ExamDotnet2.Data;
using ExamDotnet2.Data.Entities;

namespace ExamDotnet2.Services;

public class BookService:IBookService
{
    private readonly IDbContext _conn;

    public BookService(IDbContext conn)
    {
        _conn = conn;
    }
    public int AddBook(Book book)
    {
        var sql = @"INSERT INTO Books(Id, Title, Author, Genre, PublishedAt, Price, IsAvailable)
                        VALUES (@Id, @Title, @Author, @Genre, @PublishedAt, @Price, @IsAvailable) RETURNING Id";
        var response =  _conn.GetConnection().ExecuteScalar<Book>(sql, book);
        return book.Id;
    }
    public List<Book> GetAllBooks()
    {
        var sql = @"SELECT * FROM Books";
        var response = _conn.GetConnection().Query<Book>(sql);
        return new List<Book>(response);
    }

    public bool UpdateBook(Book book)
    {
        var sql = @"UPDATE Books 
                    SET Id = @Id, Title = @Title, Author = @Author, Genre = @Genre, PublishedAt = @PublishedAt, Price = @Price, IsAvailable = @IsAvailable 
                        where Id = @Id";
        var response = _conn.GetConnection().ExecuteScalar<int>(sql, book);
        return response > 0;
    }

    public  bool DeleteBook(int id)
    {
        var sql = @"DELETE FROM Books WHERE Id = @Id";
        var response = _conn.GetConnection().ExecuteScalar<int>(sql, new { Id = id });
        return response > 0;
    }
    
}