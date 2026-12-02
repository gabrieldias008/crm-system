using CRMSystem.Api.Data;
using CRMSystem.Api.DTOs.Contacts;
using CRMSystem.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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
                query = query.Where(c => c.IsActive);
            }

            var contacts = await query.Select(c => new ContactResponseDto
            {
                ContactId = c.ContactId,
                CompanyId = c.CompanyId,
                CompanyName = c.Company.CompanyName,
                FullName = c.FullName,
                JobTitle = c.JobTitle,
                Email = c.Email,
                PhoneNumber = c.PhoneNumber,
                IsPrimary = c.IsPrimary,
                IsActive = c.IsActive,
                CreatedAt = c.CreatedAt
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
                    FullName = c.FullName,
                    JobTitle = c.JobTitle,
                    Email = c.Email,
                    PhoneNumber = c.PhoneNumber,
                    IsPrimary = c.IsPrimary,
                    IsActive = c.IsActive,
                    CreatedAt = c.CreatedAt
                }).FirstOrDefaultAsync();

            if (contact == null)
            {
                return NotFound();
            }

            return Ok(contact);
        }

        [HttpPost]
        public async Task<ActionResult<ContactResponseDto>> AddContact(ContactCreateDto contactDto)
        {
            //AnyAsync devolve true/false e pergunta à DB "Existe alguma linha que cumpra esta condição?"
            var companyExists = await _context.Companies
                .AnyAsync(c => c.CompanyId == contactDto.CompanyId && c.IsActive);

            if (!companyExists)
            {
                return BadRequest("Empresa não encontrada ou inativa.");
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
                    FullName = c.FullName,
                    JobTitle = c.JobTitle,
                    Email = c.Email,
                    PhoneNumber = c.PhoneNumber,
                    IsPrimary = c.IsPrimary,
                    IsActive = c.IsActive,
                    CreatedAt = c.CreatedAt
                }).FirstAsync();

            return Ok(response);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ContactResponseDto>> UpdateContact(int id, ContactUpdateDto contactDto)
        {
            var contact = await _context.Contacts.FindAsync(id);
            if (contact == null)
            {
                return NotFound();
            }

            // Ativar/desativar é só do Gestor
            if (contactDto.IsActive != contact.IsActive && !User.IsInRole("Gestor"))
            {
                return Forbid();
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
                    FullName = c.FullName,
                    JobTitle = c.JobTitle,
                    Email = c.Email,
                    PhoneNumber = c.PhoneNumber,
                    IsPrimary = c.IsPrimary,
                    IsActive = c.IsActive,
                    CreatedAt = c.CreatedAt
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