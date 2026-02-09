using LayeredArchitecture.Domain.Models;

namespace LayeredArchitecture.Application.Interfaces
{
    public interface IStudentRepository
    {
        Task AddAsync(Student student);
        Task<Student?> GetByIdAsync(int studentId);
        Task UpdateAsync(Student student);
        Task RemoveAsync(Student student);
        Task<IEnumerable<Student>> GetAllAsync();
    }
}
