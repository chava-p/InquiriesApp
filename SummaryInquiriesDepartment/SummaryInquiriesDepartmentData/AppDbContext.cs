using Microsoft.EntityFrameworkCore;
using SummaryInquiriesDepartmentData.Models;
using SummaryInquiriesDepartmentData.DTO;

namespace SummaryInquiriesDepartmentData
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

        public DbSet<Department> Departments { get; set; }
        public DbSet<Inquiry> Inquiries { get; set; }
        public DbSet<DepartmentReportDto> DepartmentReportDto { get; set; }
    }
}
