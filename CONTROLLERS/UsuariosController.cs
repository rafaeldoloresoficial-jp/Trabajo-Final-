using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using APInueva_autenticacion_mediante_JSON_Web_Tokens.Data;
using APInueva_autenticacion_mediante_JSON_Web_Tokens.Models;
using Microsoft.AspNetCore.Authorization;
using System.Text.Json;
using System.Security.Cryptography;
using System.Text;

namespace APInueva_autenticacion_mediante_JSON_Web_Tokens.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly string _logPath = Path.Combine(Directory.GetCurrentDirectory(), "usuarios_log.txt");

        public UsuariosController(AppDbContext context)
        {
            _context = context;
        }

        // CAPTURA 3: GET /api/Usuarios
        [HttpGet]
        [AllowAnonymous] // Permite ver la lista para la captura sin pedir Token
        public async Task<ActionResult<IEnumerable<Usuario>>> GetUsuarios()
        {
            return await _context.Usuarios.ToListAsync();
        }

        // CAPTURA 2: POST /api/Usuarios (Registro con Log)
        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult<Usuario>> PostUsuario(Usuario usuario)
        {
            // Encriptar contraseña antes de guardar
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(usuario.PasswordHash));
            usuario.PasswordHash = BitConverter.ToString(hashedBytes).Replace("-", "").ToLower();

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            // --- LÓGICA DE LA TAREA 8: Guardar Log en JSON ---
            var logEntry = new
            {
                Fecha = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                Accion = "Registro de Usuario",
                UsuarioId = usuario.Id,
                Nombre = usuario.Nombre,
                Correo = usuario.Correo
            };

            string jsonLog = JsonSerializer.Serialize(logEntry) + Environment.NewLine;
            await System.IO.File.AppendAllTextAsync(_logPath, jsonLog);

            return Ok(usuario);
        }

        // CAPTURA 4: GET /api/Usuarios/logs
        [HttpGet("logs")]
        [AllowAnonymous] // Vital para que Swagger lo muestre sin error 401
        public IActionResult GetLogs()
        {
            if (!System.IO.File.Exists(_logPath))
            {
                return NotFound("El archivo de log aún no ha sido creado.");
            }

            var logs = System.IO.File.ReadAllLines(_logPath)
                .Select(line => JsonSerializer.Deserialize<object>(line))
                .ToList();

            return Ok(logs);
        }
    }
}