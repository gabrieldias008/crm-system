using Microsoft.AspNetCore.Mvc;
using CRMSystem.Api.Data;
using CRMSystem.Api.Models;
using Microsoft.EntityFrameworkCore;
using CRMSystem.Api.DTOs.Companies;

namespace CRMSystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CompaniesController : ControllerBase
    {
        //atua como uma ligação à DB, sabe onde está a base (connection string) e como são as tabelas (através dos DbSets e as classes)
        private readonly AppDbContext _context;
        public CompaniesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet] //Identifica que só responde a pedidos GET
        //1. É public porque o ASP.NET só encontra métodos públicos.
        //2. async Task<...> - método assíncrono.A ida á DB é lenta, e com async o "empregado de mesa" do nosso servidor fica livre para atender a outros pedidos enquanto espera.
        //3. Task<X> quer dizer "vou devolver um X mais tarde"
        //4. ActionResult<List<CompanyResponseDto>> É o tipo do resultado. List<Company> são os dados e Action Result permite, em alternativa, devolver respostas HTTP como 400, 404, etc... Este método diz que pode devolver uma lista ou resposta HTTP
        public async Task<ActionResult<List<CompanyResponseDto>>> GetAllCompanies(bool includeInactive = false)
        {
            //Por defeito só devolve as ativas. Com ?includeInactive=true devolve todas.
            var query = _context.Companies.AsQueryable();

            if (!includeInactive)
            {
                query = query.Where(c => c.IsActive);
            }

            var companies = await query.Select(c => new CompanyResponseDto
            {
                CompanyId = c.CompanyId,
                CompanyName = c.CompanyName,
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
            }).ToListAsync(); //Executa a consulta à DB e devolve uma lista no formato de CompanyResponseDto

            return Ok(companies);
        }

        [HttpPost]
        public async Task<ActionResult<CompanyResponseDto>> AddCompany(CompanyCreateDto companyDto)
        {
            //Validações: o responsável tem de existir e estar ativo, e a área tem de existir
            var ownerExists = await _context.Users
                .AnyAsync(u => u.UserId == companyDto.OwnerId && u.IsActive);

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

            //Constrói uma Company a partir do DTO recebido. O DTO é o que vem do cliente, e a Company é o que vai para a DB.
            //Formato do Model que é o que a DB entende:
            var company = new Company
            {
                CompanyName = companyDto.CompanyName,
                OwnerId = companyDto.OwnerId,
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

            _context.Companies.Add(company); //Adiciona a nova company
            await _context.SaveChangesAsync(); //Grava na DB. DB atribui restantes campos como Id.
            //Prepara resposta para o clinte no formato do DTO
            var response = await _context.Companies
                .Where(c => c.CompanyId == company.CompanyId)
                .Select(c => new CompanyResponseDto
                {
                    CompanyId = c.CompanyId,
                    CompanyName = c.CompanyName,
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
                }).FirstAsync(); //Devolve um único resultado.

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

            //Validação: a área tem de existir (o Update não traz OwnerId)
            var areaExists = await _context.Areas
                .AnyAsync(a => a.AreaId == companyDto.AreaId);

            if (!areaExists)
            {
                return BadRequest("Área não encontrada.");
            }

            //Atualiza dados de acordo com o pedido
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
            //Fomato resposta para o cliente no formato do DTO
            var response = await _context.Companies
                .Where(c => c.CompanyId == id)
                .Select(c => new CompanyResponseDto
                {
                    CompanyId = c.CompanyId,
                    CompanyName = c.CompanyName,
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
                }).FirstAsync();//Devolver resultado único

            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteCompany(int id)
        {
            var company = await _context.Companies.FindAsync(id);
            if (company == null)
            {
                return NotFound();
            }

            company.IsActive = false; //soft delete, só vamos desativar.
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}