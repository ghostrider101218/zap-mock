using System.ComponentModel.DataAnnotations;

namespace Portal.Api.Services;

public class ServiceResult<T>
{
    public bool Ok { get; init; }

    public int Status { get; init; }

    public string? Mensaje { get; init; }

    public T? Data { get; init; }

    public static ServiceResult<T> Success(T data, int status = StatusCodes.Status200OK) =>
        new() { Ok = true, Status = status, Data = data };

    public static ServiceResult<T> Fail(int status, string mensaje) =>
        new() { Ok = false, Status = status, Mensaje = mensaje };
}

public static class InputValidation
{
    public static string? Errores(object model)
    {
        var results = new List<ValidationResult>();
        var context = new ValidationContext(model);
        if (Validator.TryValidateObject(model, context, results, validateAllProperties: true))
            return null;

        return string.Join(" ", results.Select(r => r.ErrorMessage).Where(m => !string.IsNullOrWhiteSpace(m)));
    }
}

public static class Mensajes
{
    public const string CredencialesInvalidas = "Correo o contraseña incorrectos.";
}
