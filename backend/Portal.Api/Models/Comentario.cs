using System.ComponentModel.DataAnnotations;

namespace Portal.Api.Models;

public class Comentario
{
    public int Id { get; set; }

    public int ComunicadoId { get; set; }

    public Comunicado Comunicado { get; set; } = null!;

    public int UsuarioId { get; set; }

    public Usuario Usuario { get; set; } = null!;

    [MaxLength(1000)]
    public string Texto { get; set; } = "";

    public DateTime Fecha { get; set; }
}
