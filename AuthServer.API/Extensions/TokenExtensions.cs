using AuthServer.Core.Services;
using AuthServer.Services.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using SharedLibrary.Configuration;

namespace AuthServer.API.Extensions;

public static class TokenExtensions
{
    public static void AddAuthServerToken(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<ITokenService, TokenService>();
        services.Configure<CustomTokenOptions>(configuration.GetSection("TokenOption"));

        services.AddAuthentication(options =>
        {
            // Isteğin kimliğini belirlemek için varsayılan olarak JWT Bearer mekanizmasını kullanır.
            // Token geçerliyse içindeki kimlik ve claim’ler HttpContext.User üzerinden erişilebilir.
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            //[Authorize] ile korunan bir endpoint’e doğrulanmış kimlik olmadan erişildiğinde JWT Bearer mekanizması devreye girer.
            //Bu mekanizma 401 Unauthorized ve WWW-Authenticate: Bearer başlığı döndürür.
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        }).AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
        {
            // Token Dogrulama Islemleri
            var tokenOptions = configuration.GetRequiredSection("TokenOption").Get<CustomTokenOptions>()
                ?? throw new InvalidOperationException("TokenOption configuration is missing.");
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidIssuer = tokenOptions.Issuer,
                ValidAudience = "www.authserver.com",
                IssuerSigningKey = SignInService.GetSymmetricSecurityKey(tokenOptions.SecurityKey),
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidateAudience = true,
                ValidateIssuer = true,
                ClockSkew = TimeSpan.Zero
            };
        });
    }
}
