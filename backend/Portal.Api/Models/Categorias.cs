namespace Portal.Api.Models;

public static class Categorias
{
    public const string Institucional = "Institucional";
    public const string Seguridad = "Seguridad";
    public const string Capacitacion = "Capacitación";

    public static readonly string[] Todas = [Institucional, Seguridad, Capacitacion];

    public static bool EsValida(string? categoria) =>
        categoria is not null && Todas.Contains(categoria);
}
