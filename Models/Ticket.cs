namespace TicketChatApp.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsOpen { get; set; } = true; // Bilet açık mı kapalı mı?
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Bu biletin hangi kullanıcıya ait?
        public int UserId { get; set; }
        public User? User { get; set; }

        // İlişki: Bu biletin içindeki mesajlar
        public List<Message> Messages { get; set; } = new List<Message>();

    }
}