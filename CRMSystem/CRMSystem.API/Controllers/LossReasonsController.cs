using CRMSystem.Api.Data;
using CRMSystem.Api.DTOs.LossReasons;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRMSystem.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class LossReasonsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public LossReasonsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<LossReasonResponseDto>>> GetAllLossReasons()
        {
            var lossReasons = await _context.LossReasons.Where(lr => lr.IsActive).Select(lr => new LossReasonResponseDto
            {
                LossReasonId = lr.LossReasonId,
                Name = lr.Name
            }).OrderBy(lr => lr.LossReasonId).ToListAsync();

            return Ok(lossReasons);
        }
    }
}
