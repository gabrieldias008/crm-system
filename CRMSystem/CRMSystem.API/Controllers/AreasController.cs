using CRMSystem.Api.Data;
using CRMSystem.Api.DTOs.Areas;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRMSystem.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class AreasController : ControllerBase
    {
        private readonly AppDbContext _context;
        public AreasController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<AreaResponseDto>>> GetAllAreas()
        {
            var areas = await _context.Areas.Select(a => new AreaResponseDto
            {
                AreaId = a.AreaId,
                AreaName = a.AreaName
            }).ToListAsync();

            return(areas);
        }
    }
}
