using System.ComponentModel.DataAnnotations;

namespace Portal.Api.Models;

public class MensajeContacto
{
    public int Id { get; set; }

    [MaxLength(100)]
    public string Nombre { get; set; } = "";

    [MaxLength(200)]
    public string Correo { get; set; } = "";

    [MaxLength(150)]
    public string Asunto { get; set; } = "";

    [MaxLength(2000)]
    public string Mensaje { get; set; } = "";

    public DateTime Fecha { get; set; }
}
