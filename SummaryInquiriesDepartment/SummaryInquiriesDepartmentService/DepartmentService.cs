using Microsoft.EntityFrameworkCore;
using SummaryInquiriesDepartmentData;
using SummaryInquiriesDepartmentData.Models;

namespace SummaryInquiriesDepartmentService
{
    public class DepartmentService
    {
        private readonly AppDbContext _context;
        public DepartmentService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Department>> GetAllAsync() =>
            await _context.Departments.ToListAsync();

        public async Task<Department?> GetByIdAsync(int id) =>
            await _context.Departments.FindAsync(id);

        public async Task<Department> CreateAsync(Department dept)
        {
            try
            {
                _context.Departments.Add(dept);
                await _context.SaveChangesAsync();
                return dept;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.InnerException == null ? ex.Message : ex.InnerException.Message);
                return null;
            }
        }

        public async Task UpdateAsync(Department dept)
        {
            try
            {
                _context.Entry(dept).State = EntityState.Modified;
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.InnerException == null ? ex.Message : ex.InnerException.Message);
            }
        }

        public async Task DeleteAsync(int id)
        {
            try
            {
                var dept = await _context.Departments.FindAsync(id);
                if (dept != null)
                {
                    _context.Departments.Remove(dept);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.InnerException == null ? ex.Message : ex.InnerException.Message);
            }
        }
    }
}
