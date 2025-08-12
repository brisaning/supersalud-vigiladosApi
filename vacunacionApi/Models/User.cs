using System;
using System.Collections.Generic;

#nullable disable

namespace vacunacionApi.Models
{
    public partial class User
    {
        public User()
        {
            Conversations = new HashSet<Conversation>();
        }

        public int Id { get; set; }
        public string UserdId { get; set; }
        public string CoversationId { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? Writen { get; set; }
        public string Channel { get; set; }

        public virtual ICollection<Conversation> Conversations { get; set; }
    }
}
