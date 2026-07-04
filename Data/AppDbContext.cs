using Microsoft.EntityFrameworkCore;
using TicketChatApp.Models;

namespace TicketChatApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){}

        // Veritabanındaki oluşacak tablolarımız
        public DbSet<User> Users { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<Message> Messages { get; set; }
    }
}