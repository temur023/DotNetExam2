using Dapper;
using ExamDotnet2.Data;
using ExamDotnet2.Data.Entities;

namespace ExamDotnet2.Services;

public class BorrowingService:IBorrowingService
{
    public readonly IDbContext _conn;

    public BorrowingService(IDbContext conn)
    {
        _conn = conn;
    }
    public async Task<bool> CreateBorrowing(int bookid)
    {
        var sql = @"SELECT CASE WHEN b.IsAvailable is false then 'ERROR' END
                        from Books b
                        JOIN Borrowings B2 on b.Id = B2.BookId
                        where b.Id = @BookId;
                    UPDATE Books 
                    Set IsAvailable = false where Id = @BookId
                    and (SELECT b.IsAvailable from Borrowings b2
                    JOIN Books B on B.Id = b2.BookId) = true";
        var response = await _conn.GetConnection().ExecuteScalarAsync<int>(sql, new { BookId = bookid });
        return response > 0;
    }

    public async Task<bool> ReturnBorrowing(int borrowingid)
    {
        var sql = @"SELECT ReturnedAt, CASE when ReturnedAt is not null then Fine = 10 END FROM Borrowings
                        where BorrowingId = @BorrowingId;
                     UPDATE Books
                     
                     SET IsAvailable = true where BookId = (SELECT b.Id from Books JOIN Borrowing b2 on b2.BookId = b.Id 
                                                                        where b2.Id = BorrowingId) ";
        var response = await _conn.GetConnection().ExecuteScalarAsync<int>(sql, new { BorrowingId = borrowingid });
        return response > 0;
    }

    public List<Borrowing> Fillters()
    {
        var sql = @"SELECT * From Borrowings
ORDER BY MemberId;

SELECT * From Borrowings
ORDER BY BookId;

SELECT * From Borrowings
JOIN Members M on M.Id = Borrowings.MemberId
where M.IsActive is true;

SELECT * From Borrowings
where ReturnedAt is null;";

        var response = (_conn.GetConnection().Query<Borrowing>(sql)).ToList();
        return new List<Borrowing>(response);
    }
    //Больше не успел (
}