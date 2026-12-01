namespace Portal.Api.Services;

public class JwtOptions
{
    public const string Issuer = "portal-ciberdefensa";
    public const string Audience = "portal-ciberdefensa";

    public string Secret { get; set; } = "";
}
