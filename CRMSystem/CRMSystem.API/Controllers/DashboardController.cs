using CRMSystem.Api.Data;
using CRMSystem.Api.DTOs.Dashboard;
using CRMSystem.Api.DTOs.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using CRMSystem.Api.Constants;

namespace CRMSystem.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        private readonly AppDbContext _context;
        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("KPIs")]
        public async Task<ActionResult<KpiDto>> GetKPIs()
        {
            var currentUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var isGestor = User.IsInRole("Gestor");

            // Oportunidades ativas, o comercial só vê as suas
            var opportunities = _context.Opportunities.Where(o => o.IsActive && o.Company.IsActive == true);
            //Comercial
            if (!isGestor)
            {
                opportunities = opportunities.Where(o => o.OwnerId == currentUserId);
            }

            // Tarefas, o comercial só vê as suas
            var tasks = _context.Tasks.AsQueryable();
            //Comercial
            if (!isGestor)
            {
                tasks = tasks.Where(t => t.AssignedToId == currentUserId);
            }

            var openAmount = await opportunities
                .Where(o => o.StageId != StageIds.Won && o.StageId != StageIds.Lost)
                .SumAsync(o => o.Amount);

            var wonAmount = await opportunities
                .Where(o => o.StageId == StageIds.Won)
                .SumAsync(o => o.Amount);

            var qtdWon = await opportunities.Where(o => o.StageId == StageIds.Won).CountAsync();
            var qtdLost = await opportunities.Where(o => o.StageId == StageIds.Lost).CountAsync();

            decimal conversionRate = 0;
            if (qtdWon + qtdLost != 0)
            {
                conversionRate = Math.Round((decimal)qtdWon / (qtdWon + qtdLost) * 100, 2);
            }

            var overdueTasks = await tasks
                .Where(t => !t.IsCompleted && t.DueDate < DateTime.UtcNow)
                .CountAsync();

            return Ok(new KpiDto
            {
                OpenAmount = openAmount,
                WonAmount = wonAmount,
                ConversionRate = conversionRate,
                OverdueTasks = overdueTasks
            });
        }

        [HttpGet("Pipeline")]
        public async Task<ActionResult<List<StageSummaryDto>>> GetPipeline()
        {
            var currentUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var isGestor = User.IsInRole("Gestor");

            // Oportunidades ativas, o comercial só vê as suas
            var opportunities = _context.Opportunities.Where(o => o.IsActive && o.Company.IsActive == true);
            if (!isGestor)
            {
                opportunities = opportunities.Where(o => o.OwnerId == currentUserId);
            }

            var pipeline = await opportunities
                .GroupBy(o => new { o.Stage.Name, o.Stage.Position }) // agrupa por fase (nome e posição)
                .OrderBy(g => g.Key.Position) //ordena pela posição do funil
                .Select(g => new StageSummaryDto //uma linha por grupo
                {
                    StageName = g.Key.Name,
                    Count = g.Count(),
                    TotalAmount = g.Sum(o => o.Amount)
                })
                .ToListAsync();

            return Ok(pipeline);
        }

        [HttpGet("ClosingSoon")]
        public async Task<ActionResult<List<ClosingSoonDto>>> GetClosingSoon()
        {
            var currentUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var isGestor = User.IsInRole("Gestor");

            // Oportunidades ativas, o comercial só vê as suas
            var opportunities = _context.Opportunities.Where(o => o.IsActive && o.Company.IsActive == true);
            if (!isGestor)
            {
                opportunities = opportunities.Where(o => o.OwnerId == currentUserId);
            }

            var closingSoon = await opportunities.Where(op => op.StageId != StageIds.Won && op.StageId != StageIds.Lost && op.ExpectedCloseDate != null)
                .OrderBy(op => op.ExpectedCloseDate).Take(5).Select(op => new ClosingSoonDto
                {
                    OpportunityId = op.OpportunityId,
                    Title = op.Title,
                    CompanyName = op.Company.CompanyName,
                    StageName = op.Stage.Name,
                    Amount = op.Amount,
                    ExpectedCloseDate = op.ExpectedCloseDate

                }).ToListAsync();

            return Ok(closingSoon);
        }

        [HttpGet ("MyTasks")]
        public async Task<ActionResult<List<TaskResponseDto>>> GetMyTasks()
        {
            var currentUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var myTasks = await _context.Tasks.Where(t => t.AssignedToId == currentUserId && !t.IsCompleted)
                .OrderBy(t => t.DueDate).Select(t => new TaskResponseDto
                {
                    TaskItemId = t.TaskItemId,
                    Title = t.Title,
                    Description = t.Description,
                    DueDate = t.DueDate,
                    AssignedToId = t.AssignedToId,
                    AssignedToName = t.AssignedTo.FullName,
                    CompanyId = t.CompanyId,
                    CompanyName = t.Company != null ? t.Company.CompanyName : null,
                    OpportunityId = t.OpportunityId,
                    OpportunityTitle = t.Opportunity != null ? t.Opportunity.Title : null,
                    IsCompleted = t.IsCompleted,
                    CompletedAt = t.CompletedAt,
                    CreatedAt = t.CreatedAt
                }).ToListAsync();

            return Ok(myTasks);
        }

        [HttpGet("RecentActivity")]
        public async Task<ActionResult<List<RecentInteractionDto>>> GetRecentActivity()
        {
            var currentUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var isGestor = User.IsInRole("Gestor");

            var interactions = _context.Interactions.Where(i => i.Company.IsActive); //Todas as interações de empresas ativas
            //Comercial
            if (!isGestor)
            {
                interactions = interactions.Where(i => i.UserId == currentUserId);
            }

            var recentInteractions = await interactions
                .OrderByDescending(i => i.OccurredAt)
                .Take(5)
                .Select(i => new RecentInteractionDto
                {
                    InteractionId = i.InteractionId,
                    CompanyName = i.Company.CompanyName,
                    InteractionTypeName = i.InteractionType.Name,
                    UserName = i.User.FullName,
                    OccurredAt = i.OccurredAt,
                    Summary = i.Summary
                })
                .ToListAsync();

            return Ok(recentInteractions);
        }

        [Authorize(Roles = "Gestor")]
        [HttpGet("ByUser")]
        public async Task <ActionResult<List<UserPerformanceDto>>> GetUsersPerformance()
        {
            var users = await _context.Users
                .Where(u => u.IsActive)
                .Select(u => new UserPerformanceDto
                {
                    UserId = u.UserId,
                    UserName = u.FullName,
                    OpenOpportunities = _context.Opportunities.Count(o => o.OwnerId == u.UserId && o.IsActive && o.StageId != StageIds.Won && o.StageId != StageIds.Lost && o.Company.IsActive),
                    WonOpportunities = _context.Opportunities.Count(o => o.OwnerId == u.UserId && o.IsActive && o.StageId == StageIds.Won && o.Company.IsActive),
                    WonAmount = _context.Opportunities.Where(o => o.OwnerId == u.UserId && o.IsActive && o.StageId == StageIds.Won && o.Company.IsActive).Sum(o => o.Amount)
                })
                .OrderByDescending(x => x.WonAmount) //Orderna por melhor vendedor
                .ToListAsync();

            return Ok(users);
        }
    }
}

