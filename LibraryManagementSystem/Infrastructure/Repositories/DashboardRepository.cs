using Domain.Entities.Modles;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class DashboardRepository : IDashboardRepository
    {
        private readonly LibraryDbContext _context;

        public DashboardRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<Dashboard> GetDashboardDataAsync()
        {
            var totalStudents = await _context.Students.CountAsync();
            var totalBooks = await _context.Books.CountAsync();
            var totalTransactions = await _context.Transactions.CountAsync();
            var totalBorrowed = await _context.Transactions.CountAsync(t => t.TransactionType == "Borrow");
            var totalReturned = await _context.Transactions.CountAsync(t => t.TransactionType == "Return");
            var overdue = await GetOverdueBorrowersAsync();

            return new Dashboard
            {
                TotalStudentCount = totalStudents,
                TotalBookCount = totalBooks,
                TotalTransactionCount = totalTransactions,
                TotalBorrowedBooks = totalBorrowed,
                TotalReturnedBooks = totalReturned,
                OverdueBorrowers = overdue.ToList()
            };
        }

        public async Task<IEnumerable<OverdueBorrower>> GetOverdueBorrowersAsync()
        {
            var returnedKeys = await _context.Transactions.Where(t => t.TransactionType == "Return").Select(t => new { t.StudentId, t.BookId }).ToListAsync();

            var overdue = await _context.Transactions
                .Where(t => t.TransactionType == "Borrow")
                .Select(t => new OverdueBorrower
                {
                    BorrowedId = t.TransactionId,
                    Name = t.Student.Name,
                    BookTitle = t.Book.Title,
                    BorrowDate = t.Date
                })
                .ToListAsync();

            return await _context.Transactions
                .Where(borrow => borrow.TransactionType == "Borrow"
                    && !_context.Transactions.Any(ret =>
                        ret.TransactionType == "Return"
                        && ret.StudentId == borrow.StudentId
                        && ret.BookId == borrow.BookId))
                .Select(borrow => new OverdueBorrower
                {
                    BorrowedId = borrow.TransactionId,
                    Name = borrow.Student.Name,
                    BookTitle = borrow.Book.Title,
                    BorrowDate = borrow.Date
                })
                .OrderBy(o => o.BorrowDate)
                .ToListAsync();
        }
    }
}