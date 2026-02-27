using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using MyWebApi.Domain.DTOs;
using MyWebApi.Domain.Model;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MyWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private const string Issuer = "Jwt:Issuer";
        private const string Audience = "Jwt:Audience";
        private const string SecretKey = "Jwt:Key";

        private readonly IConfiguration _config;

        private readonly List<User> _users = [
            new User { Id = 1,
                       Email = "intern1@gmail.com",
                       Name = "Intern name 1",
                       Password = "intern1" ,
                       Permissions = [
                            "product-read",
                            "order-read",
                            "order-write"
                       ],
                       Role = Domain.Role.Intern
            },
            new User { Id = 2,
                       Email = "senior@gmail.com",
                       Name = "Senior name",
                       Password = "senior" ,
                       Permissions = [
                            "product-read",
                            "product-write",
                            "order-read",
                            "order-write"
                       ],
                       Role = Domain.Role.Senior
            }
        ];

        public AuthController(IConfiguration config)
        {
            _config = config;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] GenerateTokenDTO request)
        {
            var existingUser = _users.FirstOrDefault(u => u.Email == request.Email && u.Password == request.Password);

            if (existingUser == null)
            {
                return Unauthorized("Invalid email or password.");
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config[SecretKey]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim("name", existingUser.Name),
                new Claim("email", existingUser.Email),
                new Claim("role", existingUser.Role.ToString())
            };

            foreach (var permission in existingUser.Permissions)
            {
                claims.Add(new Claim("permissions", permission));
            }

            var token = new JwtSecurityToken(
                    issuer: _config[Issuer],
                    audience: _config[Audience],
                    claims: claims,
                    expires: DateTime.Now.AddMinutes(30),
                    signingCredentials: creds
            );
            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token)
            });
        }
    }
}