using Microsoft.EntityFrameworkCore;
using SummaryInquiriesDepartmentData;
using SummaryInquiriesDepartmentData.DTO;

namespace SummaryInquiriesDepartmentService
{
    public class ReportService
    {
        private readonly AppDbContext _context;
        public ReportService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<DepartmentReportDto>> GetMonthlyReportAsync(int month, int year)
        {
            try
            {
                return await _context.DepartmentReportDto
                    .FromSqlRaw("EXEC GetDepartmentReport @ReportMonth = {0}, @ReportYear = {1}", month, year)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.InnerException == null ? ex.Message : ex.InnerException.Message);
                return null;
            }
        }
    }
}
