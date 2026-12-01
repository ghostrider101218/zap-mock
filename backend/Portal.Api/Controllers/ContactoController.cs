using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portal.Api.Dtos;
using Portal.Api.Models;
using Portal.Api.Services;

namespace Portal.Api.Controllers;

[ApiController]
[Route("api/contacto")]
public class ContactoController : ControllerBase
{
    private readonly ContactoService _contacto;

    public ContactoController(ContactoService contacto)
    {
        _contacto = contacto;
    }

    [HttpPost]
    public ActionResult<MensajeContactoItem> Enviar(ContactoRequest request)
    {
        var result = _contacto.Create(request);
        if (!result.Ok)
            return StatusCode(result.Status, new { mensaje = result.Mensaje });
        return StatusCode(result.Status, result.Data);
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpGet]
    public ActionResult<IReadOnlyList<MensajeContactoItem>> Listar()
    {
        return Ok(_contacto.List());
    }
}
