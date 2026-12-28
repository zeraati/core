using FastEndpoints.Security;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.DependencyInjection;

namespace Common;

public static partial class ServiceConfig
{
    const string Issuer = "Auth";
    const string Audience = "Auth.Api";

    public static IServiceCollection AddAuthConfig(this IServiceCollection services)
    {
        // jwt private key
        var privateKey = "jwt-private-key.pem";
        if (File.Exists(privateKey))
        {
            services.Configure<JwtCreationOptions>(x =>
            {
                x.SigningKey = File.ReadAllText(privateKey);
                x.SigningStyle = TokenSigningStyle.Asymmetric;
                x.SigningAlgorithm = SecurityAlgorithms.RsaSha256;
                x.Issuer = Issuer;
                x.Audience = Audience;
                x.KeyIsPemEncoded = true;
            });
        }

        // jwt public key
        var publicKey = "jwt-public-key.pem";
        if (File.Exists(publicKey))
        {
            services.Configure<JwtSigningOptions>(x =>
            {
                x.SigningKey = File.ReadAllText(publicKey);
                x.KeyIsPemEncoded = true;
                x.SigningStyle = TokenSigningStyle.Asymmetric;
            });
        }

        // jwt config
        services.AddAuthenticationJwtBearer(x => { },
            y =>
            {
                y.TokenValidationParameters.ValidIssuer = Issuer;
                y.TokenValidationParameters.ValidAudience = Audience;
            }).AddAuthorization();

        return services;
    }
}
