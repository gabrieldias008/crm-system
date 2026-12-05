using CRMSystem.Web.Models.Account;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Security.Claims;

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
            // Claims: É como uma linha num bilhete de identidade (nome: Gabriel Dias, Role: Gestor), vêm da resposta da API
            // Ficam guardadas (cifradas) no cookie e depois aparecem em User.
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, auth.UserId.ToString()), 
                new Claim(ClaimTypes.Name, auth.FullName),                  
                new Claim(ClaimTypes.Role, auth.RoleName)                    
            };

            // ClaimIdentity = O Bilhete de Identidade em si. Com todas as linhas de informação. 
            // O AuthenticationScheme diz quem "emitiu" esse BI: a autenticação por cookie
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            // Principal = A pessoa que tem o BI. É isto que vira o user
            var principal = new ClaimsPrincipal(identity);

            // As regras do cookie. Quando expira e se sobreviver ao fechar o browser. 
            var props = new AuthenticationProperties
            {
                ExpiresUtc = auth.ExpiresAt,
                IsPersistent = true
            };

            // cookie = prova ao Web quem sou; JWT dentro do cookie = prova à API quem sou. O JwtHandler faz a ponte.
            props.StoreTokens(new[]
            {
                new AuthenticationToken { Name = "access_token", Value = auth.Token }
            });

            //Pega no principal (a pessoa e os seus claims), aplica as props (regras do cookie), cifra tudo e manda o cookie ao navegador.
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, props);


            // Sucesso: ler a resposta, guardar o token e redirecionar
            return RedirectToAction("Index", "Home"); //HomePage
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            // Método do ASP.Net para apagar o cookie daquele esquema.
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Account");
        }

    }
}
