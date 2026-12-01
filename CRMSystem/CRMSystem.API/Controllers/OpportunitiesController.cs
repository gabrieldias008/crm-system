using CRMSystem.Api.Data;
using CRMSystem.Api.DTOs.Opportunities;
using CRMSystem.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRMSystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OpportunitiesController : ControllerBase
    {
        private readonly AppDbContext _context;
        public OpportunitiesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<OpportunityResponseDto>>> GetAllOpportunities()
        {
            var opportunities = await _context.Opportunities.Select(op => new OpportunityResponseDto
            {
                OpportunityId = op.OpportunityId,
                Title = op.Title,
                CompanyId = op.CompanyId,
                CompanyName = op.Company.CompanyName,
                ContactId = op.ContactId,
                ContactName = op.Contact != null ? op.Contact.FullName : null, //Se o contacto existir usa o FullName, senão é null
                OwnerId = op.OwnerId,
                OwnerName = op.Owner.FullName,
                StageId = op.StageId,
                StageName = op.Stage.Name,
                Amount = op.Amount,
                ExpectedCloseDate = op.ExpectedCloseDate,
                ClosedAt = op.ClosedAt,
                Notes = op.Notes,
                CreatedAt = op.CreatedAt,
                IsActive = op.IsActive
            }).ToListAsync();

            return Ok(opportunities);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OpportunityResponseDto>> GetOpportunityById(int id)
        {
            var opportunity = await _context.Opportunities.Where(op => op.OpportunityId == id)
                .Select(op => new OpportunityResponseDto
                {
                    OpportunityId = op.OpportunityId,
                    Title = op.Title,
                    CompanyId = op.CompanyId,
                    CompanyName = op.Company.CompanyName,
                    ContactId = op.ContactId,
                    ContactName = op.Contact != null ? op.Contact.FullName : null,
                    OwnerId = op.OwnerId,
                    OwnerName = op.Owner.FullName,
                    StageId = op.StageId,
                    StageName = op.Stage.Name,
                    Amount = op.Amount,
                    ExpectedCloseDate = op.ExpectedCloseDate,
                    ClosedAt = op.ClosedAt,
                    Notes = op.Notes,
                    CreatedAt = op.CreatedAt,
                    IsActive = op.IsActive
                }).FirstOrDefaultAsync();

            if (opportunity == null)
            {
                return NotFound();
            }

            return Ok(opportunity);
        }

        [HttpPost]
        public async Task<ActionResult<OpportunityResponseDto>> AddOpportunity(OpportunityCreateDto opportunityDto)
        {
            var companyExists = await _context.Companies
        .AnyAsync(c => c.CompanyId == opportunityDto.CompanyId && c.IsActive);

            if (!companyExists)
            {
                return BadRequest("Empresa não encontrada ou inativa.");
            }

            var ownerExists = await _context.Users
                .AnyAsync(u => u.UserId == opportunityDto.OwnerId && u.IsActive);

            if (!ownerExists)
            {
                return BadRequest("Utilizador não encontrado ou inativo.");
            }

            //Apenas se o contacto vier preenchido, pois é nulo:
            if (opportunityDto.ContactId != null)
            {
                //verifica se contacto existe e está ativo e se pertence á mesma empresa.
                var contactExists = await _context.Contacts
                    .AnyAsync(c => c.ContactId == opportunityDto.ContactId &&
                    c.CompanyId == opportunityDto.CompanyId && c.IsActive);

                if (!contactExists)
                {
                    return BadRequest("Contacto inválido ou não pertence à empresa.");
                }
            }

            var opportunity = new Opportunity
            {
                Title = opportunityDto.Title,
                CompanyId = opportunityDto.CompanyId,
                ContactId = opportunityDto.ContactId,
                OwnerId = opportunityDto.OwnerId,
                Amount = opportunityDto.Amount,
                ExpectedCloseDate = opportunityDto.ExpectedCloseDate,
                Notes = opportunityDto.Notes,
                StageId = 1,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            _context.Opportunities.Add(opportunity);
            await _context.SaveChangesAsync();

            var response = await _context.Opportunities
                .Where(op => op.OpportunityId == opportunity.OpportunityId)
                .Select(op => new OpportunityResponseDto
                {
                    OpportunityId = op.OpportunityId,
                    Title = op.Title,
                    CompanyId = op.CompanyId,
                    CompanyName = op.Company.CompanyName,
                    ContactId = op.ContactId,
                    ContactName = op.Contact != null ? op.Contact.FullName : null,
                    OwnerId = op.OwnerId,
                    OwnerName = op.Owner.FullName,
                    StageId = op.StageId,
                    StageName = op.Stage.Name,
                    Amount = op.Amount,
                    ExpectedCloseDate = op.ExpectedCloseDate,
                    ClosedAt = op.ClosedAt,
                    Notes = op.Notes,
                    CreatedAt = op.CreatedAt,
                    IsActive = op.IsActive
                }).FirstAsync();

            return Ok(response);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<OpportunityResponseDto>> UpdateOpportunity (int id, OpportunityUpdateDto opportunityDto)
        {
            var opportunity = await _context.Opportunities.FindAsync(id);
            if(opportunity == null)
            {
                return NotFound();
            }

            var ownerExists = await _context.Users
                .AnyAsync(u => u.UserId == opportunityDto.OwnerId && u.IsActive);

            if (!ownerExists)
            {
                return BadRequest("Utilizador não encontrado ou inativo.");
            }

            //Apenas se o contacto vier preenchido, pois é nulo:
            if (opportunityDto.ContactId != null)
            {
                //verifica se contacto existe e está ativo e se pertence á mesma empresa.
                var contactExists = await _context.Contacts
                    .AnyAsync(c => c.ContactId == opportunityDto.ContactId &&
                    c.CompanyId == opportunity.CompanyId && c.IsActive);

                if (!contactExists)
                {
                    return BadRequest("Contacto inválido ou não pertence à empresa.");
                }
            }

            opportunity.Title = opportunityDto.Title;
            opportunity.ContactId = opportunityDto.ContactId;
            opportunity.OwnerId = opportunityDto.OwnerId;
            opportunity.Amount = opportunityDto.Amount;
            opportunity.ExpectedCloseDate = opportunityDto.ExpectedCloseDate;
            opportunity.Notes = opportunityDto.Notes;
            opportunity.IsActive = opportunityDto.IsActive;

            await _context.SaveChangesAsync();
            var response = await _context.Opportunities
            .Where(op => op.OpportunityId == id)
            .Select(op => new OpportunityResponseDto
            {
                OpportunityId = op.OpportunityId,
                Title = op.Title,
                CompanyId = op.CompanyId,
                CompanyName = op.Company.CompanyName,
                ContactId = op.ContactId,
                ContactName = op.Contact != null ? op.Contact.FullName : null,
                OwnerId = op.OwnerId,
                OwnerName = op.Owner.FullName,
                StageId = op.StageId,
                StageName = op.Stage.Name,
                Amount = op.Amount,
                ExpectedCloseDate = op.ExpectedCloseDate,
                ClosedAt = op.ClosedAt,
                Notes = op.Notes,
                CreatedAt = op.CreatedAt,
                IsActive = op.IsActive
            }).FirstAsync();

            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteOpportunity(int id)
        {
            var opportunity = await _context.Opportunities.FindAsync(id);
            if (opportunity == null)
            {
                return NotFound();
            }
            opportunity.IsActive = false;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPut("{id}/stage")]
        public async Task<ActionResult<OpportunityResponseDto>> ChangeStage(int id, OpportunityStageDto stageDto)
        {
            var opportunity = await _context.Opportunities.FindAsync(id);
            if (opportunity == null)
            {
                return NotFound();
            }

            var stage = await _context.Stages.FindAsync(stageDto.StageId);
            if (stage == null)
            {
                return BadRequest("Estado não encontrado.");
            }

            opportunity.StageId = stage.StageId;

            if (stage.Name == "Ganho" || stage.Name == "Perdido")
            {
                opportunity.ClosedAt = DateTime.UtcNow;
            }
            else
            {
                opportunity.ClosedAt = null;
            }

            await _context.SaveChangesAsync();

            var response = await _context.Opportunities
                .Where(op => op.OpportunityId == id)
                .Select(op => new OpportunityResponseDto
                {
                    OpportunityId = op.OpportunityId,
                    Title = op.Title,
                    CompanyId = op.CompanyId,
                    CompanyName = op.Company.CompanyName,
                    ContactId = op.ContactId,
                    ContactName = op.Contact != null ? op.Contact.FullName : null,
                    OwnerId = op.OwnerId,
                    OwnerName = op.Owner.FullName,
                    StageId = op.StageId,
                    StageName = op.Stage.Name,
                    Amount = op.Amount,
                    ExpectedCloseDate = op.ExpectedCloseDate,
                    ClosedAt = op.ClosedAt,
                    Notes = op.Notes,
                    CreatedAt = op.CreatedAt,
                    IsActive = op.IsActive
                }).FirstAsync();

            return Ok(response);
        }

    }
}
