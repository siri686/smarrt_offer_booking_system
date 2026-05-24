using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfferBookingAPI.Data;
using OfferBookingAPI.Models;

namespace OfferBookingAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OfferController : ControllerBase
    {
        private readonly AppDbContext _context;

        public OfferController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Offer>>> GetOffers()
        {
            return await _context.Offers.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Offer>> GetOffer(int id)
        {
            var offer = await _context.Offers.FindAsync(id);

            if (offer == null)
            {
                return NotFound();
            }

            return offer;
        }

        [HttpPost]
        public async Task<ActionResult<Offer>> CreateOffer(Offer offer)
        {
            offer.StartDate = DateTime.SpecifyKind(
                offer.StartDate,
                DateTimeKind.Utc
            );

            offer.EndDate = DateTime.SpecifyKind(
                offer.EndDate,
                DateTimeKind.Utc
            );

            _context.Offers.Add(offer);

            await _context.SaveChangesAsync();

            return Ok(offer);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOffer(int id, Offer offer)
        {
            if (id != offer.Id)
            {
                return BadRequest();
            }

            _context.Entry(offer).State = EntityState.Modified;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOffer(int id)
        {
            var offer = await _context.Offers.FindAsync(id);

            if (offer == null)
            {
                return NotFound();
            }

            _context.Offers.Remove(offer);

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}