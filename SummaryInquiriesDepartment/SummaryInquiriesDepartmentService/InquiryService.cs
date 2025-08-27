using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SummaryInquiriesDepartmentData;
using SummaryInquiriesDepartmentData.Models;


namespace SummaryInquiriesDepartmentService
{
    public class InquiryService
    {
        private readonly AppDbContext _context;
        public InquiryService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Inquiry>> GetAllAsync() =>
            await _context.Inquiries.Include(i => i.Department).ToListAsync();

        public async Task<Inquiry?> GetByIdAsync(int id) =>
            await _context.Inquiries.FindAsync(id);

        public async Task<Inquiry> CreateAsync(Inquiry inquiry)
        {
            try
            {
                _context.Inquiries.Add(inquiry);
                await _context.SaveChangesAsync();
                return inquiry;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.InnerException!=null?ex.InnerException.Message:ex.Message);
                return null;
            }
        }

        public async Task UpdateAsync(Inquiry inquiry)
        {
            try
            {
                _context.Entry(inquiry).State = EntityState.Modified;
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
                var inquiry = await _context.Inquiries.FindAsync(id);
                if (inquiry != null)
                {
                    _context.Inquiries.Remove(inquiry);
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

