using CRMSystem.Web.Models.Areas;
using CRMSystem.Web.Models.Companies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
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

        private async Task<IActionResult> RedirectToLogin()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Account");
        }

        private async Task<List<AreaViewModel>?> LoadAreasAsync()
        {
            var client = _httpClientFactory.CreateClient("CRMApi");

            List<AreaViewModel>? areas;

            try
            {
                areas = await client.GetFromJsonAsync<List<AreaViewModel>>("api/areas");
            }
            catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.Unauthorized)
            {
                return null;
            }

            return areas;
        }

        public async Task<IActionResult> Index()
        {
            // Usar o mesmo nome que defini no Program.cs
            var client = _httpClientFactory.CreateClient("CRMApi");

            List<CompanyViewModel>? companies;

            var url = "api/companies";

            if(User.IsInRole("Gestor"))
            {
                url = "api/companies?includeInactive=true";
            }

            try
            {
                companies = await client.GetFromJsonAsync<List<CompanyViewModel>>(url);
            }
            catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.Unauthorized)
            {
                return await RedirectToLogin();
            }

            return View(companies);
        }

        public async Task<IActionResult> Details(int id)
        {
            var client = _httpClientFactory.CreateClient("CRMApi");

            var response = await client.GetAsync($"api/companies/{id}");

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return await RedirectToLogin();
            }

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return NotFound();
            }

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Não foi possível carregar os detalhes da empresa. Tenta novamente mais tarde.";
                return RedirectToAction(nameof(Index));
            }

            var company = await response.Content.ReadFromJsonAsync<CompanyViewModel>();

            if (company == null)
            {
                return NotFound();
            }

            return View(company);
        }

        public async Task<IActionResult> Create()
        {
            var areas = await LoadAreasAsync();
            if(areas == null)
            {
                return await RedirectToLogin();
            }
            // Lista de áreas (valor = AreaId, texto = AreaName). Prepara a dropdown de áreas para a View.
            ViewBag.Areas = new SelectList(areas, "AreaId", "AreaName");

            return View(new CompanyCreateViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(CompanyCreateViewModel model)
        {
            var client = _httpClientFactory.CreateClient("CRMApi");

            if (!ModelState.IsValid)
            {
                var areas = await LoadAreasAsync();
                if (areas == null)
                {
                    return await RedirectToLogin();
                }
                ViewBag.Areas = new SelectList(areas, "AreaId", "AreaName");
                return View(model);
            }

            var response = await client.PostAsJsonAsync("api/companies", model);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return await RedirectToLogin();
            }

            if (!response.IsSuccessStatusCode)
            {
                var areas = await LoadAreasAsync();
                if (areas == null)
                {
                    return await RedirectToLogin();
                }
                ViewBag.Areas = new SelectList(areas, "AreaId", "AreaName");
                ModelState.AddModelError("", "Não foi possível criar a empresa. Verifica os dados e tenta novamente.");
                return View(model);
            }

            TempData["Success"] = "Empresa criada com sucesso.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var client = _httpClientFactory.CreateClient("CRMApi");

            var response = await client.GetAsync($"api/companies/{id}");

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return await RedirectToLogin();
            }
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return NotFound();
            }
            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Não foi possível carregar os detalhes da empresa. Tenta novamente mais tarde.";
                return RedirectToAction(nameof(Index));
            }

            var company = await response.Content.ReadFromJsonAsync<CompanyViewModel>();

            if(company == null)
            {
                return NotFound();
            }

            var areas = await LoadAreasAsync();
            if(areas == null)
            {
                return await RedirectToLogin();
            }
            ViewBag.Areas = new SelectList(areas, "AreaId", "AreaName");

            var area = areas.FirstOrDefault(a => a.AreaName == company.AreaName);

            var editModel = new CompanyEditViewModel
            {
                CompanyName = company.CompanyName,
                AreaId = area?.AreaId ?? 0,
                StreetAddress = company.StreetAddress,
                City = company.City,
                PostalCode = company.PostalCode,
                Country = company.Country,
                PhoneNumber = company.PhoneNumber,
                Email = company.Email,
                Website = company.Website,
                IsActive = company.IsActive
            };

            return View(editModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, CompanyEditViewModel model)
        {
            var client = _httpClientFactory.CreateClient("CRMApi");

            if (!ModelState.IsValid)
            {
                var areas = await LoadAreasAsync();
                if (areas == null)
                {
                    return await RedirectToLogin();
                }
                ViewBag.Areas = new SelectList(areas, "AreaId", "AreaName");
                return View(model);
            }

            var response = await client.PutAsJsonAsync($"api/companies/{id}", model);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return await RedirectToLogin();
            }

            if(response.StatusCode == HttpStatusCode.NotFound)
            {
                return NotFound();
            }

            if (!response.IsSuccessStatusCode)
            {
                var areas = await LoadAreasAsync();
                if (areas == null)
                {
                    return await RedirectToLogin();
                }
                ViewBag.Areas = new SelectList(areas, "AreaId", "AreaName");
                ModelState.AddModelError("", "Não foi possível editar a empresa. Verifica os dados e tenta novamente.");
                return View(model);
            }

            TempData["Success"] = "Empresa editada com sucesso.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Deactivate(int id)
        {
            var client = _httpClientFactory.CreateClient("CRMApi");
            var response = await client.DeleteAsync($"api/companies/{id}");

            if(response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return await RedirectToLogin();
            }
            if(response.StatusCode == HttpStatusCode.Forbidden)
            {
                TempData["Error"] = "Não tens permissão para desativar empresas.";
                return RedirectToAction(nameof(Index));
            }
            if(response.StatusCode == HttpStatusCode.NotFound)
            {
                return NotFound();
            }
            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Não foi possível desativar a empresa. Tenta novamente mais tarde.";
                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = "Empresa desativada com sucesso.";
            return RedirectToAction(nameof(Index));
        }
    }
}
