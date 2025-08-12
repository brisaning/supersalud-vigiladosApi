using System;
using System.Collections.Generic;

#nullable disable

namespace vacunacionApi.Models
{
    public partial class Conversation
    {
        public int Id { get; set; }
        public string UserMesagge { get; set; }
        public string BotMessage { get; set; }
        public int? UserId { get; set; }
        public int? QuestionId { get; set; }
        public string KnowledgeBaseId { get; set; }
        public int? ConversationCount { get; set; }
        public DateTime? CreatedDate { get; set; }

        public virtual User User { get; set; }
    }
}
