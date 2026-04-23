using StarBuko.Models.Domain;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace StarBuko.Data.Repositories
{
    public interface ITransactionRepository
    {
        Task<List<Transaction>> GetAllTransactionsAsync();
        Task<Transaction> GetTransactionByIdAsync(int transactionId);
        Task<List<Transaction>> GetTransactionsByUserIdAsync(int userId);
        Task<List<Transaction>> GetTransactionsByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<int> AddTransactionAsync(Transaction transaction);
        Task<bool> AddTransactionItemAsync(TransactionItem item);
        Task<List<TransactionItem>> GetTransactionItemsAsync(int transactionId);
    }
}