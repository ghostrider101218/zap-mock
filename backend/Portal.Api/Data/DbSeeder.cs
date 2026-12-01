using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Portal.Api.Models;

namespace Portal.Api.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext db, ILogger logger)
    {
        if (!db.Usuarios.Any())
        {
            var hasher = new PasswordHasher<Usuario>();
            CrearUsuario(db, hasher, logger, "ADMIN_EMAIL", "ADMIN_PASSWORD", Roles.Admin, "Administración");
            CrearUsuario(db, hasher, logger, "DEMO_USER_EMAIL", "DEMO_USER_PASSWORD", Roles.Usuario, "Usuario de demostración");
            db.SaveChanges();
        }

        if (db.Comunicados.Any())
            return;

        var admin = db.Usuarios.FirstOrDefault(u => u.Rol == Roles.Admin);
        if (admin is null)
        {
            logger.LogWarning("No hay usuario administrador. No se crearon comunicados de ejemplo.");
            return;
        }

        var ahora = DateTime.UtcNow;
        var ejemplos = new (string Titulo, string Categoria, string Contenido, int Dias)[]
        {
            ("Bienvenida al periodo", Categorias.Institucional,
                "El portal reúne los comunicados oficiales del periodo. Revise esta página para enterarse de horarios, actividades y avisos de la institución.", 18),
            ("Protocolo de acceso a las instalaciones", Categorias.Seguridad,
                "A partir de esta semana el ingreso al edificio principal se realiza con credencial visible. El personal de recepción puede orientar a las visitas.", 16),
            ("Taller de correo institucional", Categorias.Capacitacion,
                "Habrá un taller presencial sobre el uso del correo institucional, las firmas y el envío de adjuntos. La inscripción se hace en la oficina de capacitación.", 14),
            ("Calendario de actividades de marzo", Categorias.Institucional,
                "El calendario del mes incluye reuniones de área, la jornada de puertas abiertas y el cierre de solicitudes administrativas. Consulte las fechas en la secretaría.", 12),
            ("Simulacro de evacuación", Categorias.Seguridad,
                "El viernes se realizará un simulacro de evacuación a las 10:00. Al escuchar la alarma, siga la señalización y reúnase en el punto de encuentro del patio central.", 10),
            ("Curso de contraseñas y cuentas", Categorias.Capacitacion,
                "El curso explica cómo elegir una contraseña larga, cómo guardarla y cuándo pedir el restablecimiento a la mesa de ayuda. No comparta sus claves por correo ni por teléfono.", 8),
            ("Horario de atención de secretaría", Categorias.Institucional,
                "La secretaría atiende de lunes a viernes, de 8:00 a 16:00. Los trámites de constancias se reciben hasta las 15:00 para entregarse al día hábil siguiente.", 6),
            ("Mantenimiento de control de acceso", Categorias.Seguridad,
                "El sábado el control de acceso del estacionamiento estará en mantenimiento entre las 7:00 y las 11:00. Use la entrada peatonal de la calle norte durante ese intervalo.", 4),
            ("Inducción para personal nuevo", Categorias.Capacitacion,
                "La inducción cubre el recorrido por las instalaciones, los canales de comunicación internos y el directorio de áreas. La sesión dura dos horas y comienza a las 9:00.", 2),
            ("Cierre de solicitudes del trimestre", Categorias.Institucional,
                "Las solicitudes administrativas del trimestre se reciben hasta el último día hábil del mes. Después de esa fecha quedan para el periodo siguiente.", 1)
        };

        foreach (var ejemplo in ejemplos)
        {
            db.Comunicados.Add(new Comunicado
            {
                Titulo = ejemplo.Titulo,
                Categoria = ejemplo.Categoria,
                Contenido = ejemplo.Contenido,
                FechaPublicacion = ahora.AddDays(-ejemplo.Dias),
                AutorId = admin.Id
            });
        }

        db.SaveChanges();
    }

    private static void CrearUsuario(
        AppDbContext db,
        PasswordHasher<Usuario> hasher,
        ILogger logger,
        string emailVariable,
        string passwordVariable,
        string rol,
        string nombre)
    {
        var email = Environment.GetEnvironmentVariable(emailVariable);
        var password = Environment.GetEnvironmentVariable(passwordVariable);
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("{EmailVariable} o {PasswordVariable} no están definidas. No se creó el usuario {Rol}.", emailVariable, passwordVariable, rol);
            return;
        }

        var usuario = new Usuario
        {
            Nombre = nombre,
            Correo = email.Trim().ToLowerInvariant(),
            Rol = rol,
            FechaRegistro = DateTime.UtcNow
        };
        usuario.PasswordHash = hasher.HashPassword(usuario, password);
        db.Usuarios.Add(usuario);
    }
}
