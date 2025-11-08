using TodoAPI.Models;
using TodoAPI.Interfaces;
using System.Collections.Generic;

namespace TodoAPI.Services
{
    public class UserService : IUserService
    {
        private readonly List<UserItem> _userItems = new();
        public IEnumerable<UserItem> GetAllUsers() => _userItems;
        public UserItem AddUser(UserItem userItem)
        {
            userItem.Id = _userItems.Count + 1;
            _userItems.Add(userItem);
            return userItem;
        }
    }
}
