using CRMSystem.Web.Models.Account;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace CRMSystem.Web.Controllers
{
    public class AccountController : Controller
    {
        // Fábrica que cria HttpClients já configurados (URL da API) registados no Program.cs.
        // No caso, temos o nosso cliente já configurado, o CRMAPi
        private readonly IHttpClientFactory _httpClientFactory;

        public AccountController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        //async, await, Task servem para esperar por alguma coisa (DB, API, File, etc...). 
        //O GET do Login só devolve a página do formulário
        public IActionResult Login()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel loginModel)
        {
            // Validações do formulário (Required, EmailAddress...)
            if (!ModelState.IsValid)
            {
                return View(loginModel);
            }

            // Pede à fábrica o cliente já configurado com o URL da API
            var client = _httpClientFactory.CreateClient("CRMApi");

            // Envia email e password à API (POST com JSON)
            var response = await client.PostAsJsonAsync("api/auth/login", loginModel);

            // Se a API não respondeu com sucesso (por exemplo, 400, 401, etc...), trata o erro
            if (!response.IsSuccessStatusCode)
            {
                if (response.StatusCode == HttpStatusCode.Unauthorized) //Na nossa API lançamos apenas 401 (Unauthorized)
                {
                    // 401: credenciais erradas ou utilizador inativo
                    ModelState.AddModelError("", "Email ou password inválidos.");
                }
                else
                {
                    // Qualquer outro erro (500, API em baixo...)
                    ModelState.AddModelError("", "Não foi possível iniciar sessão neste momento. Tente novamente mais tarde.");
                }

                return View(loginModel);
            }

            var auth = await response.Content.ReadFromJsonAsync<AuthResponseViewModel>();

            if (auth == null)
            {
                ModelState.AddModelError("", "Ocorreu um erro inesperado ao iniciar sessão. Tente novamente.");
                
                return View(loginModel);
            }

            // Sucesso: ler a resposta, guardar o token e redirecionar
            return View(loginModel); // Substituir pelo .cshtml correto mais tarde.
        }

    }
}
