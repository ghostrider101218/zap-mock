using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portal.Api.Dtos;
using Portal.Api.Services;

namespace Portal.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _auth;

    public AuthController(AuthService auth)
    {
        _auth = auth;
    }

    [HttpPost("registro")]
    public ActionResult<AuthResponse> Registro(RegistroRequest request)
    {
        var result = _auth.Register(request);
        return ToAction(result);
    }

    [HttpPost("login")]
    public ActionResult<AuthResponse> Login(LoginRequest request)
    {
        var result = _auth.Login(request);
        return ToAction(result);
    }

    [Authorize]
    [HttpGet("yo")]
    public ActionResult<PerfilResponse> Yo()
    {
        var perfil = _auth.GetPerfil(UserId());
        if (perfil is null)
            return NotFound(new { mensaje = "Usuario no encontrado." });
        return Ok(perfil);
    }

    private ActionResult<AuthResponse> ToAction(ServiceResult<AuthResponse> result)
    {
        if (!result.Ok)
            return StatusCode(result.Status, new { mensaje = result.Mensaje });
        return StatusCode(result.Status, result.Data);
    }

    private int UserId() => int.Parse(User.FindFirstValue("sub")!);
}
