using CRMSystem.Web.Models.Companies;
using CRMSystem.Web.Models.Opportunities;
using CRMSystem.Web.Models.Tasks;
using CRMSystem.Web.Models.Users;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.Design;
using System.Net;
using System.Security.Claims;

namespace CRMSystem.Web.Controllers
{
    [Authorize]
    public class TasksController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public TasksController(IHttpClientFactory httpClientFactory)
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

        private async Task<List<OpportunityViewModel>?> LoadOpportunitiesAsync()
        {
            var client = _httpClientFactory.CreateClient("CRMApi");

            List<OpportunityViewModel>? oppo;

            try
            {
                oppo = await client.GetFromJsonAsync<List<OpportunityViewModel>>("api/opportunities");
            }
            catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.Unauthorized)
            {
                return null;
            }

            return oppo;
        }

        private async Task<List<UserViewModel>?> LoadUsersAsync()
        {
            var client = _httpClientFactory.CreateClient("CRMApi");

            List<UserViewModel>? users;

            try
            {
                users = await client.GetFromJsonAsync<List<UserViewModel>>("api/users");
            }
            catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.Unauthorized)
            {
                return null;
            }

            return users;
        }

        private async Task<bool> LoadDropdownsAsync()
        {
            var companies = await LoadCompaniesAsync();
            var oppo = await LoadOpportunitiesAsync();

            if (companies == null || oppo == null)
            {
                return false;
            }
            if (User.IsInRole("Gestor"))
            {
                var users = await LoadUsersAsync();
                if (users == null)
                {
                    return false;
                }
                ViewBag.Users = new SelectList(users.Where(u => u.IsActive), "UserId", "FullName");
            }

            ViewBag.Companies = new SelectList(companies, "CompanyId", "CompanyName");
            ViewBag.Opportunities = new SelectList(
                oppo.Select(o => new { o.OpportunityId, Label = $"{o.Title} ({o.CompanyName})" }),
                "OpportunityId", "Label");

            return true;
        }

        // Volta a mostrar o formulário de edição (depois de um erro), com o ViewBag preenchido.
        // O estado da tarefa vem da API e não do formulário.
        private async Task<IActionResult> EditViewAsync(int id, TaskEditViewModel model)
        {
            var client = _httpClientFactory.CreateClient("CRMApi");
            var response = await client.GetAsync($"api/tasks/{id}");

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return await RedirectToLogin();
            }

            if (response.IsSuccessStatusCode)
            {
                var task = await response.Content.ReadFromJsonAsync<TaskViewModel>();
                ViewBag.IsCompleted = task?.IsCompleted ?? false;
            }

            if (!await LoadDropdownsAsync())
            {
                return await RedirectToLogin();
            }

            return View(model);
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("CRMApi");

            List<TaskViewModel>? task;

            var url = "api/tasks";
            try
            {
                task = await client.GetFromJsonAsync<List<TaskViewModel>>(url);
            }
            catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.Unauthorized)
            {
                return await RedirectToLogin();
            }

            return View(task ?? new List<TaskViewModel>());
        }

        public async Task<IActionResult> Details(int id)
        {
            var client = _httpClientFactory.CreateClient("CRMApi");
            var response = await client.GetAsync($"api/tasks/{id}");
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
                TempData["Error"] = "Não foi possível carregar os detalhes da tarefa. Tenta novamente mais tarde.";
                return RedirectToAction(nameof(Index));
            }

            var task = await response.Content.ReadFromJsonAsync<TaskViewModel>();

            if (task == null)
            {
                return NotFound();
            }

            return View(task);
        }

        public async Task<IActionResult> Create()
        {
            if (!await LoadDropdownsAsync())
            {
                return await RedirectToLogin();
            }

            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            return View(new TaskCreateViewModel { AssignedToId = currentUserId, DueDate = DateTime.Today });
        }

        [HttpPost]
        public async Task<IActionResult> Create(TaskCreateViewModel model)
        {
            var client = _httpClientFactory.CreateClient("CRMApi");
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            if (!User.IsInRole("Gestor"))
            {
                model.AssignedToId = currentUserId;
            }
            if (!ModelState.IsValid)
            {
                if (!await LoadDropdownsAsync())
                {
                    return await RedirectToLogin();
                }
                return View(model);
            }
            var response = await client.PostAsJsonAsync("api/tasks", model);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return await RedirectToLogin();
            }
            if (response.StatusCode == HttpStatusCode.Forbidden)
            {
                ModelState.AddModelError("", "Só um Gestor pode atribuir tarefas a outros utilizadores.");
                if (!await LoadDropdownsAsync())
                {
                    return await RedirectToLogin();
                }
                return View(model);
            }
            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                ModelState.AddModelError("", "Responsável, empresa ou oportunidade inválidos, ou a oportunidade não pertence à empresa.");
                if (!await LoadDropdownsAsync())
                {
                    return await RedirectToLogin();
                }
                return View(model);
            }
            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Não foi possível criar a tarefa. Verifica os dados e tenta novamente.");
                if (!await LoadDropdownsAsync())
                {
                    return await RedirectToLogin();
                }
                return View(model);
            }

            TempData["Success"] = "Tarefa criada com sucesso.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var client = _httpClientFactory.CreateClient("CRMApi");

            var response = await client.GetAsync($"api/tasks/{id}");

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
                TempData["Error"] = "Não foi possível carregar os detalhes da tarefa. Tenta novamente mais tarde.";
                return RedirectToAction(nameof(Index));
            }

            var task = await response.Content.ReadFromJsonAsync<TaskViewModel>();

            if (task == null)
            {
                return NotFound();
            }

            var editModel = new TaskEditViewModel
            {
                Title = task.Title,
                Description = task.Description,
                DueDate = task.DueDate,
                AssignedToId = task.AssignedToId,
                CompanyId = task.CompanyId,
                OpportunityId = task.OpportunityId
            };

            if (!await LoadDropdownsAsync())
            {
                return await RedirectToLogin();
            }
            ViewBag.IsCompleted = task.IsCompleted;
            return View(editModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, TaskEditViewModel model)
        {
            var client = _httpClientFactory.CreateClient("CRMApi");
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            if (!User.IsInRole("Gestor"))
            {
                model.AssignedToId = currentUserId;
            }
            if (!ModelState.IsValid)
            {
                return await EditViewAsync(id, model);
            }

            var response = await client.PutAsJsonAsync($"api/tasks/{id}", model);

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
                ModelState.AddModelError("", "Só o responsável pela tarefa ou um Gestor pode editá-la.");
                return await EditViewAsync(id, model);
            }
            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                ModelState.AddModelError("", "Responsável, empresa ou oportunidade inválidos, ou a oportunidade não pertence à empresa.");
                return await EditViewAsync(id, model);
            }
            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Não foi possível editar a tarefa. Verifica os dados e tenta novamente.");
                return await EditViewAsync(id, model);
            }

            TempData["Success"] = "Tarefa editada com sucesso.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Complete(int id)
        {
            var client = _httpClientFactory.CreateClient("CRMApi");
            var response = await client.PutAsync($"api/tasks/{id}/complete", null);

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
                TempData["Error"] = "Só o responsável pela tarefa ou um Gestor pode concluí-la.";
                return RedirectToAction(nameof(Index));
            }
            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Não foi possível concluir a tarefa.";
                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = "Tarefa concluída com sucesso.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var client = _httpClientFactory.CreateClient("CRMApi");
            var response = await client.DeleteAsync($"api/tasks/{id}");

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
                TempData["Error"] = "Só um Gestor pode apagar tarefas.";
                return RedirectToAction(nameof(Index));
            }
            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Não foi possível apagar a tarefa.";
                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = "Tarefa apagada com sucesso.";
            return RedirectToAction(nameof(Index));
        }
    }
}
