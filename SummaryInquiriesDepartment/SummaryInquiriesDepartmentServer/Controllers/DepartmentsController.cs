using Microsoft.AspNetCore.Mvc;
using SummaryInquiriesDepartmentData.Models;
using SummaryInquiriesDepartmentService;

namespace SummaryInquiriesDepartmentServer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartmentsController : ControllerBase
    {
        private readonly DepartmentService _service;
        public DepartmentsController(DepartmentService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

        [HttpPost]
        public async Task<IActionResult> Create(Department dept)
        {
            var result = await _service.CreateAsync(dept);
            return CreatedAtAction(nameof(GetAll), new { id = result.Id }, result);
        }
    }
}
