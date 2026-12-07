using CRMSystem.Web.Models.Companies;
using CRMSystem.Web.Models.Contacts;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Net;

namespace CRMSystem.Web.Controllers
{
    [Authorize]
    public class ContactsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ContactsController(IHttpClientFactory httpClientFactory)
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

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("CRMApi");

            List<ContactViewModel>? contacts;

            var url = "api/contacts";

            if (User.IsInRole("Gestor"))
            {
                url = "api/contacts?includeInactive=true";
            }
            try
            {
                contacts = await client.GetFromJsonAsync<List<ContactViewModel>>(url);
            }
            catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.Unauthorized)
            {
                return await RedirectToLogin();
            }

            return View(contacts);
        }

        public async Task<IActionResult> Details(int id)
        {
            var client = _httpClientFactory.CreateClient("CRMApi");
            var response = await client.GetAsync($"api/contacts/{id}");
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
                TempData["Error"] = "Não foi possível carregar os detalhes do contacto. Tenta novamente mais tarde.";
                return RedirectToAction(nameof(Index));
            }

            var contact = await response.Content.ReadFromJsonAsync<ContactViewModel>();

            if (contact == null)
            {
                return NotFound();
            }

            return View(contact);
        }

        public async Task<IActionResult> Create()
        {
            var companies = await LoadCompaniesAsync();
            if (companies == null)
            {
                return await RedirectToLogin();
            }
            ViewBag.Companies = new SelectList(companies, "CompanyId", "CompanyName");
            return View(new ContactCreateViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(ContactCreateViewModel model)
        {
            var client = _httpClientFactory.CreateClient("CRMApi");

            if (!ModelState.IsValid)
            {
                var companies = await LoadCompaniesAsync();
                if (companies == null)
                {
                    return await RedirectToLogin();
                }
                ViewBag.Companies = new SelectList(companies, "CompanyId", "CompanyName");
                return View(model);
            }

            var response = await client.PostAsJsonAsync("api/contacts", model);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return await RedirectToLogin();
            }
            if (response.StatusCode == HttpStatusCode.Forbidden)
            {
                ModelState.AddModelError("", "Só o responsável pela empresa ou um Gestor pode adicionar contactos a esta empresa.");
                var companies = await LoadCompaniesAsync();
                if (companies == null)
                {
                    return await RedirectToLogin();
                }
                ViewBag.Companies = new SelectList(companies, "CompanyId", "CompanyName");
                return View(model);
            }
            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Não foi possível adicionar o contacto à empresa. Verifica os dados e tenta novamente.");
                var companies = await LoadCompaniesAsync();
                if (companies == null)
                {
                    return await RedirectToLogin();
                }
                ViewBag.Companies = new SelectList(companies, "CompanyId", "CompanyName");
                return View(model);
            }

            TempData["Success"] = "Contacto adicionado com sucesso.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var client = _httpClientFactory.CreateClient("CRMApi");

            var response = await client.GetAsync($"api/contacts/{id}");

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
                TempData["Error"] = "Não foi possível carregar os detalhes do contacto. Tenta novamente mais tarde.";
                return RedirectToAction(nameof(Index));
            }

            var contact = await response.Content.ReadFromJsonAsync<ContactViewModel>();

            if (contact == null)
            {
                return NotFound();
            }

            var editModel = new ContactEditViewModel
            {
                FullName = contact.FullName,
                JobTitle = contact.JobTitle,
                Email = contact.Email,
                PhoneNumber = contact.PhoneNumber,
                IsPrimary = contact.IsPrimary,
                IsActive = contact.IsActive
            };

            return View(editModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, ContactEditViewModel model)
        {
            var client = _httpClientFactory.CreateClient("CRMApi");

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var response = await client.PutAsJsonAsync($"api/contacts/{id}", model);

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
                ModelState.AddModelError("", "Só o responsável pela empresa ou um Gestor pode editar este contacto.");
                return View(model);
            }

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Não foi possível editar o contacto. Verifica os dados e tenta novamente.");
                return View(model);
            }

            TempData["Success"] = "Contacto editado com sucesso.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Deactivate(int id)
        {
            var client = _httpClientFactory.CreateClient("CRMApi");
            var response = await client.DeleteAsync($"api/contacts/{id}");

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
                TempData["Error"] = "Só um Gestor pode desativar contactos.";
                return RedirectToAction(nameof(Index));
            }
            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Não foi possível desativar o contacto.";
                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = "Contacto desativado com sucesso.";
            return RedirectToAction(nameof(Index));
        }
    }
}
