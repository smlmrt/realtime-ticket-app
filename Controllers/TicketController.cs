using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketChatApp.Data;

namespace TicketChatApp.Controllers
{
    [Authorize] // Giriş yapılmadan erişilemez
    public class TicketController : Controller
    {
        private readonly AppDbContext _context;

        public TicketController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Detail(int id)
        {
            // 1. Bileti ve içindeki mesajları veritabanından çekiyoruz
            var ticket = _context.Tickets
                .Include(t => t.Messages)
                .ThenInclude(m => m.User) // Mesajı gönderen kullanıcı bilgisini de al
                .FirstOrDefault(t => t.Id == id);

            if (ticket == null)
            {
                return NotFound(); // Bilet bulunamazsa 404 dön
            }

            // 2. Giriş yapan kullanıcının ID'sini alıyoruz (CS0841 hatasının çözümü)
            var currentUserId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");

            // 3. Güvenlik Kontrolü (CS1061, CS0103 hatalarının çözümü)
            // Eğer giriş yapan kişi Admin DEĞİLSE ve bu bilet ona ait DEĞİLSE sayfaya giremez
            if (!User.IsInRole("Admin") && ticket.UserId != currentUserId)
            {
                return Unauthorized(); // Yetkisiz giriş (Unauthhorized yazım hatası düzeltildi)
            }

            return View(ticket); // Sorun yoksa arayüze bileti gönder
        }
    }
}