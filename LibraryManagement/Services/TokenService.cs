using LibraryManagement.Interfaces.IServices;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace LibraryManagement.Services
{
    public class TokenService:ITokenService
    {
        private readonly IConfiguration _configuration;
        public TokenService(IConfiguration configuration)
        {

            _configuration = configuration;
        }   
        public string GenerateToken(string userName, string role)
        {
            // Read values from configuration (appsettings.json )
            var key = _configuration["Jwt:Key"];
            var issuer = _configuration["Jwt:Issuer"];
            var audience = _configuration["Jwt:Audience"];

            //creates symmetric key from the secret key
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));

            //define signing credentials using the key and algorithm
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            //contains the user data 
            var claims = new[]
            {
                new Claim(ClaimTypes.Name,userName),
                new Claim (ClaimTypes.Role,role)
            };

            //here actual token is created 
            var token = new JwtSecurityToken(
                issuer:issuer,
                audience:audience,
                claims:claims,
                expires:DateTime.UtcNow.AddHours(2),
                signingCredentials:credentials
                );
           
            //converted to string and returned
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
