using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using SharedLibrary.Configuration;
using SharedLibrary.Services;

namespace SharedLibrary.Extensions;

public static class CustomTokenAuth
{
    public static void AddCustomTokenAuth(this IServiceCollection services, IConfiguration configuration, CustomTokenOptions tokenOptions)
    {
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
          
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidIssuer = tokenOptions.Issuer,
                ValidAudience = tokenOptions.Audience[0],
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
