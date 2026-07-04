namespace TicketChatApp.Models
{
    public class Message
    {
        public int Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime SentAt { get; set; } = DateTime.Now;

        // İlişki: Hangi bilete ait?
        public int TicketId { get; set; }
        public Ticket? Ticket { get; set; }
        
        // İlişki: Kim gönderdi? (Müşteri/Admin)
        public int UserId { get; set; }
        public User? User { get; set; }

    }
}