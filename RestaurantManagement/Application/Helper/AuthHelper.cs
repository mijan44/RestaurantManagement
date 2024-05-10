using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Application.Helper
{
    public class AuthHelper
    {
        public static JwtSecurityToken GenerateJwtToken(IConfiguration configuration, List<Claim> claims)
        {
            var key = 
        }
    }
}
