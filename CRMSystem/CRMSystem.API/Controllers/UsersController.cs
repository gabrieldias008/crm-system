    using CRMSystem.Api.Data;
    using CRMSystem.Api.DTOs.Users;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using System.Security.Claims;

    namespace CRMSystem.Api.Controllers
    {
        //Só o Gestor vê isto tudo
        [Authorize(Roles = "Gestor")]
        [ApiController]
        [Route("api/[controller]")]
        public class UsersController : ControllerBase
        {
            private readonly AppDbContext _context;
            public UsersController(AppDbContext context)
            {
                _context = context;
            }

            [HttpGet]
            public async Task<ActionResult<List<UserResponseDto>>> GetAllUsers()
            {
                var users = await _context.Users.Select(u => new UserResponseDto
                {
                    UserId = u.UserId,
                    FullName = u.FullName,
                    Email = u.Email,
                    RoleName = u.Role.RoleName,
                    IsActive = u.IsActive,
                    LastLogin = u.LastLogin,
                    CreatedAt = u.CreatedAt
                }).ToListAsync();

                return Ok(users);
            }

            [HttpGet ("{id}")]
            public async Task<ActionResult<UserResponseDto>> GetUserById(int id)
            {
                var user = await _context.Users.Where(u => u.UserId == id)
                    .Select(u => new UserResponseDto
                    {
                        UserId = u.UserId,
                        FullName = u.FullName,
                        Email = u.Email,
                        RoleName = u.Role.RoleName,
                        IsActive = u.IsActive,
                        LastLogin = u.LastLogin,
                        CreatedAt = u.CreatedAt
                    }).FirstOrDefaultAsync();

                if(user == null)
                {
                    return NotFound();
                }

                return Ok(user);
            }

            [HttpPut("{id}/status")]
            public async Task<ActionResult> ChangeUserStatus(int id, UserStatusDto statusDto)
            {
                var user = await _context.Users.FindAsync(id);
                if (user == null)
                {
                    return NotFound();
                }

                //ID de quem está a fazer o pedido
                var currentUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

                //Impedimos a desativação da própria conta
                if (id == currentUserId && !statusDto.IsActive)
                {
                    return BadRequest("Não pode desativar a sua própria conta.");
                }

                user.IsActive = statusDto.IsActive;
                await _context.SaveChangesAsync();

                return NoContent();
            }
        }
    }
