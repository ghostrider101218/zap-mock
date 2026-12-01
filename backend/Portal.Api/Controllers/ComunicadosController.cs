using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portal.Api.Dtos;
using Portal.Api.Models;
using Portal.Api.Services;

namespace Portal.Api.Controllers;

[ApiController]
[Route("api/comunicados")]
public class ComunicadosController : ControllerBase
{
    private readonly ComunicadoService _comunicados;

    public ComunicadosController(ComunicadoService comunicados)
    {
        _comunicados = comunicados;
    }

    [HttpGet]
    public ActionResult<PagedResult<ComunicadoListItem>> Listar(
        [FromQuery] string? q,
        [FromQuery] string? categoria,
        [FromQuery] int page = 1)
    {
        return Ok(_comunicados.Search(q, categoria, page));
    }

    [HttpGet("recientes")]
    public ActionResult<IReadOnlyList<ComunicadoListItem>> Recientes()
    {
        return Ok(_comunicados.Recientes());
    }

    [HttpGet("{id:int}")]
    public ActionResult<ComunicadoDetalle> Detalle(int id)
    {
        var comunicado = _comunicados.GetById(id);
        if (comunicado is null)
            return NotFound(new { mensaje = "Comunicado no encontrado." });
        return Ok(comunicado);
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpPost]
    public ActionResult<ComunicadoDetalle> Crear(ComunicadoRequest request)
    {
        var result = _comunicados.Create(UserId(), request);
        return FromResult(result);
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpPut("{id:int}")]
    public ActionResult<ComunicadoDetalle> Editar(int id, ComunicadoRequest request)
    {
        var result = _comunicados.Update(id, request);
        return FromResult(result);
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpDelete("{id:int}")]
    public IActionResult Eliminar(int id)
    {
        var result = _comunicados.Delete(id);
        if (!result.Ok)
            return StatusCode(result.Status, new { mensaje = result.Mensaje });
        return NoContent();
    }

    [Authorize]
    [HttpPost("{id:int}/comentarios")]
    public ActionResult<ComentarioItem> Comentar(int id, ComentarioRequest request)
    {
        var result = _comunicados.AddComentario(id, UserId(), request);
        if (!result.Ok)
            return StatusCode(result.Status, new { mensaje = result.Mensaje });
        return StatusCode(result.Status, result.Data);
    }

    private ActionResult<ComunicadoDetalle> FromResult(ServiceResult<ComunicadoDetalle> result)
    {
        if (!result.Ok)
            return StatusCode(result.Status, new { mensaje = result.Mensaje });
        return StatusCode(result.Status, result.Data);
    }

    private int UserId() => int.Parse(User.FindFirstValue("sub")!);
}
