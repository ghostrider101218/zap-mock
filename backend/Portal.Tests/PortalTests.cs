using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Portal.Api.Data;
using Portal.Api.Dtos;
using Portal.Api.Models;
using Portal.Api.Services;

namespace Portal.Tests;

public class AuthServiceTests
{
    [Fact]
    public void Registro_CreaUsuario()
    {
        var auth = CreateAuth(out _);
        var result = auth.Register(new RegistroRequest
        {
            Nombre = "Ana Ruiz",
            Correo = "ana@ejemplo.test",
            Password = "clave1234"
        });

        Assert.True(result.Ok);
        Assert.Equal(201, result.Status);
        Assert.Equal("Ana Ruiz", result.Data!.Nombre);
        Assert.Equal(Roles.Usuario, result.Data.Rol);
        Assert.False(string.IsNullOrWhiteSpace(result.Data.Token));
    }

    [Fact]
    public void Registro_RechazaCorreoDuplicado()
    {
        var auth = CreateAuth(out _);
        var request = new RegistroRequest
        {
            Nombre = "Ana Ruiz",
            Correo = "ana@ejemplo.test",
            Password = "clave1234"
        };
        auth.Register(request);

        var result = auth.Register(new RegistroRequest
        {
            Nombre = "Otra Ana",
            Correo = "ANA@ejemplo.test",
            Password = "clave1234"
        });

        Assert.False(result.Ok);
        Assert.Equal(409, result.Status);
    }

    [Fact]
    public void Login_DevuelveToken_SiCredencialesValidas()
    {
        var auth = CreateAuth(out _);
        auth.Register(new RegistroRequest
        {
            Nombre = "Ana Ruiz",
            Correo = "ana@ejemplo.test",
            Password = "clave1234"
        });

        var result = auth.Login(new LoginRequest
        {
            Correo = "ana@ejemplo.test",
            Password = "clave1234"
        });

        Assert.True(result.Ok);
        Assert.Equal(200, result.Status);
        Assert.Contains('.', result.Data!.Token);
    }

    [Fact]
    public void Login_ErrorGenerico_SiCredencialesInvalidas()
    {
        var auth = CreateAuth(out _);
        auth.Register(new RegistroRequest
        {
            Nombre = "Ana Ruiz",
            Correo = "ana@ejemplo.test",
            Password = "clave1234"
        });

        var claveIncorrecta = auth.Login(new LoginRequest
        {
            Correo = "ana@ejemplo.test",
            Password = "incorrecta"
        });
        var correoDesconocido = auth.Login(new LoginRequest
        {
            Correo = "nadie@ejemplo.test",
            Password = "clave1234"
        });

        Assert.Equal(401, claveIncorrecta.Status);
        Assert.Equal(401, correoDesconocido.Status);
        Assert.Equal(Mensajes.CredencialesInvalidas, claveIncorrecta.Mensaje);
        Assert.Equal(claveIncorrecta.Mensaje, correoDesconocido.Mensaje);
    }

    private static AuthService CreateAuth(out AppDbContext db)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        db = new AppDbContext(options);
        var hasher = new PasswordHasher<Usuario>();
        var jwt = new JwtOptions { Secret = new string('k', 48) };
        return new AuthService(db, hasher, jwt);
    }
}

public class ComunicadoServiceTests
{
    [Fact]
    public void Busqueda_FiltraPorTextoYCategoria()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        using var db = new AppDbContext(options);
        var autor = new Usuario
        {
            Nombre = "Admin",
            Correo = "admin@ejemplo.test",
            PasswordHash = "hash",
            Rol = Roles.Admin,
            FechaRegistro = DateTime.UtcNow
        };
        db.Usuarios.Add(autor);
        db.SaveChanges();

        db.Comunicados.AddRange(
            new Comunicado
            {
                Titulo = "Plan de evacuación",
                Contenido = "Punto de encuentro en el patio.",
                Categoria = Categorias.Seguridad,
                FechaPublicacion = DateTime.UtcNow.AddDays(-1),
                AutorId = autor.Id
            },
            new Comunicado
            {
                Titulo = "Jornada de inducción",
                Contenido = "Recorrido para personal nuevo.",
                Categoria = Categorias.Capacitacion,
                FechaPublicacion = DateTime.UtcNow,
                AutorId = autor.Id
            });
        db.SaveChanges();

        var service = new ComunicadoService(db);

        var porTextoYCategoria = service.Search("evacuación", Categorias.Seguridad, 1);
        var otraCategoria = service.Search("jornada", Categorias.Seguridad, 1);
        var soloCategoria = service.Search(null, Categorias.Capacitacion, 1);

        Assert.Equal(1, porTextoYCategoria.Total);
        Assert.Equal("Plan de evacuación", porTextoYCategoria.Items[0].Titulo);
        Assert.Equal(0, otraCategoria.Total);
        Assert.Equal(1, soloCategoria.Total);
        Assert.Equal(Categorias.Capacitacion, soloCategoria.Items[0].Categoria);
    }
}
