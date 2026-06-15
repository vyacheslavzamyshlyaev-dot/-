using FinansApp.Models;

namespace FinansApp.Repositories;

public interface ICategoryRepository
{
    Task<IEnumerable<Category>> GetAllAsync();
    Task<IEnumerable<Category>> GetByTypeAsync(bool isIncome);
    Task<int> AddAsync(Category category);
    Task DeleteAsync(int id);
}
