using CRMSystem.Api.Data;
using CRMSystem.Api.DTOs.Tasks;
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
    public class TasksController : ControllerBase
    {
        private readonly AppDbContext _context;
        public TasksController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<TaskResponseDto>>> GetAllTasks()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var query = _context.Tasks.AsQueryable(); //query ainda busca todas as tarefas

            // Só o Gestor vê as tarefas de todos
            if (!User.IsInRole("Gestor"))
            {
                query = query.Where(t => t.AssignedToId == userId); //filtra a query
            }

            var tasks = await query.Select(t => new TaskResponseDto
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

            return Ok(tasks);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TaskResponseDto>> GetTaskById(int id)
        {
            var task = await _context.Tasks.Where(t => t.TaskItemId == id)
                .Select(t => new TaskResponseDto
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
                }).FirstOrDefaultAsync();

            if (task == null)
            {
                return NotFound();
            }

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (task.AssignedToId != userId && !User.IsInRole("Gestor"))
            {
                return Forbid();
            }

            return Ok(task);
        }

        [HttpPost]
        public async Task<ActionResult<TaskResponseDto>> AddTask(TaskCreateDto taskDto)
        {
            // Só um Gestor atribui tarefas a outros utilizadores
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (taskDto.AssignedToId != userId && !User.IsInRole("Gestor"))
            {
                return Forbid();
            }

            var assignementValid = await _context.Users
                .AnyAsync(u => u.UserId == taskDto.AssignedToId && u.IsActive);

            if (!assignementValid)
            {
                return BadRequest("Responsável não encontrado ou inativo.");
            }

            if (taskDto.CompanyId != null)
            {
                var company = await _context.Companies
                    .FirstOrDefaultAsync(c => c.CompanyId == taskDto.CompanyId && c.IsActive);

                if (company == null)
                {
                    return BadRequest("Empresa não encontrada ou inativa.");
                }
                if (company.OwnerId != userId && !User.IsInRole("Gestor"))
                {
                    return Forbid();
                }
            }

            if (taskDto.OpportunityId != null)
            {
                var opportunity = await _context.Opportunities.Include(op => op.Company)
                    .FirstOrDefaultAsync(op => op.OpportunityId == taskDto.OpportunityId && op.IsActive);

                if (opportunity == null)
                {
                    return BadRequest("Oportunidade não encontrada ou inativa.");
                }
                if (opportunity.Company.OwnerId != userId && !User.IsInRole("Gestor"))
                {
                    return Forbid();
                }
            }

            if (taskDto.CompanyId != null && taskDto.OpportunityId != null)
            {
                var belongsToCompany = await _context.Opportunities
                    .AnyAsync(op => op.OpportunityId == taskDto.OpportunityId
                                 && op.CompanyId == taskDto.CompanyId);

                if (!belongsToCompany)
                {
                    return BadRequest("A oportunidade não pertence à empresa.");
                }
            }

            var task = new TaskItem
            {
                Title = taskDto.Title,
                Description = taskDto.Description,
                DueDate = taskDto.DueDate,
                AssignedToId = taskDto.AssignedToId,
                CompanyId = taskDto.CompanyId,
                OpportunityId = taskDto.OpportunityId,
                IsCompleted = false,
                CreatedAt = DateTime.UtcNow
            };

            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();

            var response = await _context.Tasks
                .Where(t => t.TaskItemId == task.TaskItemId)
                .Select(t => new TaskResponseDto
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
                }).FirstAsync();

            return Ok(response);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<TaskResponseDto>> UpdateTask(int id, TaskUpdateDto taskDto)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null)   
            {
                return NotFound();
            }

            // Só o responsável ou um Gestor edita
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (task.AssignedToId != userId && !User.IsInRole("Gestor"))
            {
                return Forbid();
            }

            // Só um Gestor muda o responsável da tarefa
            if (taskDto.AssignedToId != task.AssignedToId && !User.IsInRole("Gestor"))
            {
                return Forbid();
            }

            var assignementValid = await _context.Users
                .AnyAsync(u => u.UserId == taskDto.AssignedToId && u.IsActive);

            if (!assignementValid)
            {
                return BadRequest("Responsável não encontrado ou inativo.");
            }

            if (taskDto.CompanyId != null)
            {
                var company = await _context.Companies
                    .FirstOrDefaultAsync(c => c.CompanyId == taskDto.CompanyId && c.IsActive);

                if (company == null)
                {
                    return BadRequest("Empresa não encontrada ou inativa.");
                }
                if(taskDto.CompanyId != task.CompanyId && company.OwnerId != userId && !User.IsInRole("Gestor"))
                {
                    return Forbid();
                }
            }

            if (taskDto.OpportunityId != null)
            {
                var opportunity = await _context.Opportunities.Include(op => op.Company)
                    .FirstOrDefaultAsync(op => op.OpportunityId == taskDto.OpportunityId && op.IsActive);

                if (opportunity == null)
                {
                    return BadRequest("Oportunidade não encontrada ou inativa.");
                }
                if (taskDto.OpportunityId != task.OpportunityId && opportunity.Company.OwnerId != userId && !User.IsInRole("Gestor"))
                {
                    return Forbid();
                }
            }

            if (taskDto.CompanyId != null && taskDto.OpportunityId != null)
            {
                var belongsToCompany = await _context.Opportunities
                    .AnyAsync(op => op.OpportunityId == taskDto.OpportunityId
                                 && op.CompanyId == taskDto.CompanyId);

                if (!belongsToCompany)
                {
                    return BadRequest("A oportunidade não pertence à empresa.");
                }
            }

            task.Title = taskDto.Title;
            task.Description = taskDto.Description;
            task.DueDate = taskDto.DueDate;
            task.AssignedToId = taskDto.AssignedToId;
            task.CompanyId = taskDto.CompanyId;
            task.OpportunityId = taskDto.OpportunityId;

            await _context.SaveChangesAsync();

            var response = await _context.Tasks
                .Where(t => t.TaskItemId == id)
                .Select(t => new TaskResponseDto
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
                }).FirstAsync();

            return Ok(response);
        }

        [HttpPut("{id}/complete")]
        public async Task<ActionResult<TaskResponseDto>> CompleteTask(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null)
            {
                return NotFound();
            }

            // Só o responsável ou um Gestor conclui
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (task.AssignedToId != userId && !User.IsInRole("Gestor"))
            {
                return Forbid();
            }

            if (task.IsCompleted)
            {
                return BadRequest("Tarefa já concluída.");
            }

            task.IsCompleted = true;
            task.CompletedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var response = await _context.Tasks
                .Where(t => t.TaskItemId == id)
                .Select(t => new TaskResponseDto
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
                }).FirstAsync();

            return Ok(response);
        }

        // Só o Gestor apaga
        [Authorize(Roles = "Gestor")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteTask(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null)
            {
                return NotFound();
            }

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
