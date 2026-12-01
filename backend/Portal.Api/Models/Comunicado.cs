using System.ComponentModel.DataAnnotations;

namespace Portal.Api.Models;

public class Comunicado
{
    public int Id { get; set; }

    [MaxLength(200)]
    public string Titulo { get; set; } = "";

    [MaxLength(10000)]
    public string Contenido { get; set; } = "";

    [MaxLength(50)]
    public string Categoria { get; set; } = "";

    public DateTime FechaPublicacion { get; set; }

    public int AutorId { get; set; }

    public Usuario Autor { get; set; } = null!;

    public ICollection<Comentario> Comentarios { get; set; } = new List<Comentario>();
}
