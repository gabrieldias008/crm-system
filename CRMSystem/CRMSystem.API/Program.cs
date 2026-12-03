using CRMSystem.Api.Data;
using CRMSystem.Api.Middleware;
using CRMSystem.Api.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text;

// Construtor App (Configs e Lista de Serviços).
var builder = WebApplication.CreateBuilder(args);


// Permite usar controllers
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Regista o AppDbContext com SQL Server, usando a connection string do appsettings.json.
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

//Adiciona serviço do Swagger
builder.Services.AddEndpointsApiExplorer();
//Adiciona botão "Authorize" pós implementação JWT
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Cola aqui só o token (sem a palavra Bearer)."
    });
    c.AddSecurityRequirement(doc => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", doc)] = new List<string>()
    });
});

//Adiciona serviço de hashing da Password
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
//Adiciona Serviço de Autenticação por JWT
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });

//Adiciona CORS

builder.Services.AddCors(options =>
{
    options.AddPolicy("WebClient", policy =>
        policy.WithOrigins("https://localhost:7032") // endereço do projeto Web 
              .AllowAnyHeader()
              .AllowAnyMethod());
});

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

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseHttpsRedirection();

app.UseCors("WebClient");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Liga a aplicação e fica à escuta de pedidos (só termina quando a app é parada).
app.Run();