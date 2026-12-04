var builder = WebApplication.CreateBuilder(args);
var baseUrl = builder.Configuration["API:BaseUrl"];
//Se a chave (BaseUrl) não existir, rebenta
if (string.IsNullOrWhiteSpace(baseUrl))
{
    throw new InvalidOperationException("A configuração 'API:BaseUrl' não foi encontrada ou está vazia no appsettings.json.");
}

// Add services to the container.
builder.Services.AddControllersWithViews();


//A Web precisa de saber o endereço da nossa API. Em vez de criar um HttpClient em cada pedido, regista-se aqui uma vez e recebe-lo por injeção de dependências no código. ( como o _context na API)
builder.Services.AddHttpClient("CRMApi", client =>
{
    client.BaseAddress = new Uri(baseUrl); //vai buscar por exemplo: "https://localhost:7043/api/companies)"

});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
