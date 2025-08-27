using Microsoft.AspNetCore.Mvc;
using SummaryInquiriesDepartmentData.Models;
using SummaryInquiriesDepartmentService;

namespace SummaryInquiriesDepartmentServer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InquiriesController : ControllerBase
    {
        private readonly InquiryService _service;
        public InquiriesController(InquiryService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Inquiry inquiry)
        {
            var result = await _service.CreateAsync(inquiry);
            return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Inquiry inquiry)
        {
            if (id != inquiry.Id) return BadRequest();
            await _service.UpdateAsync(inquiry);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
