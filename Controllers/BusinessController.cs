using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfferBookingAPI.Data;
using OfferBookingAPI.Models;

namespace OfferBookingAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BusinessController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BusinessController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Business>>> GetBusinesses()
        {
            return await _context.Businesses.ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<Business>> CreateBusiness(Business business)
        {
            _context.Businesses.Add(business);

            await _context.SaveChangesAsync();

            return Ok(business);
        }
    }
}