using Microsoft.AspNetCore.SignalR;
using TicketChatApp.Data;
using TicketChatApp.Models;

namespace TicketChatApp.Hubs
{
    public class ChatHub : Hub
    {
        // Hub sınıfından miras alıyoruz, bu sayede SignalR'ın tğüm özelliklerine sahip oluyoruz
        private readonly AppDbContext _context;

        public ChatHub(AppDbContext context)
        {
            _context = context;
        }

        // İstemciden mesaj gönderildiğinde bu metot tetiklenecek
        public async Task SendMessage(int ticketId, int userId, string messageContent)
        {
            // Gelen  mesajı veritabanına kaydet
            var message = new Message
            {
                TicketId = ticketId,
                UserId = userId,
                Content = messageContent,
                SentAt = DateTime.Now
            };

            _context.Messages.Add(message);
            await _context.SaveChangesAsync();

            // 2. Mesajı sadece o bilet odasında bulunan kişilere  anlık olarak gönder
            await Clients.Group(ticketId.ToString()).SendAsync("ReceiveMessage", userId, messageContent, message.SentAt.ToString("HH:mm"));
        }

        // Kullanıcı bir biletin (destek talebinin) detayına girdiğinde onu özel bir odaya (gruba) alıyoruz
        public async Task JoinTicketGroup(int ticketId)
        {
            // C'nin büyük olduğuna dikkat et!
            await Groups.AddToGroupAsync(Context.ConnectionId, ticketId.ToString());
        }
    }
}