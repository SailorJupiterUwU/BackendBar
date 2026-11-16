using BackendBar.DTOs;
using Microsoft.AspNetCore.Identity;

namespace BackendBar.Services
{
    public interface IAuthService
    {
        Task<string?> Login(LoginRequest request);
        Task<IdentityResult> Register(RegisterRequest request);
    }
}
