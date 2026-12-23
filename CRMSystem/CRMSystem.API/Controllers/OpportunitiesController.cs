using CRMSystem.Api.Constants;
using CRMSystem.Api.Data;
using CRMSystem.Api.DTOs.Opportunities;
using CRMSystem.Api.DTOs.StageHistory;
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
    public class OpportunitiesController : ControllerBase
    {
        private readonly AppDbContext _context;
        public OpportunitiesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<OpportunityResponseDto>>> GetAllOpportunities(bool includeInactive = false)
        {
            // Só o Gestor pode ver as inativas
            if (includeInactive && !User.IsInRole("Gestor"))
            {
                return Forbid();
            }

            var query = _context.Opportunities.AsQueryable();

            if (!includeInactive)
            {
                query = query.Where(op => op.IsActive && op.Company.IsActive);
            }

            var opportunities = await query.Select(op => new OpportunityResponseDto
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
                IsActive = op.IsActive,
                CompanyIsActive = op.Company.IsActive,
                LossReasonId = op.LossReasonId,
                LossReasonName = op.LossReason != null ? op.LossReason.Name : null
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
                    IsActive = op.IsActive,
                    CompanyIsActive = op.Company.IsActive,
                    LossReasonId = op.LossReasonId,
                    LossReasonName = op.LossReason != null ? op.LossReason.Name : null
                }).FirstOrDefaultAsync();

            if (opportunity == null)
            {
                return NotFound();
            }

            if ((!opportunity.IsActive || !opportunity.CompanyIsActive) && !User.IsInRole("Gestor"))
            {
                return Forbid();
            }

            return Ok(opportunity);
        }

        [HttpGet("{id}/history")]
        public async Task<ActionResult<List<StageHistoryResponseDto>>> GetOpportunityHistory(int id)
        {
            var opportunity = await _context.Opportunities.Include(op => op.Company).FirstOrDefaultAsync(op => op.OpportunityId == id);

            if (opportunity == null)
            {
                return NotFound();
            }
            if ((!opportunity.IsActive || !opportunity.Company.IsActive) && !User.IsInRole("Gestor"))
            {
                return Forbid();
            }

            var history = await _context.StageHistories.Where(sh => sh.OpportunityId == opportunity.OpportunityId).
                OrderByDescending(sh => sh.ChangedAt).Select(sh => new StageHistoryResponseDto
                {
                    StageHistoryId = sh.StageHistoryId,
                    FromStageId = sh.FromStageId,
                    FromStageName = sh.FromStage.Name,
                    ToStageId = sh.ToStageId,
                    ToStageName = sh.ToStage.Name,
                    ChangedByUserId = sh.ChangedByUserId,
                    ChangedByUserName = sh.ChangedByUser.FullName,
                    ChangedAt = sh.ChangedAt,
                    LossReasonId = sh.LossReasonId,
                    LossReasonName = sh.LossReason != null ? sh.LossReason.Name : null
                }).ToListAsync();

            return Ok(history);

        }

        [HttpPost]
        public async Task<ActionResult<OpportunityResponseDto>> AddOpportunity(OpportunityCreateDto opportunityDto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            // Se não vier dono, o criador fica dono. Se vier outro, só um Gestor pode.
            var ownerId = opportunityDto.OwnerId ?? userId;

            if (ownerId != userId && !User.IsInRole("Gestor"))
            {
                return Forbid();
            }

            var company = await _context.Companies
            .FirstOrDefaultAsync(c => c.CompanyId == opportunityDto.CompanyId && c.IsActive);

            if (company == null)
            {
                return BadRequest("Empresa não encontrada ou inativa.");
            }

            // Só o responsável pela empresa ou um Gestor cria oportunidades nela
            if (company.OwnerId != userId && !User.IsInRole("Gestor"))
            {
                return Forbid();
            }

            var ownerExists = await _context.Users
                .AnyAsync(u => u.UserId == ownerId && u.IsActive);

            if (!ownerExists)
            {
                return BadRequest("Utilizador não encontrado ou inativo.");
            }

            if (opportunityDto.ContactId != null)
            {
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
                OwnerId = ownerId,
                Amount = opportunityDto.Amount,
                ExpectedCloseDate = opportunityDto.ExpectedCloseDate,
                Notes = opportunityDto.Notes,
                StageId = StageIds.New,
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
                    IsActive = op.IsActive,
                    CompanyIsActive = op.Company.IsActive,
                    LossReasonId = op.LossReasonId,
                    LossReasonName = op.LossReason != null ? op.LossReason.Name : null
                }).FirstAsync();

            return Ok(response);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<OpportunityResponseDto>> UpdateOpportunity(int id, OpportunityUpdateDto opportunityDto)
        {
            var opportunity = await _context.Opportunities.Include(oppo => oppo.Company).FirstOrDefaultAsync(oppo => oppo.OpportunityId == id);
            if (opportunity == null)
            {
                return NotFound();
            }

            // Só o dono ou um Gestor edita
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (opportunity.OwnerId != userId && !User.IsInRole("Gestor"))
            {
                return Forbid();
            }

            if ((!opportunity.IsActive || !opportunity.Company.IsActive) && !User.IsInRole("Gestor"))
            {
                return Forbid();
            }

            // Ativar/desativar é só do Gestor
            if (opportunityDto.IsActive != opportunity.IsActive && !User.IsInRole("Gestor"))
            {
                return Forbid();
            }

            if (opportunityDto.ContactId != null)
            {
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
                    IsActive = op.IsActive,
                    CompanyIsActive = op.Company.IsActive,
                    LossReasonId = op.LossReasonId,
                    LossReasonName = op.LossReason != null ? op.LossReason.Name : null
                }).FirstAsync();

            return Ok(response);
        }

        // Só o Gestor muda o dono de uma oportunidade
        [Authorize(Roles = "Gestor")]
        [HttpPut("{id}/owner")]
        public async Task<ActionResult> ChangeOwner(int id, OpportunityOwnerDto ownerDto)
        {
            var opportunity = await _context.Opportunities.FindAsync(id);
            if (opportunity == null)
            {
                return NotFound();
            }

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            // Se o dono não mudar, não há nada a fazer nem a registar
            if (opportunity.OwnerId == ownerDto.NewOwnerId)
            {
                return NoContent();
            }

            var newOwnerName = await _context.Users
                .Where(u => u.UserId == ownerDto.NewOwnerId && u.IsActive)
                .Select(u => u.FullName)
                .FirstOrDefaultAsync();

            if (newOwnerName == null)
            {
                return BadRequest("Utilizador não encontrado ou inativo.");
            }

            var oldOwnerName = await _context.Users
                .Where(u => u.UserId == opportunity.OwnerId)
                .Select(u => u.FullName)
                .FirstAsync();

            opportunity.OwnerId = ownerDto.NewOwnerId;

            _context.Interactions.Add(new Interaction
            {
                CompanyId = opportunity.CompanyId,
                OpportunityId = opportunity.OpportunityId,
                UserId = userId,
                InteractionTypeId = InteractionTypeIds.OwnerChange,
                OccurredAt = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow,
                Summary = $"Oportunidade \"{opportunity.Title}\" passou de {oldOwnerName} para {newOwnerName}.",
                IsSystem = true
            });

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // Só o Gestor desativa
        [Authorize(Roles = "Gestor")]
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
            var opportunity = await _context.Opportunities.Include(oppo => oppo.Company).FirstOrDefaultAsync(oppo => oppo.OpportunityId == id);
            if (opportunity == null)
            {
                return NotFound();
            }

            // Só o dono ou um Gestor muda a etapa
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (opportunity.OwnerId != userId && !User.IsInRole("Gestor"))
            {
                return Forbid();
            }

            if ((!opportunity.IsActive || !opportunity.Company.IsActive) && !User.IsInRole("Gestor"))
            {
                return Forbid();
            }

            var stage = await _context.Stages.FindAsync(stageDto.StageId);
            if (stage == null)
            {
                return BadRequest("Estado não encontrado.");
            }

            if ((opportunity.StageId == StageIds.Won || opportunity.StageId == StageIds.Lost) && !User.IsInRole("Gestor"))
            {
                return Forbid();
            }

            if (stage.StageId == StageIds.Lost)
            {
                if (stageDto.LossReasonId == null)
                {
                    return BadRequest("Indique o motivo da perda.");
                }

                var reasonValid = await _context.LossReasons
                    .AnyAsync(r => r.LossReasonId == stageDto.LossReasonId && r.IsActive);

                if (!reasonValid)
                {
                    return BadRequest("Motivo de perda inválido ou inativo.");
                }
            }

            var oldStageId = opportunity.StageId;

            opportunity.StageId = stage.StageId;

            if (opportunity.StageId != oldStageId)
            {
                // Nome da fase antiga
                var oldStageName = await _context.Stages
                    .Where(s => s.StageId == oldStageId)
                    .Select(s => s.Name)
                    .FirstAsync();

                // lossReasonName, só se passou para Perdido
                string? lossReasonName = null;
                if (stage.StageId == StageIds.Lost)
                {
                    lossReasonName = await _context.LossReasons
                        .Where(r => r.LossReasonId == stageDto.LossReasonId)
                        .Select(r => r.Name)
                        .FirstAsync();
                }

                var summary = $"Oportunidade \"{opportunity.Title}\" passou de {oldStageName} para {stage.Name}";
                if (lossReasonName != null)
                {
                    summary += $" (motivo: {lossReasonName})";
                }
                summary += ".";

                _context.StageHistories.Add(new StageHistory
                {
                    OpportunityId = opportunity.OpportunityId,
                    FromStageId = oldStageId,
                    ToStageId = opportunity.StageId,
                    ChangedByUserId = userId,
                    ChangedAt = DateTime.UtcNow,
                    LossReasonId = stage.StageId == StageIds.Lost ? stageDto.LossReasonId : null
                });

                _context.Interactions.Add(new Interaction
                {
                    CompanyId = opportunity.CompanyId,
                    OpportunityId = opportunity.OpportunityId,
                    UserId = userId,
                    InteractionTypeId = InteractionTypeIds.StageChange,
                    OccurredAt = DateTime.UtcNow,
                    CreatedAt = DateTime.UtcNow,
                    Summary = summary,
                    IsSystem = true
                });
            }

            if (stage.StageId == StageIds.Won || stage.StageId == StageIds.Lost)
            {
                opportunity.ClosedAt = DateTime.UtcNow;
            }
            else
            {
                opportunity.ClosedAt = null;
            }

            // Só as perdidas têm motivo; ao mudar para outra fase, limpa
            opportunity.LossReasonId = stage.StageId == StageIds.Lost ? stageDto.LossReasonId : null;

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
                    IsActive = op.IsActive,
                    CompanyIsActive = op.Company.IsActive,
                    LossReasonId = op.LossReasonId,
                    LossReasonName = op.LossReason != null ? op.LossReason.Name : null
                }).FirstAsync();

            return Ok(response);
        }
    }
}