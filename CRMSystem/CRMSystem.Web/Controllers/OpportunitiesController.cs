using CRMSystem.Web.Models.Companies;
using CRMSystem.Web.Models.Contacts;
using CRMSystem.Web.Models.Opportunities;
using CRMSystem.Web.Models.Stages;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Net;

namespace CRMSystem.Web.Controllers
{
    [Authorize]
    public class OpportunitiesController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public OpportunitiesController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        private async Task<IActionResult> RedirectToLogin()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Account");
        }

        private async Task<List<CompanyViewModel>?> LoadCompaniesAsync()
        {
            var client = _httpClientFactory.CreateClient("CRMApi");

            List<CompanyViewModel>? companies;

            try
            {
                companies = await client.GetFromJsonAsync<List<CompanyViewModel>>("api/companies");
            }
            catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.Unauthorized)
            {
                return null;
            }

            return companies;
        }

        // Preenche as dropdowns de empresas e contactos. Devolve falso se a sessão expirar (401).
        private async Task<bool> LoadDropdownsAsync()
        {
            var companies = await LoadCompaniesAsync();
            var contacts = await LoadContactsAsync();

            if (companies == null || contacts == null)
            {
                return false;
            }

            ViewBag.Companies = new SelectList(companies, "CompanyId", "CompanyName");

            // Texto "Nome (Empresa)" para distinguir contactos de empresas diferentes
            ViewBag.Contacts = new SelectList(
                contacts.Select(c => new { c.ContactId, Label = $"{c.FullName} ({c.CompanyName})" }),
                "ContactId", "Label");

            return true;
        }

        private async Task<List<ContactViewModel>?> LoadContactsAsync()
        {
            var client = _httpClientFactory.CreateClient("CRMApi");

            List<ContactViewModel>? contacts;

            try
            {
                contacts = await client.GetFromJsonAsync<List<ContactViewModel>>("api/contacts");
            }
            catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.Unauthorized)
            {
                return null;
            }

            return contacts;
        }

        // Preenche a dropdown de contactos só com os da empresa da oportunidade. Devolve falso se a sessão expirar (401).
        private async Task<bool> LoadContactsForCompanyAsync(int companyId)
        {
            var contacts = await LoadContactsAsync();

            if (contacts == null)
            {
                return false;
            }

            ViewBag.Contacts = new SelectList(
                contacts.Where(c => c.CompanyId == companyId)
                        .Select(c => new { c.ContactId, Label = $"{c.FullName} ({c.CompanyName})" }),
                "ContactId", "Label");

            return true;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("CRMApi");

            List<OpportunityViewModel>? oppo;

            var url = "api/opportunities";

            if (User.IsInRole("Gestor"))
            {
                url = "api/opportunities?includeInactive=true";
            }
            try
            {
                oppo = await client.GetFromJsonAsync<List<OpportunityViewModel>>(url);
            }
            catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.Unauthorized)
            {
                return await RedirectToLogin();
            }

            return View(oppo);
        }

        public async Task<IActionResult> Details(int id)
        {
            var client = _httpClientFactory.CreateClient("CRMApi");
            var response = await client.GetAsync($"api/opportunities/{id}");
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
                TempData["Error"] = "Não foi possível carregar os detalhes da oportunidade. Tenta novamente mais tarde.";
                return RedirectToAction(nameof(Index));
            }

            var oppo = await response.Content.ReadFromJsonAsync<OpportunityViewModel>();

            if (oppo == null)
            {
                return NotFound();
            }

            List<StageViewModel>? stages;
            try
            {
                stages = await client.GetFromJsonAsync<List<StageViewModel>>("api/stages");
            }
            catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.Unauthorized)
            {
                return await RedirectToLogin();
            }
            ViewBag.Stages = new SelectList(stages, "StageId", "Name", oppo.StageId);

            return View(oppo);
        }

        public async Task<IActionResult> Create()
        {
            if (!await LoadDropdownsAsync())
            {
                return await RedirectToLogin();
            }
            return View(new OpportunityCreateViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(OpportunityCreateViewModel model)
        {
            var client = _httpClientFactory.CreateClient("CRMApi");

            if (!ModelState.IsValid)
            {
                if (!await LoadDropdownsAsync())
                {
                    return await RedirectToLogin();
                }
                return View(model);
            }

            var response = await client.PostAsJsonAsync("api/opportunities", model);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return await RedirectToLogin();
            }
            if (response.StatusCode == HttpStatusCode.Forbidden)
            {
                ModelState.AddModelError("", "Só um Gestor pode atribuir a oportunidade a outro responsável.");
                if (!await LoadDropdownsAsync())
                {
                    return await RedirectToLogin();
                }
                return View(model);
            }
            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Não foi possível criar a oportunidade. Verifica os dados e tenta novamente.");
                if (!await LoadDropdownsAsync())
                {
                    return await RedirectToLogin();
                }
                return View(model);
            }

            TempData["Success"] = "Oportunidade adicionada com sucesso.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var client = _httpClientFactory.CreateClient("CRMApi");

            var response = await client.GetAsync($"api/opportunities/{id}");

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
                TempData["Error"] = "Não foi possível carregar os detalhes da oportunidade. Tenta novamente mais tarde.";
                return RedirectToAction(nameof(Index));
            }

            var oppo = await response.Content.ReadFromJsonAsync<OpportunityViewModel>();

            if (oppo == null)
            {
                return NotFound();
            }

            var editModel = new OpportunityEditViewModel
            {
                Title = oppo.Title,
                ContactId = oppo.ContactId,
                Amount = oppo.Amount,
                ExpectedCloseDate = oppo.ExpectedCloseDate,
                Notes = oppo.Notes,
                IsActive = oppo.IsActive
            };

            ViewBag.CompanyId = oppo.CompanyId;
            ViewBag.CompanyName = oppo.CompanyName;

            if (!await LoadContactsForCompanyAsync(oppo.CompanyId))
            {
                return await RedirectToLogin();
            }

            return View(editModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, int companyId, OpportunityEditViewModel model)
        {
            var client = _httpClientFactory.CreateClient("CRMApi");

            if (!ModelState.IsValid)
            {
                ViewBag.CompanyId = companyId;
                if (!await LoadContactsForCompanyAsync(companyId))
                {
                    return await RedirectToLogin();
                }
                return View(model);
            }

            var response = await client.PutAsJsonAsync($"api/opportunities/{id}", model);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return await RedirectToLogin();
            }

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return NotFound();
            }

            if (response.StatusCode == HttpStatusCode.Forbidden)
            {
                ModelState.AddModelError("", "Só o responsável pela oportunidade ou um Gestor pode editá-la.");
                ViewBag.CompanyId = companyId;
                if (!await LoadContactsForCompanyAsync(companyId))
                {
                    return await RedirectToLogin();
                }
                return View(model);
            }

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Não foi possível editar a oportunidade. Verifica os dados e tenta novamente.");
                ViewBag.CompanyId = companyId;
                if (!await LoadContactsForCompanyAsync(companyId))
                {
                    return await RedirectToLogin();
                }
                return View(model);
            }

            TempData["Success"] = "Oportunidade editada com sucesso.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Deactivate(int id)
        {
            var client = _httpClientFactory.CreateClient("CRMApi");
            var response = await client.DeleteAsync($"api/opportunities/{id}");

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return await RedirectToLogin();
            }
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return NotFound();
            }
            if (response.StatusCode == HttpStatusCode.Forbidden)
            {
                TempData["Error"] = "Só um Gestor pode desativar oportunidades.";
                return RedirectToAction(nameof(Index));
            }
            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Não foi possível desativar a oportunidade.";
                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = "Oportunidade desativada com sucesso.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> ChangeStage(int id, int stageId)
        {
            var client = _httpClientFactory.CreateClient("CRMApi");
            var response = await client.PutAsJsonAsync($"api/opportunities/{id}/stage", new { StageId = stageId });

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return await RedirectToLogin();
            }
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return NotFound();
            }
            if (response.StatusCode == HttpStatusCode.Forbidden)
            {
                TempData["Error"] = "Só o responsável pela oportunidade ou um Gestor pode mudar a fase.";
                return RedirectToAction(nameof(Details), new { id });
            }
            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Não foi possível mudar a fase.";
                return RedirectToAction(nameof(Details), new { id });
            }

            TempData["Success"] = "Fase atualizada com sucesso.";
            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
