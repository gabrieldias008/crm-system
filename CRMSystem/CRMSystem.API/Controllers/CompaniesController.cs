using CRMSystem.Api.Constants;
using CRMSystem.Api.Data;
using CRMSystem.Api.DTOs.Companies;
using CRMSystem.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CRMSystem.Api.Controllers
{
    [Authorize] //só deixa usar os métodos quem tiver um token válido
    [ApiController]
    [Route("api/[controller]")]
    public class CompaniesController : ControllerBase
    {
        private readonly AppDbContext _context;
        public CompaniesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<CompanyResponseDto>>> GetAllCompanies(bool includeInactive = false)
        {
            // Só o Gestor pode ver as inativas
            if (includeInactive && !User.IsInRole("Gestor"))
            {
                return Forbid();
            }

            var query = _context.Companies.AsQueryable();

            if (!includeInactive)
            {
                query = query.Where(c => c.IsActive);
            }

            var companies = await query.Select(c => new CompanyResponseDto
            {
                CompanyId = c.CompanyId,
                CompanyName = c.CompanyName,
                OwnerId = c.OwnerId,
                OwnerName = c.Owner.FullName,
                AreaName = c.Area.AreaName,
                CreatedAt = c.CreatedAt,
                IsActive = c.IsActive,
                StreetAddress = c.StreetAddress,
                City = c.City,
                PostalCode = c.PostalCode,
                Country = c.Country,
                PhoneNumber = c.PhoneNumber,
                Email = c.Email,
                Website = c.Website
            }).ToListAsync();

            return Ok(companies);
        }

        [HttpPost]
        public async Task<ActionResult<CompanyResponseDto>> AddCompany(CompanyCreateDto companyDto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            // Se não vier dono, o criador fica dono. Se vier outro, só um Gestor pode.
            var ownerId = companyDto.OwnerId ?? userId;

            if (ownerId != userId && !User.IsInRole("Gestor"))
            {
                return Forbid();
            }

            var ownerExists = await _context.Users
                .AnyAsync(u => u.UserId == ownerId && u.IsActive);

            if (!ownerExists)
            {
                return BadRequest("Responsável não encontrado ou inativo.");
            }

            var areaExists = await _context.Areas
                .AnyAsync(a => a.AreaId == companyDto.AreaId);

            if (!areaExists)
            {
                return BadRequest("Área não encontrada.");
            }

            var company = new Company
            {
                CompanyName = companyDto.CompanyName,
                OwnerId = ownerId,
                AreaId = companyDto.AreaId,
                StreetAddress = companyDto.StreetAddress,
                City = companyDto.City,
                PostalCode = companyDto.PostalCode,
                Country = companyDto.Country,
                PhoneNumber = companyDto.PhoneNumber,
                Email = companyDto.Email,
                Website = companyDto.Website,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            _context.Companies.Add(company);
            await _context.SaveChangesAsync();

            var response = await _context.Companies
                .Where(c => c.CompanyId == company.CompanyId)
                .Select(c => new CompanyResponseDto
                {
                    CompanyId = c.CompanyId,
                    CompanyName = c.CompanyName,
                    OwnerId = c.OwnerId,
                    OwnerName = c.Owner.FullName,
                    AreaName = c.Area.AreaName,
                    CreatedAt = c.CreatedAt,
                    IsActive = c.IsActive,
                    StreetAddress = c.StreetAddress,
                    City = c.City,
                    PostalCode = c.PostalCode,
                    Country = c.Country,
                    PhoneNumber = c.PhoneNumber,
                    Email = c.Email,
                    Website = c.Website
                }).FirstAsync();

            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CompanyResponseDto>> GetCompanyById(int id)
        {
            var company = await _context.Companies.Where(c => c.CompanyId == id)
                .Select(c => new CompanyResponseDto
                {
                    CompanyId = c.CompanyId,
                    CompanyName = c.CompanyName,
                    OwnerId = c.OwnerId,
                    OwnerName = c.Owner.FullName,
                    AreaName = c.Area.AreaName,
                    CreatedAt = c.CreatedAt,
                    IsActive = c.IsActive,
                    StreetAddress = c.StreetAddress,
                    City = c.City,
                    PostalCode = c.PostalCode,
                    Country = c.Country,
                    PhoneNumber = c.PhoneNumber,
                    Email = c.Email,
                    Website = c.Website
                }).FirstOrDefaultAsync();

            if (company == null)
            {
                return NotFound();
            }

            if (!company.IsActive && !User.IsInRole("Gestor"))
            {
                return Forbid();
            }

            return Ok(company);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<CompanyResponseDto>> UpdateCompany(int id, CompanyUpdateDto companyDto)
        {
            var company = await _context.Companies.FindAsync(id);
            if (company == null)
            {
                return NotFound();
            }

            // Só o dono ou um Gestor edita
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (company.OwnerId != userId && !User.IsInRole("Gestor"))
            {
                return Forbid();
            }

            if(!company.IsActive && !User.IsInRole("Gestor"))
            {
                return Forbid();
            }

            // Ativar/desativar é só do Gestor
            if (companyDto.IsActive != company.IsActive && !User.IsInRole("Gestor"))
            {
                return Forbid();
            }

            var areaExists = await _context.Areas
                .AnyAsync(a => a.AreaId == companyDto.AreaId);

            if (!areaExists)
            {
                return BadRequest("Área não encontrada.");
            }

            company.CompanyName = companyDto.CompanyName;
            company.AreaId = companyDto.AreaId;
            company.StreetAddress = companyDto.StreetAddress;
            company.City = companyDto.City;
            company.PostalCode = companyDto.PostalCode;
            company.Country = companyDto.Country;
            company.PhoneNumber = companyDto.PhoneNumber;
            company.Email = companyDto.Email;
            company.Website = companyDto.Website;
            company.IsActive = companyDto.IsActive;

            await _context.SaveChangesAsync();

            var response = await _context.Companies
                .Where(c => c.CompanyId == id)
                .Select(c => new CompanyResponseDto
                {
                    CompanyId = c.CompanyId,
                    CompanyName = c.CompanyName,
                    OwnerId = c.OwnerId,
                    OwnerName = c.Owner.FullName,
                    AreaName = c.Area.AreaName,
                    CreatedAt = c.CreatedAt,
                    IsActive = c.IsActive,
                    StreetAddress = c.StreetAddress,
                    City = c.City,
                    PostalCode = c.PostalCode,
                    Country = c.Country,
                    PhoneNumber = c.PhoneNumber,
                    Email = c.Email,
                    Website = c.Website
                }).FirstAsync();

            return Ok(response);
        }

        // Só o Gestor muda o dono de uma empresa
        [Authorize(Roles = "Gestor")]
        [HttpPut("{id}/owner")]
        public async Task<ActionResult> ChangeOwner(int id, CompanyOwnerDto ownerDto)
        {
            var company = await _context.Companies.FindAsync(id);
            if (company == null)
            {
                return NotFound();
            }

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            // Se o dono não mudar, não há nada a fazer nem a registar
            if (company.OwnerId == ownerDto.NewOwnerId)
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
                .Where(u => u.UserId == company.OwnerId)
                .Select(u => u.FullName)
                .FirstAsync();

            company.OwnerId = ownerDto.NewOwnerId;

            _context.Interactions.Add(new Interaction
            {
                CompanyId = company.CompanyId,
                UserId = userId,
                InteractionTypeId = InteractionTypeIds.OwnerChange,
                OccurredAt = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow,
                Summary = $"Empresa \"{company.CompanyName}\" passou de {oldOwnerName} para {newOwnerName}.",
                IsSystem = true
            });

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // Só o Gestor desativa
        [Authorize(Roles = "Gestor")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteCompany(int id)
        {
            var company = await _context.Companies.FindAsync(id);
            if (company == null)
            {
                return NotFound();
            }

            company.IsActive = false; //soft delete
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
