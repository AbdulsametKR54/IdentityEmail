using System.ComponentModel;

namespace IdentityEmail.Entities
{
    public class Message
    {
        public int MessageId { get; set; }
        public string ReceiverEmail { get; set; }
        public string SenderEmail { get; set; }
        public string Subject { get; set; }
        public DateTime SendDate { get; set; }
        public string MessageDetail { get; set; }
        public bool IsRead { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }
        public bool IsDraft { get; set; } = false;
        public ICollection<MessageUser>? MessageUsers { get; set; }

    }
}
