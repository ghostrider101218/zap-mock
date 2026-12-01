using System.ComponentModel.DataAnnotations;

namespace Portal.Api.Dtos;

public class RegistroRequest
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MinLength(2, ErrorMessage = "El nombre debe tener al menos 2 caracteres.")]
    [MaxLength(100, ErrorMessage = "El nombre no puede superar 100 caracteres.")]
    public string Nombre { get; set; } = "";

    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "El correo no es válido.")]
    [MaxLength(200, ErrorMessage = "El correo no puede superar 200 caracteres.")]
    public string Correo { get; set; } = "";

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [MinLength(8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres.")]
    [MaxLength(100, ErrorMessage = "La contraseña no puede superar 100 caracteres.")]
    public string Password { get; set; } = "";
}

public class LoginRequest
{
    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "El correo no es válido.")]
    [MaxLength(200)]
    public string Correo { get; set; } = "";

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [MaxLength(100)]
    public string Password { get; set; } = "";
}

public class PerfilUpdateRequest
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MinLength(2, ErrorMessage = "El nombre debe tener al menos 2 caracteres.")]
    [MaxLength(100, ErrorMessage = "El nombre no puede superar 100 caracteres.")]
    public string Nombre { get; set; } = "";

    [MaxLength(100)]
    public string? PasswordActual { get; set; }

    [MaxLength(100)]
    public string? PasswordNueva { get; set; }
}

public class ComunicadoRequest
{
    [Required(ErrorMessage = "El título es obligatorio.")]
    [MinLength(3, ErrorMessage = "El título debe tener al menos 3 caracteres.")]
    [MaxLength(200, ErrorMessage = "El título no puede superar 200 caracteres.")]
    public string Titulo { get; set; } = "";

    [Required(ErrorMessage = "El contenido es obligatorio.")]
    [MaxLength(10000, ErrorMessage = "El contenido no puede superar 10000 caracteres.")]
    public string Contenido { get; set; } = "";

    [Required(ErrorMessage = "La categoría es obligatoria.")]
    [MaxLength(50)]
    public string Categoria { get; set; } = "";
}

public class ComentarioRequest
{
    [Required(ErrorMessage = "El comentario es obligatorio.")]
    [MaxLength(1000, ErrorMessage = "El comentario no puede superar 1000 caracteres.")]
    public string Texto { get; set; } = "";
}

public class ContactoRequest
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MaxLength(100, ErrorMessage = "El nombre no puede superar 100 caracteres.")]
    public string Nombre { get; set; } = "";

    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "El correo no es válido.")]
    [MaxLength(200, ErrorMessage = "El correo no puede superar 200 caracteres.")]
    public string Correo { get; set; } = "";

    [Required(ErrorMessage = "El asunto es obligatorio.")]
    [MaxLength(150, ErrorMessage = "El asunto no puede superar 150 caracteres.")]
    public string Asunto { get; set; } = "";

    [Required(ErrorMessage = "El mensaje es obligatorio.")]
    [MaxLength(2000, ErrorMessage = "El mensaje no puede superar 2000 caracteres.")]
    public string Mensaje { get; set; } = "";
}

public record AuthResponse(string Token, string Nombre, string Correo, string Rol);

public record PerfilResponse(int Id, string Nombre, string Correo, string Rol, DateTime FechaRegistro);

public record ComunicadoListItem(
    int Id,
    string Titulo,
    string Categoria,
    DateTime FechaPublicacion,
    string AutorNombre,
    string Extracto);

public record ComentarioItem(int Id, string Texto, DateTime Fecha, string AutorNombre);

public record ComunicadoDetalle(
    int Id,
    string Titulo,
    string Contenido,
    string Categoria,
    DateTime FechaPublicacion,
    string AutorNombre,
    IReadOnlyList<ComentarioItem> Comentarios);

public record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int Total);

public record MensajeContactoItem(
    int Id,
    string Nombre,
    string Correo,
    string Asunto,
    string Mensaje,
    DateTime Fecha);
