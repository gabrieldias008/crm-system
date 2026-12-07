using CRMSystem.Api.Data;
using CRMSystem.Api.DTOs.Stages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRMSystem.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class StagesController : ControllerBase
    {
        private readonly AppDbContext _context;
        public StagesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<StageResponseDto>>> GetAllStages()
        {
            var stages = await _context.Stages.Select(s => new StageResponseDto
            {
                StageId = s.StageId,
                Name = s.Name,
                Position = s.Position
            }).ToListAsync();
            
            return Ok(stages);
        }
    }
}
