using CRMSystem.Web.Models.Companies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace CRMSystem.Web.Controllers
{
    [Authorize]
    public class CompaniesController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public CompaniesController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public async Task<IActionResult> Index()
        {
            // Usar o mesmo nome que defini no Program.cs
            var client = _httpClientFactory.CreateClient("CRMApi");

            List<CompanyViewModel>? companies;

            try
            {
                companies = await client.GetFromJsonAsync<List<CompanyViewModel>>("api/companies");
            }
            catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.Unauthorized)
            {
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                return RedirectToAction("Login", "Account");
            }

            return View(companies);
        }
    }
}
