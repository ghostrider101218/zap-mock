using Portal.Api.Data;
using Portal.Api.Dtos;
using Portal.Api.Models;

namespace Portal.Api.Services;

public class ContactoService
{
    private readonly AppDbContext _db;

    public ContactoService(AppDbContext db)
    {
        _db = db;
    }

    public ServiceResult<MensajeContactoItem> Create(ContactoRequest request)
    {
        var error = InputValidation.Errores(request);
        if (error is not null)
            return ServiceResult<MensajeContactoItem>.Fail(StatusCodes.Status400BadRequest, error);

        var mensaje = new MensajeContacto
        {
            Nombre = request.Nombre.Trim(),
            Correo = request.Correo.Trim().ToLowerInvariant(),
            Asunto = request.Asunto.Trim(),
            Mensaje = request.Mensaje.Trim(),
            Fecha = DateTime.UtcNow
        };
        _db.MensajesContacto.Add(mensaje);
        _db.SaveChanges();

        return ServiceResult<MensajeContactoItem>.Success(ToItem(mensaje), StatusCodes.Status201Created);
    }

    public IReadOnlyList<MensajeContactoItem> List()
    {
        return _db.MensajesContacto
            .OrderByDescending(m => m.Fecha)
            .Select(m => new MensajeContactoItem(m.Id, m.Nombre, m.Correo, m.Asunto, m.Mensaje, m.Fecha))
            .ToList();
    }

    private static MensajeContactoItem ToItem(MensajeContacto m) =>
        new(m.Id, m.Nombre, m.Correo, m.Asunto, m.Mensaje, m.Fecha);
}
