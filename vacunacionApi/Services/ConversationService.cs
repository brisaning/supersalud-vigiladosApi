using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using vacunacionApi.Models;
using Microsoft.EntityFrameworkCore;

namespace vacunacionApi.Services
{
    public class ConversationService : IConversationService
    {
        private LibraryContext libraryContext;

        public ConversationService(LibraryContext libraryContext)
        {
            this.libraryContext = libraryContext;
        }

        public async Task<int> AddConversation(Conversation model)
        {
            if (libraryContext != null)
            {
                await libraryContext.AddAsync(model);
                await libraryContext.SaveChangesAsync();
                return model.Id;
            }

            return 0;
        }

        public async Task<int> DeleteUser(int? id)
        {
            int result = 0;

            if (libraryContext != null)
            {
                var model = await libraryContext.Conversations.FirstOrDefaultAsync(x => x.Id == id);

                if (model != null)
                {
                    libraryContext.Remove(model);

                    result = await libraryContext.SaveChangesAsync();
                }
            }
            return result;
        }

        public async Task<Conversation> GetConversationById(int? id)
        {
            if (libraryContext != null)
            {
                return await libraryContext.Conversations.FirstOrDefaultAsync(x => x.Id == id);
            }
            return null;
        }

        public async Task<List<Conversation>> GetConversations()
        {
            if (libraryContext != null)
            {
                return await libraryContext.Conversations.ToListAsync();
            }
            return null;
        }

        public async Task<Conversation> UpdateConversation(Conversation model)
        {
            if (libraryContext != null)
            {
                libraryContext.Update(model);
                await libraryContext.SaveChangesAsync();
                return model;
            }
            return null;
        }
    }
}
