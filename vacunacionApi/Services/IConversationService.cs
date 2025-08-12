using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using vacunacionApi.Models;

namespace vacunacionApi.Services
{
    public interface IConversationService
    {
        Task<List<Conversation>> GetConversations();
        Task<Conversation> GetConversationById(int? id);
        Task<int> AddConversation(Conversation model);
        Task<Conversation> UpdateConversation(Conversation model);
        Task<int> DeleteUser(int? id);
    }
}
