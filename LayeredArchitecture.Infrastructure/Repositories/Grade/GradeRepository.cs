using LayeredArchitecture.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using LayeredArchitecture.Domain.Models;
using LayeredArchitecture.Application.Interfaces;

namespace LayeredArchitecture.Infrastructure.Repositories
{
    public class GradeRepository : IGradeRepository
    {
        private readonly AppDbContext _context;

        public GradeRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Grade grade)
        {
            _context.Grades.Add(grade);
            await _context.SaveChangesAsync();
        }

        public async Task<Grade?> GetByIdAsync(int id)
        {
            return await _context.Grades.FindAsync(id);
        }

        public async Task RemoveAsync(Grade grade)
        {
            _context.Grades.Remove(grade);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(Grade grade)
        {
            _context.Grades.Update(grade);
            await _context.SaveChangesAsync();
        }
        public async Task<IEnumerable<Grade>> GetAllAsync()
        {
            return await _context.Grades.ToListAsync();
        }
    }
}
