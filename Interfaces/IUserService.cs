using TodoAPI.Models;
using System.Collections.Generic;

namespace TodoAPI.Interfaces
{
    public interface IUserService
    {
        IEnumerable<UserItem> GetAllUsers();
        UserItem AddUser(UserItem user);
    }
}
