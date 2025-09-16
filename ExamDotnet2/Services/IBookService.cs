using ExamDotnet2.Data.Entities;

namespace ExamDotnet2.Services;

public interface IBookService
{
    public List<Book> GetAllBooks();
    public bool UpdateBook(Book book);
    public bool DeleteBook(int id);
    public int AddBook(Book book);
}