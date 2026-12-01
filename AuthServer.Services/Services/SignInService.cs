using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace AuthServer.Services.Services
{
    internal static class SignInService
    {
        public static SecurityKey GetSymmetricSecurityKey(string securityKey)
        {
            return new SymmetricSecurityKey(Encoding.UTF8.GetBytes(securityKey));
        }
    }
}
