using CRMSystem.Api.Data;
using CRMSystem.Api.DTOs.InteractionTypes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRMSystem.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class InteractionTypesController : ControllerBase
    {
        private readonly AppDbContext _context;
        public InteractionTypesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<InteractionTypeResponseDto>>> GetAllInteractionTypes()
        {
            var interactionTypes = await _context.InteractionTypes.Select(it => new InteractionTypeResponseDto
            {
                InteractionTypeId = it.InteractionTypeId,
                Name = it.Name
            }).ToListAsync();

            return (interactionTypes);
        }
    }
}
