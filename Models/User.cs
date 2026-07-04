namespace TicketChatApp.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;

        // Kullanıcı yetkisi belirleyen alan ("Admin" veya "Customer")
        public string Role { get; set; } = "Customer";
    }
}