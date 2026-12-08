using CRMSystem.Web.Handlers;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
var baseUrl = builder.Configuration["API:BaseUrl"];
//Se a chave (BaseUrl) não existir, rebenta
if (string.IsNullOrWhiteSpace(baseUrl))
{
    throw new InvalidOperationException("A configuração 'API:BaseUrl' não foi encontrada ou está vazia no appsettings.json.");
}

// Add services to the container.
builder.Services.AddControllersWithViews(options => {
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});

builder.Services.AddHttpContextAccessor(); // Sem isto o IHttpContextAccessor não é injetável e a app rebenta ao arrancar.

builder.Services.AddTransient<JwtHandler>(); // Registar o handler que criámos.

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
    options.SlidingExpiration = false; // O JWT não se renova, por isso o cookie também não.
    options.Cookie.HttpOnly = true; // Isto diz ao navegador que o cookie só pode ser lido pelo servidor, nunca por JS da página.
});


//A Web precisa de saber o endereço da nossa API. Em vez de criar um HttpClient em cada pedido, regista-se aqui uma vez e recebe-lo por injeção de dependências no código. ( como o _context na API)
builder.Services.AddHttpClient("CRMApi", client =>
{
    client.BaseAddress = new Uri(baseUrl); //vai buscar por exemplo: "https://localhost:7043/api/companies)"

}).AddHttpMessageHandler<JwtHandler>(); //Isto mete o nosso handler na fila de "guardas" que o pedido passa

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/Home/StatusCode", "?code={0}"); //0 é o código do erro (404, 403...)

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
