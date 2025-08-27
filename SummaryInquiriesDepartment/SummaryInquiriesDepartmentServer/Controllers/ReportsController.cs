using Microsoft.AspNetCore.Mvc;
using SummaryInquiriesDepartmentService;

namespace SummaryInquiriesDepartmentServer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly ReportService _service;
        public ReportsController(ReportService service)
        {
            _service = service;
        }

        [Route("GetReports/{month}/{year}")]
        [HttpGet]
        public async Task<IActionResult> GetReports(int month, int year)
        {
            var result = await _service.GetMonthlyReportAsync(month, year);
            return Ok(result);
        }
    }
}
