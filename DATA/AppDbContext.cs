using Microsoft.EntityFrameworkCore;
using APInueva_autenticacion_mediante_JSON_Web_Tokens.Models;

namespace APInueva_autenticacion_mediante_JSON_Web_Tokens.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
    }
}