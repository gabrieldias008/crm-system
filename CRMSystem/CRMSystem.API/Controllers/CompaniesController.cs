using Microsoft.AspNetCore.Mvc;
using CRMSystem.Api.Data;
using CRMSystem.Api.Models;
using Microsoft.EntityFrameworkCore;
using CRMSystem.Api.DTOs;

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
        //4. ActionResult<List<Company>> É o tipo do resultado. List<Company> são os dados e Action Result permite, em alternativa, devolver respostas HTTP como 400, 404, etc... Este método diz que pode devolver uma lista ou resposta HTTP
        public async Task<ActionResult<List<Company>>> GetAllCompanies()
        {
            //ler as empresas e devolvê-las numa var
            var companies = await _context.Companies.ToListAsync();
            return Ok(companies);
        }

        [HttpPost]
        public async Task<ActionResult<Company>> AddCompany(CompanyCreateDto companyDto)
        {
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

            _context.Companies.Add(company);
            await _context.SaveChangesAsync(); //Salva na DB
            return Ok(company);
        }
    }
}