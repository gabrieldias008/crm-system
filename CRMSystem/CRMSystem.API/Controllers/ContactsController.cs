using CRMSystem.Api.Data;
using CRMSystem.Api.DTOs.Contacts;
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
    public class ContactsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public ContactsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<ContactResponseDto>>> GetAllContacts(bool includeInactive = false)
        {
            // Só o Gestor pode ver os inativos
            if (includeInactive && !User.IsInRole("Gestor"))
            {
                return Forbid();
            }

            var query = _context.Contacts.AsQueryable();

            if (!includeInactive)
            {
                query = query.Where(c => c.IsActive && c.Company.IsActive);
            }

            var contacts = await query.Select(c => new ContactResponseDto
            {
                ContactId = c.ContactId,
                CompanyId = c.CompanyId,
                CompanyName = c.Company.CompanyName,
                CompanyOwnerId = c.Company.OwnerId,
                FullName = c.FullName,
                JobTitle = c.JobTitle,
                Email = c.Email,
                PhoneNumber = c.PhoneNumber,
                IsPrimary = c.IsPrimary,
                IsActive = c.IsActive,
                CreatedAt = c.CreatedAt,
                CompanyIsActive = c.Company.IsActive
            }).ToListAsync();

            return Ok(contacts);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ContactResponseDto>> GetContactById(int id)
        {
            var contact = await _context.Contacts.Where(c => c.ContactId == id)
                .Select(c => new ContactResponseDto
                {
                    ContactId = c.ContactId,
                    CompanyId = c.CompanyId,
                    CompanyName = c.Company.CompanyName,
                    CompanyOwnerId = c.Company.OwnerId,
                    FullName = c.FullName,
                    JobTitle = c.JobTitle,
                    Email = c.Email,
                    PhoneNumber = c.PhoneNumber,
                    IsPrimary = c.IsPrimary,
                    IsActive = c.IsActive,
                    CreatedAt = c.CreatedAt,
                    CompanyIsActive = c.Company.IsActive
                }).FirstOrDefaultAsync();

            if (contact == null)
            {
                return NotFound();
            }

            if ((!contact.IsActive || !contact.CompanyIsActive) && !User.IsInRole("Gestor"))
            {
                return Forbid();
            }

            return Ok(contact);
        }

        [HttpPost]
        public async Task<ActionResult<ContactResponseDto>> AddContact(ContactCreateDto contactDto)
        {
            // Vai buscar a empresa (ativa) para validar que existe e saber quem é o dono
            var company = await _context.Companies
                .FirstOrDefaultAsync(c => c.CompanyId == contactDto.CompanyId && c.IsActive);

            if (company == null)
            {
                return BadRequest("Empresa não encontrada ou inativa.");
            }

            // Só o dono da empresa ou um Gestor adiciona contactos
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (company.OwnerId != userId && !User.IsInRole("Gestor"))
            {
                return Forbid();
            }

            // Só pode haver um contacto principal por empresa: se este for principal, os outros deixam de ser
            if (contactDto.IsPrimary)
            {
                var currentPrimaries = await _context.Contacts
                    .Where(c => c.CompanyId == contactDto.CompanyId && c.IsPrimary)
                    .ToListAsync();

                foreach (var primary in currentPrimaries)
                {
                    primary.IsPrimary = false;
                }
            }

            var contact = new Contact
            {
                CompanyId = contactDto.CompanyId,
                FullName = contactDto.FullName,
                JobTitle = contactDto.JobTitle,
                Email = contactDto.Email,
                PhoneNumber = contactDto.PhoneNumber,
                IsPrimary = contactDto.IsPrimary,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            _context.Contacts.Add(contact);
            await _context.SaveChangesAsync();

            var response = await _context.Contacts
                .Where(c => c.ContactId == contact.ContactId)
                .Select(c => new ContactResponseDto
                {
                    ContactId = c.ContactId,
                    CompanyId = c.CompanyId,
                    CompanyName = c.Company.CompanyName,
                    CompanyOwnerId = c.Company.OwnerId,
                    FullName = c.FullName,
                    JobTitle = c.JobTitle,
                    Email = c.Email,
                    PhoneNumber = c.PhoneNumber,
                    IsPrimary = c.IsPrimary,
                    IsActive = c.IsActive,
                    CreatedAt = c.CreatedAt,
                    CompanyIsActive = c.Company.IsActive
                }).FirstAsync();

            return Ok(response);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ContactResponseDto>> UpdateContact(int id, ContactUpdateDto contactDto)
        {
            // Include traz também a empresa, para sabermos quem é o dono
            var contact = await _context.Contacts
                .Include(c => c.Company)
                .FirstOrDefaultAsync(c => c.ContactId == id);

            if (contact == null)
            {
                return NotFound();
            }

            // Só o dono da empresa do contacto ou um Gestor edita
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (contact.Company.OwnerId != userId && !User.IsInRole("Gestor"))
            {
                return Forbid();
            }

            if ((!contact.IsActive || !contact.Company.IsActive) && !User.IsInRole("Gestor"))
            {
                return Forbid();
            }

            // Ativar/desativar é só do Gestor
            if (contactDto.IsActive != contact.IsActive && !User.IsInRole("Gestor"))
            {
                return Forbid();
            }

            // Só pode haver um contacto principal por empresa: se este passar a principal, os outros deixam de ser
            if (contactDto.IsPrimary && !contact.IsPrimary)
            {
                var otherPrimaries = await _context.Contacts
                    .Where(c => c.CompanyId == contact.CompanyId && c.ContactId != id && c.IsPrimary)
                    .ToListAsync();

                foreach (var primary in otherPrimaries)
                {
                    primary.IsPrimary = false;
                }
            }

            contact.FullName = contactDto.FullName;
            contact.JobTitle = contactDto.JobTitle;
            contact.Email = contactDto.Email;
            contact.PhoneNumber = contactDto.PhoneNumber;
            contact.IsPrimary = contactDto.IsPrimary;
            contact.IsActive = contactDto.IsActive;

            await _context.SaveChangesAsync();

            var response = await _context.Contacts
                .Where(c => c.ContactId == id)
                .Select(c => new ContactResponseDto
                {
                    ContactId = c.ContactId,
                    CompanyId = c.CompanyId,
                    CompanyName = c.Company.CompanyName,
                    CompanyOwnerId = c.Company.OwnerId,
                    FullName = c.FullName,
                    JobTitle = c.JobTitle,
                    Email = c.Email,
                    PhoneNumber = c.PhoneNumber,
                    IsPrimary = c.IsPrimary,
                    IsActive = c.IsActive,
                    CreatedAt = c.CreatedAt,
                    CompanyIsActive = c.Company.IsActive
                }).FirstAsync();

            return Ok(response);
        }

        [Authorize(Roles = "Gestor")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteContact(int id)
        {
            var contact = await _context.Contacts.FindAsync(id);
            if (contact == null)
            {
                return NotFound();
            }
            contact.IsActive = false;
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}