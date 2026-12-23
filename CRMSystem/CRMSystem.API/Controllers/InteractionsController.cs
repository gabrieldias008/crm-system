using CRMSystem.Api.Data;
using CRMSystem.Api.DTOs.Interactions;
using CRMSystem.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CRMSystem.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class InteractionsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public InteractionsController(AppDbContext context)
        {
            _context = context;
        }

        // GET /api/Interactions?companyId=1&opportunityId=2 (filtros opcionais)
        [HttpGet]
        public async Task<ActionResult<List<InteractionResponseDto>>> GetAllInteractions(int? companyId, int? opportunityId, bool includeInactive = false)
        {
            if(includeInactive && !User.IsInRole("Gestor"))
            {
                return Forbid();
            }

            var query = _context.Interactions.AsQueryable();

            if(!includeInactive)
            {
                query = query.Where(i => i.Company.IsActive == true);
            }

            if (companyId != null)
            {
                query = query.Where(i => i.CompanyId == companyId);
            }

            if (opportunityId != null)
            {
                query = query.Where(i => i.OpportunityId == opportunityId);
            }

            var interactions = await query
                .OrderByDescending(i => i.OccurredAt)
                .Select(i => new InteractionResponseDto
                {
                    InteractionId = i.InteractionId,
                    CompanyId = i.CompanyId,
                    CompanyName = i.Company.CompanyName,
                    ContactId = i.ContactId,
                    ContactName = i.Contact != null ? i.Contact.FullName : null,
                    OpportunityId = i.OpportunityId,
                    OpportunityTitle = i.Opportunity != null ? i.Opportunity.Title : null,
                    UserId = i.UserId,
                    UserName = i.User.FullName,
                    InteractionTypeId = i.InteractionTypeId,
                    InteractionTypeName = i.InteractionType.Name,
                    OccurredAt = i.OccurredAt,
                    Summary = i.Summary,
                    CreatedAt = i.CreatedAt,
                    CompanyIsActive = i.Company.IsActive,
                    IsSystem = i.IsSystem
                }).ToListAsync();

            return Ok(interactions);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<InteractionResponseDto>> GetInteractionById(int id)
        {
            var interaction = await _context.Interactions
                .Where(i => i.InteractionId == id)
                .Select(i => new InteractionResponseDto
                {
                    InteractionId = i.InteractionId,
                    CompanyId = i.CompanyId,
                    CompanyName = i.Company.CompanyName,
                    ContactId = i.ContactId,
                    ContactName = i.Contact != null ? i.Contact.FullName : null,
                    OpportunityId = i.OpportunityId,
                    OpportunityTitle = i.Opportunity != null ? i.Opportunity.Title : null,
                    UserId = i.UserId,
                    UserName = i.User.FullName,
                    InteractionTypeId = i.InteractionTypeId,
                    InteractionTypeName = i.InteractionType.Name,
                    OccurredAt = i.OccurredAt,
                    Summary = i.Summary,
                    CreatedAt = i.CreatedAt,
                    CompanyIsActive = i.Company.IsActive,
                    IsSystem = i.IsSystem
                }).FirstOrDefaultAsync();

            if (interaction == null)
            {
                return NotFound();
            }

            if(!interaction.CompanyIsActive && !User.IsInRole("Gestor"))
            {
                return Forbid();
            }

            return Ok(interaction);
        }

        [HttpPost]
        public async Task<ActionResult<InteractionResponseDto>> AddInteraction(InteractionCreateDto interactionDto)
        {

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var company = await _context.Companies.FirstOrDefaultAsync(c => c.CompanyId == interactionDto.CompanyId && c.IsActive);

            if(company == null)
            {
                return BadRequest("Empresa não encontrada ou inativa");
            }

            if(company.OwnerId != userId && !User.IsInRole("Gestor"))
            {
                return Forbid();
            }

            var userExists = await _context.Users
                .AnyAsync(u => u.UserId == userId && u.IsActive);

            if (!userExists)
            {
                return BadRequest("Utilizador não encontrado ou inativo.");
            }

            var typeExists = await _context.InteractionTypes
                .AnyAsync(t => t.InteractionTypeId == interactionDto.InteractionTypeId);

            if (!typeExists)
            {
                return BadRequest("Tipo de interação não encontrado.");
            }

            // Só se o contacto vier preenchido: existe, ativo e da mesma empresa
            if (interactionDto.ContactId != null)
            {
                var contactValid = await _context.Contacts
                    .AnyAsync(c => c.ContactId == interactionDto.ContactId
                                && c.CompanyId == interactionDto.CompanyId
                                && c.IsActive);

                if (!contactValid)
                {
                    return BadRequest("Contacto inválido ou não pertence à empresa.");
                }
            }

            // Só se a oportunidade vier preenchida: existe, ativa e da mesma empresa
            if (interactionDto.OpportunityId != null)
            {
                var opportunityValid = await _context.Opportunities
                    .AnyAsync(op => op.OpportunityId == interactionDto.OpportunityId
                                 && op.CompanyId == interactionDto.CompanyId
                                 && op.IsActive);

                if (!opportunityValid)
                {
                    return BadRequest("Oportunidade inválida ou não pertence à empresa.");
                }
            }

            var interaction = new Interaction
            {
                CompanyId = interactionDto.CompanyId,
                ContactId = interactionDto.ContactId,
                OpportunityId = interactionDto.OpportunityId,
                UserId = userId,
                InteractionTypeId = interactionDto.InteractionTypeId,
                OccurredAt = interactionDto.OccurredAt,
                Summary = interactionDto.Summary,
                CreatedAt = DateTime.UtcNow
            };

            _context.Interactions.Add(interaction);
            await _context.SaveChangesAsync();

            var response = await _context.Interactions
                .Where(i => i.InteractionId == interaction.InteractionId)
                .Select(i => new InteractionResponseDto
                {
                    InteractionId = i.InteractionId,
                    CompanyId = i.CompanyId,
                    CompanyName = i.Company.CompanyName,
                    ContactId = i.ContactId,
                    ContactName = i.Contact != null ? i.Contact.FullName : null,
                    OpportunityId = i.OpportunityId,
                    OpportunityTitle = i.Opportunity != null ? i.Opportunity.Title : null,
                    UserId = i.UserId,
                    UserName = i.User.FullName,
                    InteractionTypeId = i.InteractionTypeId,
                    InteractionTypeName = i.InteractionType.Name,
                    OccurredAt = i.OccurredAt,
                    Summary = i.Summary,
                    CreatedAt = i.CreatedAt,
                    CompanyIsActive = i.Company.IsActive,
                    IsSystem = i.IsSystem
                }).FirstAsync();

            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteInteraction(int id)
        {
            var interaction = await _context.Interactions.FindAsync(id);
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (interaction == null)
            {
                return NotFound();
            }

            if(interaction.UserId != userId && !User.IsInRole("Gestor"))
            {
                return Forbid();
            }

            if(interaction.IsSystem == true)
            {
                return BadRequest("As interações do sistema não podem ser apagadas.");
            }

            _context.Interactions.Remove(interaction);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}