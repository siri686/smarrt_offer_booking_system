using Microsoft.EntityFrameworkCore;
using OfferBookingAPI.Models;

namespace OfferBookingAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();

        public DbSet<Business> Businesses => Set<Business>();

        public DbSet<Offer> Offers => Set<Offer>();

        public DbSet<OfferSlot> OfferSlots => Set<OfferSlot>();

        public DbSet<Booking> Bookings => Set<Booking>();
    }
}