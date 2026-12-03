namespace CRMSystem.Api.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next; //representa o próximo middleware. Permite passar o pedido em frente
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;
        
        public ExceptionHandlingMiddleware (RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context) //ASP.NET vai chama-lo em cada pedido
        {
            try { await _next(context); } //Passa para o próximo passo, tudo o que vem depois (controllers etc...) corre dentro deste await
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro não tratado em {Method} {Path}", context.Request.Method, context.Request.Path);
                context.Response.StatusCode = 500; //Tudo isto vai acontecer quando alguma coisa rebentar do lado da API
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsJsonAsync(new
                {
                    message = "Ocorreu um erro inesperado. Tente novamente mais tarde."
                });
            }
        }

    }
}
