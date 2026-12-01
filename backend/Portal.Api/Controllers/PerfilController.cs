using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portal.Api.Dtos;
using Portal.Api.Services;

namespace Portal.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/perfil")]
public class PerfilController : ControllerBase
{
    private readonly AuthService _auth;

    public PerfilController(AuthService auth)
    {
        _auth = auth;
    }

    [HttpPut]
    public ActionResult<AuthResponse> Actualizar(PerfilUpdateRequest request)
    {
        var result = _auth.UpdatePerfil(int.Parse(User.FindFirstValue("sub")!), request);
        if (!result.Ok)
            return StatusCode(result.Status, new { mensaje = result.Mensaje });
        return Ok(result.Data);
    }
}
