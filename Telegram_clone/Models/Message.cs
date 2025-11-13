namespace Telegram_clone.Models
{
    public partial class Message
    {
        public int Id { get; set; }
        public string Content { get; set; }
        public string Text { get; set; } = string.Empty;
        public DateTime SentAt { get; set; }
        public bool IsRead { get; set; }
        public string Sender { get; set; } = string.Empty;


        public int ChatId { get; set; }
        public int SenderId { get; set; }

       
        public Chat Chat { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
