using System.ComponentModel.DataAnnotations;

namespace Portal.Api.Models;

public class Usuario
{
    public int Id { get; set; }

    [MaxLength(100)]
    public string Nombre { get; set; } = "";

    [MaxLength(200)]
    public string Correo { get; set; } = "";

    [MaxLength(500)]
    public string PasswordHash { get; set; } = "";

    [MaxLength(20)]
    public string Rol { get; set; } = Roles.Usuario;

    public DateTime FechaRegistro { get; set; }

    public ICollection<Comunicado> Comunicados { get; set; } = new List<Comunicado>();

    public ICollection<Comentario> Comentarios { get; set; } = new List<Comentario>();
}
