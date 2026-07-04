using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TicketChatApp.Data;
using TicketChatApp.Models;

namespace TicketChatApp.Controllers
{
    [Authorize] // Sisteme giriş yapmayan kimse bu sayfaları göremez!
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // Giriş yapan kullanıcının ID'sini ve Rolünü çerezlerden alıyoruz
            var userId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;

            List<Ticket> tickets;

            // ROL BAZLI YAPI (Role-Based Logic): Admin hepsini görür, Müşteri sadece kendi açtıklarını
            if (userRole == "Admin")
            {
                tickets = _context.Tickets.Include(t => t.User).OrderByDescending(t => t.CreatedAt).ToList();
            }
            else
            {
                tickets = _context.Tickets.Where(t => t.UserId == userId).OrderByDescending(t => t.CreatedAt).ToList();
            }

            return View(tickets);
        }

        [HttpPost]
        public IActionResult CreateTicket(string title, string description)
        {
            var userId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
            
            var ticket = new Ticket
            {
                Title = title,
                Description = description,
                UserId = userId,
                CreatedAt = DateTime.Now,
                IsOpen = true
            };

            _context.Tickets.Add(ticket);
            _context.SaveChanges();

            return RedirectToAction("Index"); // Kaydettikten sonra ana sayfaya geri dön
        }
    }
}