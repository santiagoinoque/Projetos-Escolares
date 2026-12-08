using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperEscola
{
    public class SchoolMessage
    {
        public User Sender { get; set; }
        public User Receiver { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public DateTime SentDate { get; set; }
        public bool IsRead { get; set; }

        public SchoolMessage(User sender, User receiver, string subject, string body, DateTime sentDate)
        {
            Sender = sender ?? throw new ArgumentNullException(nameof(sender));
            Receiver = receiver ?? throw new ArgumentNullException(nameof(receiver));
            Subject = string.IsNullOrWhiteSpace(subject) ? "(Sem Assunto)" : subject;
            Body = body ?? "";
            SentDate = sentDate;
            IsRead = false;
        }

        public override string ToString() => $"[{(IsRead ? "Lida" : "Nova")}] {SentDate:dd/MM HH:mm} - De: {Sender.Name} | {Subject}";
    }
}
