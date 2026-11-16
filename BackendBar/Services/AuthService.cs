
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Azure.Core;
using BackendBar.DTOs;
using BackendBar.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace BackendBar.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _config;

        public AuthService(
            UserManager<ApplicationUser> userManager,
            IConfiguration config)
        {
            _userManager = userManager;
            _config = config;
        }

        public async Task<string?> Login(LoginRequest request)
        {
            var user = await _userManager.FindByNameAsync(request.Usuario)
                ?? await _userManager.FindByEmailAsync(request.Usuario);

            if (user == null)
                return null;

            if (await _userManager.IsLockedOutAsync(user))
                return null;

            if (!await _userManager.CheckPasswordAsync(user, request.Password))
            {
                await _userManager.AccessFailedAsync(user);
                return null;
            }

            await _userManager.ResetAccessFailedCountAsync(user);

            var roles = await _userManager.GetRolesAsync(user);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id),
                new Claim(ClaimTypes.Name, user.UserName ?? string.Empty),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            foreach (var rol in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, rol));
            }

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["Jwt:Key"]!)
            );

            var creds = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256
            );

            var expira = DateTime.UtcNow.AddHours(1);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: expira,
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }


        public async Task<IdentityResult> Register(RegisterRequest request)
        {
            var user = new ApplicationUser
            {
                UserName = request.Usuario,
                Email = request.Email,
                Name = request.NombreCompleto
            };

            var resultado = await _userManager.CreateAsync(user, request.Password);

            if (!resultado.Succeeded)
            {
                return resultado;
            }

            // El rol lo decide el servidor, nunca el cliente
            var resultadoRol = await _userManager.AddToRoleAsync(user, "Usuario");

            if (!resultadoRol.Succeeded)
            {
                // Si no se pudo asignar el rol, eliminamos el usuario creado
                await _userManager.DeleteAsync(user);
                return resultadoRol;
            }

            return IdentityResult.Success;
        }

    }
}
