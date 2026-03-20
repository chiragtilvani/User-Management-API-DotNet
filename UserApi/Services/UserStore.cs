using UserApi.Models;

namespace UserApi.Services
{
    public class UserStore
    {
        private readonly List<User> _users = new()
        {
            new User { Id = 1, Name = "John Doe", Email = "john@example.com", Phone = "1234567890", Age = 30 },
            new User { Id = 2, Name = "Jane Smith", Email = "jane@example.com", Phone = "0987654321", Age = 25 }
        };

        private int _nextId = 3;

        public List<User> GetAll() => _users;

        public User? GetById(int id) => _users.FirstOrDefault(u => u.Id == id);

        public User Add(User user)
        {
            user.Id = _nextId++;
            _users.Add(user);
            return user;
        }

        public User? Update(int id, User updatedUser)
        {
            var existing = _users.FirstOrDefault(u => u.Id == id);
            if (existing == null) return null;

            existing.Name = updatedUser.Name;
            existing.Email = updatedUser.Email;
            existing.Phone = updatedUser.Phone;
            existing.Age = updatedUser.Age;

            return existing;
        }

        public bool Delete(int id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user == null) return false;

            _users.Remove(user);
            return true;
        }
    }
}
