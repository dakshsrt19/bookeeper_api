using DSR.BK.Api.Models;
using DSR.BK.App.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace DSR.BK.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : Controller
    {
        private readonly UserService _userService;
        private readonly IConfiguration _configuration;
        public LoginController(UserService userService,IConfiguration configuration)
        {
            _userService = userService;
            _configuration = configuration;
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] Login model)
        {
            if (model == null ||
                (string.IsNullOrEmpty(model.Email) ||
                string.IsNullOrEmpty(model.Password)))
            {
                return BadRequest("Invalid login details.");
            }

            string email = !string.IsNullOrEmpty(model.Email) ? model.Email : model.Email!;

            var user = await _userService.GetUserByNameAsync(u => u.Email == email);

            if (user == null || user.Password != model.Password)
            {
                return Unauthorized("Invalid username or password.");
            }

            //var userRoles = await _roleService.GetRolesByUserAsync(user);

            var authClaims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Email ?? ""),
                new Claim("email", user.Email ?? ""),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
            };

            //var roleNames = userRoles.Select(r => r.Role.RoleName).ToList();
            //authClaims.AddRange(roleNames.Select(role => new Claim(ClaimTypes.Role, role)));

            var key = _configuration["Jwt:Key"];
            if (string.IsNullOrEmpty(key))
            {
                throw new InvalidOperationException("JWT key is missing from configuration.");
            }

            var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var tokenValidityMinutes = double.TryParse(_configuration["Jwt:TokenValidityMins"], out var mins) ? mins : 60;

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                expires: DateTime.Now.AddMinutes(tokenValidityMinutes),
                //claims: authClaims,
                signingCredentials: new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256)
            );

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token),
                expiration = token.ValidTo,
                email = user.Email,
                photo = user.Photo,
                //roles = roleNames
            });
        }
    }
}
