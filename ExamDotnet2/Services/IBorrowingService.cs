using ExamDotnet2.Data.Entities;

namespace ExamDotnet2.Services;

public interface IBorrowingService
{
    public Task<bool> CreateBorrowing(int bookid);
    public Task<bool> ReturnBorrowing(int borrowingid);

    public List<Borrowing> Fillters();
}