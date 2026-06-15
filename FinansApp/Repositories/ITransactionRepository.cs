using FinansApp.Models;

namespace FinansApp.Repositories;

public interface ITransactionRepository
{
    Task<IEnumerable<Transaction>> GetAllAsync();
    Task<IEnumerable<Transaction>> GetFilteredAsync(DateTime? from, DateTime? to, bool? isIncome);
    Task<IEnumerable<Transaction>> GetRecentAsync(int count);
    Task<decimal> GetTotalBalanceAsync();
    Task<decimal> GetMonthIncomeAsync(int year, int month);
    Task<decimal> GetMonthExpenseAsync(int year, int month);
    Task<int> AddAsync(Transaction transaction);
    Task DeleteAsync(int id);
}
