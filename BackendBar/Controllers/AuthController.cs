using BackendBar.Models;
using BackendBar.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BackendBar.Services;

namespace BackendBar.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var token = await _authService.Login(request);

            if (token == null)
            {
                return Unauthorized(new
                {
                    mensaje = "Usuario o contraseña incorrectos"
                });
            }

            return Ok(new
            {
                mensaje = "Inicio de sesión exitoso",
                token = token
            });
        }


        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            var resultado = await _authService.Register(request);

            if (!resultado.Succeeded)
            {
                return BadRequest(new
                {
                    errores = resultado.Errors.Select(e => e.Description)
                });
            }

            return Ok(new
            {
                mensaje = "Usuario registrado correctamente",
                usuario = request.Usuario
            });
        }

    }
}