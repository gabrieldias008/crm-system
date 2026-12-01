using CRMSystem.Api.Data;
using Microsoft.EntityFrameworkCore;

// Construtor App (Configs e Lista de Serviços).
var builder = WebApplication.CreateBuilder(args);


// Permite usar controllers
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Regista o AppDbContext com SQL Server, usando a connection string do appsettings.json.
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

//Adiciona serviço do Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Fecha a lista de serviços e cria a aplicação.
var app = builder.Build();

//Pipeline, o caminho que cada pedido HTTP percorre.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    //Serviços Swagger (Docs Microsoft)
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// Liga a aplicação e fica à escuta de pedidos (só termina quando a app é parada).
app.Run();