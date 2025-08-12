using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using vacunacionApi.Models;

namespace vacunacionApi.Services
{
    public interface IUserService
    {
        Task<List<User>> GetUsers();
        Task<User> GetUserById(int? id);
        Task<int> AddUser(User model);
        Task<User> UpdateUser(User model);
        Task<int> DeleteUser(int? id);
    }
}
