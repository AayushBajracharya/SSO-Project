using Infrastructure.Data;
using LibraryManagementSystem.Modles;
using Microsoft.EntityFrameworkCore;
using System;

namespace Infrastructure.Repositories
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly LibraryDbContext _context;

        public TransactionRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Transactions>> GetAllTransactionsAsync()
        {
            return await _context.Transactions.ToListAsync();
        }

        public async Task<Transactions> GetTransactionByIdAsync(int id)
        {
            return await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == id);
        }

        public async Task<IEnumerable<Transactions>> SearchTransactionsAsync(string search = "")
        {
            if (string.IsNullOrWhiteSpace(search))
                return await _context.Transactions.ToListAsync();

            return await _context.Transactions
                .Where(t => t.TransactionType.Contains(search) ||
                            t.StudentId.ToString().Contains(search))
                .ToListAsync();
        }

        public async Task<int> AddTransactionAsync(Transactions transaction)
        {
            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();
            return transaction.TransactionId;
        }

        public async Task<bool> UpdateTransactionAsync(Transactions transaction)
        {
            var existing = await _context.Transactions.FindAsync(transaction.TransactionId);
            if (existing is null) return false;

            existing.StudentId = transaction.StudentId;
            existing.UserId = transaction.UserId;
            existing.BookId = transaction.BookId;
            existing.TransactionType = transaction.TransactionType;
            existing.Date = transaction.Date;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteTransactionAsync(int id)
        {
            var transaction = await _context.Transactions.FindAsync(id);
            if (transaction is null) return false;

            _context.Transactions.Remove(transaction);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}