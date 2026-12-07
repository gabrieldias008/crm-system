    using CRMSystem.Web.Models.Dashboard;
    using CRMSystem.Web.Models.Tasks;
    using Microsoft.AspNetCore.Authentication;
    using Microsoft.AspNetCore.Authentication.Cookies;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System.Net;

    namespace CRMSystem.Web.Controllers
    {
        [Authorize]
        public class DashboardController : Controller
        {
            private readonly IHttpClientFactory _httpClientFactory;

            public DashboardController(IHttpClientFactory httpClientFactory)
            {
                _httpClientFactory = httpClientFactory;
            }

            private async Task<IActionResult> RedirectToLogin()
            {
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                return RedirectToAction("Login", "Account");
            }

            public async Task<IActionResult> Index()
            {
                var client = _httpClientFactory.CreateClient("CRMApi");
                var model = new DashboardViewModel();

                try
                {
                    model.Kpis = await client.GetFromJsonAsync<KpiViewModel>("api/dashboard/KPIs") ?? new KpiViewModel();
                    model.Pipeline = await client.GetFromJsonAsync<List<StageSummaryViewModel>>("api/dashboard/Pipeline") ?? new List<StageSummaryViewModel>();
                    model.ClosingSoon = await client.GetFromJsonAsync<List<ClosingSoonViewModel>>("api/dashboard/ClosingSoon") ?? new List<ClosingSoonViewModel>();
                    model.MyTasks = await client.GetFromJsonAsync<List<TaskViewModel>>("api/dashboard/MyTasks") ?? new List<TaskViewModel>();
                    model.RecentActivity = await client.GetFromJsonAsync<List<RecentInteractionViewModel>>("api/dashboard/RecentActivity") ?? new List<RecentInteractionViewModel>();

                    if (User.IsInRole("Gestor"))
                    {
                        model.ByUser = await client.GetFromJsonAsync<List<UserPerformanceViewModel>>("api/dashboard/ByUser") ?? new List<UserPerformanceViewModel>();
                    }
                }
                catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.Unauthorized)
                {
                    return await RedirectToLogin();
                }

                return View(model);
            }
        }
    }
