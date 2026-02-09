using LayeredArchitecture.Domain.Models;

namespace LayeredArchitecture.Application.Interfaces
{
    public interface IGradeRepository
    {
        Task AddAsync(Grade grade);
        Task<Grade?> GetByIdAsync(int id);
        Task RemoveAsync(Grade grade);
        Task UpdateAsync(Grade grade);
        Task<IEnumerable<Grade>> GetAllAsync();
    }
}
