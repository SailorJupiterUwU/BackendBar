using BackendBar.Interfaces;
using BackendBar.Models;

namespace BackendBar.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly List<ApplicationUser> _users;

        public UserRepository()
        {
            _users = new List<ApplicationUser>
            {
                new ApplicationUser
                {
                    Id = "1",
                    Name = "Oskalin Fake",
                    PhoneNumber = "0960000222",
                    Email = "oskar.fake@epn.edu.ec",
                    UserName = "oskar.fake@epn.edu.ec"
                },
                new ApplicationUser
                {
                    Id = "2",
                    Name = "Jhoel Fake",
                    PhoneNumber = "0960000222",
                    Email = "jhoel.fake@epn.edu.ec",
                    UserName = "jhoel.fake@epn.edu.ec"
                },
                new ApplicationUser
                {
                    Id = "3",
                    Name = "Daniel Real",
                    PhoneNumber = "0958872515",
                    Email = "daniel.real@epn.edu.ec",
                    UserName = "daniel.real@epn.edu.ec"
                },
            };
        }

        public Task<List<ApplicationUser>> getAllUsers()
        {
            return Task.FromResult(_users.ToList());
        }

        public Task<ApplicationUser?> userById(string id)
        {
            return Task.FromResult(_users.FirstOrDefault(u => u.Id == id));
        }

        public Task addUser(ApplicationUser user)
        {
            // IdentityUser genera un GUID en formato string por defecto si no tiene Id
            if (string.IsNullOrEmpty(user.Id))
            {
                user.Id = Guid.NewGuid().ToString();
            }

            _users.Add(user);
            return Task.CompletedTask;
        }

        public Task<bool> deleteUserById(string id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user == null)
                return Task.FromResult(false);

            _users.Remove(user);
            return Task.FromResult(true);
        }

        public Task<ApplicationUser?> updateUserById(ApplicationUser user)
        {
            var existing = _users.FirstOrDefault(u => u.Id == user.Id);
            if (existing == null)
                return Task.FromResult<ApplicationUser?>(null);

            existing.Name = user.Name;
            existing.PhoneNumber = user.PhoneNumber;
            existing.Email = user.Email;
            return Task.FromResult<ApplicationUser?>(existing);
        }
    }
}