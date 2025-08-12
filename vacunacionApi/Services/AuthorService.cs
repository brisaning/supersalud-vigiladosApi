using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using vacunacionApi.Models;
using Microsoft.EntityFrameworkCore;

namespace vacunacionApi.Services
{
    public class AuthorService : IAuthorService
    {
        private LibraryContext libraryContext;

        public AuthorService(LibraryContext libraryContext)
        {
            this.libraryContext = libraryContext;
        }

        public async Task<int> AddAuthor(Author author)
        {
            if (libraryContext != null)
            {
                await libraryContext.AddAsync(author);
                await libraryContext.SaveChangesAsync();
                return author.IdAuthor;
            }

            return 0;
        }

        public async Task<int> DeleteAuthor(int? id)
        {
            int result = 0;

            if (libraryContext != null)
            {
                var author = await libraryContext.Authors.FirstOrDefaultAsync(x => x.IdAuthor == id);

                if (author != null)
                {
                    libraryContext.Remove(author);

                    result = await libraryContext.SaveChangesAsync();
                }
            }
            return result;
        }

        public async Task<Author> GetAuthorById(int? id)
        {
            if (libraryContext != null)
            {
                return await libraryContext.Authors.FirstOrDefaultAsync(x => x.IdAuthor == id);
            }
            return null;
        }

        public async Task<List<Author>> GetAuthors()
        {
            if (libraryContext != null)
            {
                return await libraryContext.Authors.ToListAsync();
            }
            return null;
        }

        public async Task<Author> UpdateAuthor(Author author)
        {
            if (libraryContext != null)
            {
                libraryContext.Update(author);
                await libraryContext.SaveChangesAsync();
                return author;
            }
            return null;
        }
    }
}
