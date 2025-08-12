using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using vacunacionApi.Models;

namespace vacunacionApi.Services
{
    public interface IAuthorService
    {
        Task<List<Author>> GetAuthors();
        Task<Author> GetAuthorById(int? id);
        Task<int> AddAuthor(Author author);
        Task<Author> UpdateAuthor(Author author);
        Task<int> DeleteAuthor(int? id);
    }
}
