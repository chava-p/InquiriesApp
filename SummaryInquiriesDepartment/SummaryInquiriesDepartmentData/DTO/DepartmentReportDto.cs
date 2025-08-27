using Microsoft.EntityFrameworkCore;

namespace SummaryInquiriesDepartmentData.DTO
{
    [Keyless]
    public class DepartmentReportDto
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
        public int CurrentMonthRequests { get; set; }
        public int PreviousMonthRequests { get; set; }
        public int LastYearSameMonthRequests { get; set; }
    }
}
