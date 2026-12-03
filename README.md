# CRM System API

Backend RESTful de um CRM, desenvolvido com **ASP.NET Core (.NET 10)**, **Entity Framework Core** e **SQL Server**. Gere empresas, contactos, oportunidades de venda, interações e tarefas, com autenticação JWT, acesso por perfis e um dashboard com métricas comerciais.

> Parte de um projeto maior: um cliente Web (MVC) irá consumir esta API. *(em breve)*

![Visão geral do Swagger](docs/images/swagger-overview.png)

## Funcionalidades

- Autenticação JWT com dois perfis: **Gestor** e **Comercial**
- Acesso a dados por perfil: o Gestor vê tudo, o Comercial vê apenas os seus dados
- CRUD completo de Empresas, Contactos, Oportunidades, Interações, Tarefas, Áreas e Fases
- Eliminação lógica (`IsActive`) e filtro `includeInactive` restrito ao Gestor
- Dashboard com KPIs, pipeline, oportunidades a fechar, tarefas, atividade recente e desempenho por utilizador
- Gestão de utilizadores (listar, detalhe, ativar/desativar) para o Gestor
- Middleware global de tratamento de erros com resposta JSON consistente
- DTOs com validação, configuração de CORS e documentação Swagger/OpenAPI

## Tecnologias

| Área | Tecnologia |
|---|---|
| Framework | ASP.NET Core Web API (.NET 10) |
| Acesso a dados | Entity Framework Core (Code First, migrations) |
| Base de dados | SQL Server |
| Autenticação | JWT Bearer, hash de passwords |
| Documentação | Swagger / OpenAPI |

## Arquitetura

```
CRMSystem
├── Controllers      # Endpoints HTTP
├── DTOs             # Modelos de pedido/resposta (por funcionalidade)
├── Models           # Entidades do EF Core
├── Data             # DbContext e migrations
└── Middleware       # Tratamento global de exceções
```

## Base de dados

![Visão geral da base de dados](docs/images/database-overview.png)

Documentação detalhada de todas as tabelas, colunas e relações: [docs/modelo-de-dados.md](docs/modelo-de-dados.md).

## Visão geral da API

| Controller | Função | Acesso |
|---|---|---|
| `Auth` | Login, devolve um JWT | Público |
| `Companies` | Gerir empresas | Autenticado |
| `Contacts` | Gerir contactos | Autenticado |
| `Opportunities` | Gerir oportunidades de venda | Autenticado |
| `Interactions` | Registar chamadas, reuniões, emails | Autenticado |
| `InteractionTypes` | Tipos de interação | Autenticado |
| `Tasks` | Gerir tarefas | Autenticado |
| `Areas` | Áreas de negócio | Autenticado |
| `Stages` | Fases do pipeline | Autenticado |
| `Users` | Listar utilizadores, alterar estado | Apenas Gestor |
| `Dashboard` | Métricas comerciais | Autenticado (`ByUser`: apenas Gestor) |

Com a API a correr, abre `/swagger` para ver a lista completa e interativa de endpoints.

### Autenticação

Chama `POST /api/Auth/login`, copia o token e clica em **Authorize** no Swagger.

![Login](docs/images/swagger-login.jpeg)

### Regras de acesso

- **Gestor**: vê todas as empresas, oportunidades, interações e tarefas.
- **Comercial**: vê apenas os seus próprios dados.
- Um Gestor não pode desativar a sua própria conta.

### Dashboard

| Endpoint | Devolve |
|---|---|
| `GET /api/Dashboard/KPIs` | Valor em aberto, valor ganho, taxa de conversão, tarefas em atraso |
| `GET /api/Dashboard/Pipeline` | Número e valor total por fase |
| `GET /api/Dashboard/ClosingSoon` | Oportunidades prestes a fechar |
| `GET /api/Dashboard/MyTasks` | Tarefas pendentes |
| `GET /api/Dashboard/RecentActivity` | Últimas 5 interações |
| `GET /api/Dashboard/ByUser` | Desempenho por utilizador (apenas Gestor) |

Taxa de conversão = ganhas / (ganhas + perdidas) × 100, arredondada a 2 casas decimais.

![KPIs](docs/images/swagger-kpis.png)
![Pipeline](docs/images/swagger-pipeline.png)

### Tratamento de erros

As exceções não tratadas são apanhadas por um middleware global, registadas em log e devolvidas como:

```json
{ "message": "Ocorreu um erro inesperado. Tente novamente mais tarde." }
```

com o código HTTP `500`.

## Como executar

### Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (ou SQL Server Express)
- EF Core CLI: `dotnet tool install --global dotnet-ef`

### Configuração

```bash
git clone https://github.com/gabrieldias008/crm-system.git
cd crm-system/CRMSystem
```

1. Define a connection string em `appsettings.json` (`ConnectionStrings`).
2. Guarda a chave JWT com user secrets (nunca a faças commit):

```bash
dotnet user-secrets init
dotnet user-secrets set "Jwt:Key" "<uma-chave-secreta-longa-e-aleatoria>"
```

3. Cria a base de dados:

```bash
dotnet ef database update
```

4. Executa a API:

```bash
dotnet run
```

O Swagger fica disponível em `https://localhost:7043/swagger`.

## Limitações conhecidas

- O JWT de um utilizador desativado continua válido até expirar.
- Os ids das fases "ganha" e "perdida" estão fixos no código do dashboard.

## Roadmap

- [x] API REST com autenticação e perfis
- [x] Tratamento global de erros
- [x] Gestão de utilizadores
- [x] Dashboard
- [ ] Cliente Web (MVC)
- [ ] Paginação
- [ ] Refactor para camada de serviços
- [ ] Testes unitários (xUnit)

## Autor

**Gabriel Dias** — diaspessoal08@gmail.com
