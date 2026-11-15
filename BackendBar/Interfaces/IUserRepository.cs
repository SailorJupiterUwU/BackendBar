using BackendBar.Models;

namespace BackendBar.Interfaces
{
    public interface IUserRepository
    {
        Task<List<ApplicationUser>> getAllUsers();
        Task<ApplicationUser?> userById(string id);
        Task addUser(ApplicationUser user);
        Task<bool> deleteUserById(string id);
        Task<ApplicationUser?> updateUserById(ApplicationUser user);
    }
}