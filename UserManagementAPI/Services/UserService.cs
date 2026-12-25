using System.Collections.Generic;
using System.Linq;

namespace UserManagementAPI.Services
{
    public class UserService
    {
        private readonly List<User> _users = new List<User>();

        public User CreateUser(User user)
        {
            user.Id = _users.Count > 0 ? _users.Max(u => u.Id) + 1 : 1;
            _users.Add(user);
            return user;
        }

        public User GetUser(int id)
        {
            return _users.FirstOrDefault(u => u.Id == id);
        }

        public IEnumerable<User> GetAllUsers()
        {
            return _users;
        }

        public User UpdateUser(int id, User updatedUser)
        {
            var user = GetUser(id);
            if (user != null)
            {
                user.Name = updatedUser.Name;
                user.Email = updatedUser.Email;
                user.DateOfBirth = updatedUser.DateOfBirth;
            }
            return user;
        }

        public bool DeleteUser(int id)
        {
            var user = GetUser(id);
            if (user != null)
            {
                _users.Remove(user);
                return true;
            }
            return false;
        }
    }
}