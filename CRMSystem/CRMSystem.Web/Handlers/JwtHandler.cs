using Microsoft.AspNetCore.Authentication;
using System.Net.Http.Headers;

namespace CRMSystem.Web.Handlers
{
    public class JwtHandler : DelegatingHandler
    {

        private readonly IHttpContextAccessor _httpContextAccessor;

        // HttpContext é a "gaveta" do pedido atual (cookie, user, etc...)
        // O Controller recebe-a pronta, mas um handler não. Por isso pede-se o IHttpContextAccessor, que é a chave que abre essa gaveta.   
        public JwtHandler(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            // Abrimos a gaveta, e retiramos o JWT do cookie que foi guardado com storeTokens no AccounController
            var token = await _httpContextAccessor.HttpContext!.GetTokenAsync("access_token");

            if (!string.IsNullOrEmpty(token))
            {
                //Escreve o cabeçalho que a nossa API espera = Bearer <token>       
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            return await base.SendAsync(request, cancellationToken); //O pedido sai para a API
        }
    }
}
