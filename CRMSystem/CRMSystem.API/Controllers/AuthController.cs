using CRMSystem.Api.Data;
using CRMSystem.Api.DTOs.Auth;
using CRMSystem.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CRMSystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IPasswordHasher<User> _hasher;
        private readonly IConfiguration _config; //O IConfiguration é um objeto do ASP.Net que dá acesso á configuração da aplicação como appsettings.json, váriaveis de ambiente, etc...Serve para ir buscar por exemplo o Jwt:Issuer, o Jwt:Key, etc...

        public AuthController(AppDbContext context, IPasswordHasher<User> hasher, IConfiguration config)
        {
            _context = context;
            _hasher = hasher;
            _config = config;
        }

        // Cria o primeiro Gestor. Só funciona se ainda não existir nenhum Gestor ativo.
        [HttpPost("setup")]
        public async Task<ActionResult> Setup(SetupDto dto)
        {
            var gestorExists = await _context.Users
                .AnyAsync(u => u.IsActive && u.Role.RoleName == "Gestor");
            if (gestorExists)
            {
                return BadRequest("O setup já foi feito. Peça a um Gestor para criar novos utilizadores.");
            }

            var emailExists = await _context.Users.AnyAsync(u => u.Email == dto.Email);
            if (emailExists)
            {
                return BadRequest("Já existe um utilizador com este email.");
            }
            //Busca o role certo
            var gestorRole = await _context.Roles.FirstAsync(r => r.RoleName == "Gestor");

            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                RoleId = gestorRole.RoleId,//Atribui o role
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };
            user.PasswordHash = _hasher.HashPassword(user, dto.Password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new { user.UserId, user.FullName, user.Email });
        }

        // Só um Gestor autenticado cria utilizadores.
        [Authorize(Roles = "Gestor")]
        [HttpPost("register")]
        public async Task<ActionResult> Register(RegisterDto dto)
        {
            var emailExists = await _context.Users.AnyAsync(u => u.Email == dto.Email);
            if (emailExists)
            {
                return BadRequest("Já existe um utilizador com este email.");
            }

            var roleExists = await _context.Roles.AnyAsync(r => r.RoleId == dto.RoleId);
            if (!roleExists)
            {
                return BadRequest("Role não encontrado.");
            }

            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                RoleId = dto.RoleId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };
            // Gera o hash (nunca se guarda a password original)
            user.PasswordHash = _hasher.HashPassword(user, dto.Password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new { user.UserId, user.FullName, user.Email });
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            // Mesma mensagem para email errado, inativo ou password errada
            if (user == null || !user.IsActive)
            {
                return Unauthorized("Email ou password inválidos.");
            }

            var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
            if (result == PasswordVerificationResult.Failed)
            {
                return Unauthorized("Email ou password inválidos.");
            }
            //Atualiza data de último login
            user.LastLogin = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var expires = DateTime.UtcNow.AddMinutes(_config.GetValue<int>("Jwt:ExpiresInMinutes"));

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Role, user.Role.RoleName)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: expires,
                signingCredentials: creds);

            return Ok(new AuthResponseDto
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                ExpiresAt = expires,
                UserId = user.UserId,
                FullName = user.FullName,
                RoleName = user.Role.RoleName
            });
        }

        // Dados de quem está autenticado (o UserId vem do token)
        [Authorize]
        [HttpGet("me")]
        public async Task<ActionResult> Me()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var user = await _context.Users
                .Where(u => u.UserId == userId && u.IsActive)
                .Select(u => new
                {
                    u.UserId,
                    u.FullName,
                    u.Email,
                    RoleName = u.Role.RoleName,
                    u.LastLogin
                })
                .FirstOrDefaultAsync();

            if (user == null)
            {
                return Unauthorized();
            }

            return Ok(user);
        }

        // Cada utilizador muda a sua própria password
        [Authorize]
        [HttpPut("change-password")]
        public async Task<ActionResult> ChangePassword(ChangePasswordDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var user = await _context.Users.FindAsync(userId);
            if (user == null || !user.IsActive)
            {
                return Unauthorized();
            }

            var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, dto.CurrentPassword);
            if (result == PasswordVerificationResult.Failed)
            {
                return BadRequest("A password atual está incorreta.");
            }

            user.PasswordHash = _hasher.HashPassword(user, dto.NewPassword);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}