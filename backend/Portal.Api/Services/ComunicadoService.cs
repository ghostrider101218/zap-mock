using Microsoft.EntityFrameworkCore;
using Portal.Api.Data;
using Portal.Api.Dtos;
using Portal.Api.Models;

namespace Portal.Api.Services;

public class ComunicadoService
{
    public const int PageSize = 10;

    private readonly AppDbContext _db;

    public ComunicadoService(AppDbContext db)
    {
        _db = db;
    }

    public PagedResult<ComunicadoListItem> Search(string? q, string? categoria, int page)
    {
        if (page < 1)
            page = 1;

        var query = _db.Comunicados.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim().ToLower();
            query = query.Where(c => c.Titulo.ToLower().Contains(term) || c.Contenido.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(categoria))
            query = query.Where(c => c.Categoria == categoria);

        var total = query.Count();
        var rows = query
            .OrderByDescending(c => c.FechaPublicacion)
            .ThenByDescending(c => c.Id)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .Select(c => new
            {
                c.Id,
                c.Titulo,
                c.Categoria,
                c.FechaPublicacion,
                AutorNombre = c.Autor.Nombre,
                c.Contenido
            })
            .ToList();

        var items = rows.Select(c => new ComunicadoListItem(
            c.Id,
            c.Titulo,
            c.Categoria,
            c.FechaPublicacion,
            c.AutorNombre,
            Extracto(c.Contenido))).ToList();

        return new PagedResult<ComunicadoListItem>(items, page, PageSize, total);
    }

    public IReadOnlyList<ComunicadoListItem> Recientes()
    {
        return Search(null, null, 1).Items.Take(5).ToList();
    }

    public ComunicadoDetalle? GetById(int id)
    {
        var comunicado = _db.Comunicados.AsNoTracking()
            .Include(c => c.Autor)
            .Include(c => c.Comentarios)
            .ThenInclude(c => c.Usuario)
            .FirstOrDefault(c => c.Id == id);

        if (comunicado is null)
            return null;

        var comentarios = comunicado.Comentarios
            .OrderBy(c => c.Fecha)
            .Select(c => new ComentarioItem(c.Id, c.Texto, c.Fecha, c.Usuario.Nombre))
            .ToList();

        return new ComunicadoDetalle(
            comunicado.Id,
            comunicado.Titulo,
            comunicado.Contenido,
            comunicado.Categoria,
            comunicado.FechaPublicacion,
            comunicado.Autor.Nombre,
            comentarios);
    }

    public ServiceResult<ComunicadoDetalle> Create(int autorId, ComunicadoRequest request)
    {
        var error = Validar(request);
        if (error is not null)
            return ServiceResult<ComunicadoDetalle>.Fail(StatusCodes.Status400BadRequest, error);

        var comunicado = new Comunicado
        {
            Titulo = request.Titulo.Trim(),
            Contenido = request.Contenido.Trim(),
            Categoria = request.Categoria.Trim(),
            FechaPublicacion = DateTime.UtcNow,
            AutorId = autorId
        };
        _db.Comunicados.Add(comunicado);
        _db.SaveChanges();

        return ServiceResult<ComunicadoDetalle>.Success(GetById(comunicado.Id)!, StatusCodes.Status201Created);
    }

    public ServiceResult<ComunicadoDetalle> Update(int id, ComunicadoRequest request)
    {
        var error = Validar(request);
        if (error is not null)
            return ServiceResult<ComunicadoDetalle>.Fail(StatusCodes.Status400BadRequest, error);

        var comunicado = _db.Comunicados.FirstOrDefault(c => c.Id == id);
        if (comunicado is null)
            return ServiceResult<ComunicadoDetalle>.Fail(StatusCodes.Status404NotFound, "Comunicado no encontrado.");

        comunicado.Titulo = request.Titulo.Trim();
        comunicado.Contenido = request.Contenido.Trim();
        comunicado.Categoria = request.Categoria.Trim();
        _db.SaveChanges();

        return ServiceResult<ComunicadoDetalle>.Success(GetById(comunicado.Id)!);
    }

    public ServiceResult<bool> Delete(int id)
    {
        var comunicado = _db.Comunicados.FirstOrDefault(c => c.Id == id);
        if (comunicado is null)
            return ServiceResult<bool>.Fail(StatusCodes.Status404NotFound, "Comunicado no encontrado.");

        _db.Comunicados.Remove(comunicado);
        _db.SaveChanges();
        return ServiceResult<bool>.Success(true, StatusCodes.Status204NoContent);
    }

    public ServiceResult<ComentarioItem> AddComentario(int comunicadoId, int usuarioId, ComentarioRequest request)
    {
        var error = InputValidation.Errores(request);
        if (error is not null)
            return ServiceResult<ComentarioItem>.Fail(StatusCodes.Status400BadRequest, error);

        if (string.IsNullOrWhiteSpace(request.Texto))
            return ServiceResult<ComentarioItem>.Fail(StatusCodes.Status400BadRequest, "El comentario es obligatorio.");

        if (!_db.Comunicados.Any(c => c.Id == comunicadoId))
            return ServiceResult<ComentarioItem>.Fail(StatusCodes.Status404NotFound, "Comunicado no encontrado.");

        var usuario = _db.Usuarios.AsNoTracking().FirstOrDefault(u => u.Id == usuarioId);
        if (usuario is null)
            return ServiceResult<ComentarioItem>.Fail(StatusCodes.Status401Unauthorized, "Sesión no válida.");

        var comentario = new Comentario
        {
            ComunicadoId = comunicadoId,
            UsuarioId = usuarioId,
            Texto = request.Texto.Trim(),
            Fecha = DateTime.UtcNow
        };
        _db.Comentarios.Add(comentario);
        _db.SaveChanges();

        return ServiceResult<ComentarioItem>.Success(
            new ComentarioItem(comentario.Id, comentario.Texto, comentario.Fecha, usuario.Nombre),
            StatusCodes.Status201Created);
    }

    private static string? Validar(ComunicadoRequest request)
    {
        var error = InputValidation.Errores(request);
        if (error is not null)
            return error;

        if (string.IsNullOrWhiteSpace(request.Contenido))
            return "El contenido es obligatorio.";

        if (!Categorias.EsValida(request.Categoria?.Trim()))
            return "La categoría no es válida.";

        return null;
    }

    private static string Extracto(string contenido)
    {
        var texto = contenido.Trim();
        return texto.Length > 180 ? texto[..180] + "…" : texto;
    }
}
