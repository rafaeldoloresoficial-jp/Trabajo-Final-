using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using APInueva_autenticacion_mediante_JSON_Web_Tokens.Data;
using APInueva_autenticacion_mediante_JSON_Web_Tokens.Models;
using APInueva_autenticacion_mediante_JSON_Web_Tokens.Helpers;

namespace APInueva_autenticacion_mediante_JSON_Web_Tokens.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public AuthController(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] Usuario login)
        {
            var passwordHash = HashHelper.ComputeSha256Hash(login.PasswordHash);

            var usuario = _context.Usuarios
                .FirstOrDefault(u => u.Correo == login.Correo && u.PasswordHash == passwordHash);

            if (usuario == null)
            {
                return Unauthorized("Credenciales incorrectas");
            }

            var token = GenerateJwtToken(usuario);

            return Ok(new { token });
        }

        [HttpPost("refresh")]
        public IActionResult Refresh()
        {
            var username = User.Identity?.Name;

            if (username == null)
            {
                return Unauthorized();
            }

            var usuario = _context.Usuarios.FirstOrDefault(u => u.Correo == username);

            if (usuario == null)
            {
                return Unauthorized();
            }

            var token = GenerateJwtToken(usuario);

            return Ok(new { token });
        }

        private string GenerateJwtToken(Usuario usuario)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, usuario.Correo),
                new Claim("id", usuario.Id.ToString())
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["Jwt:Key"])
            );

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(30),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}