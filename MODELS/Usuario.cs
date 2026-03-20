using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace APInueva_autenticacion_mediante_JSON_Web_Tokens.Models
{
    public class Usuario
    {
        [Key] // Define explícitamente que es la llave primaria
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "El formato del correo no es válido")]
        public string Correo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        // El hash suele ser largo, así que no le ponemos un MaxLength pequeño
        public string PasswordHash { get; set; } = string.Empty;
    }
}