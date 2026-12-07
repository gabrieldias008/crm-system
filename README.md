# CRM System

CRM completo em **ASP.NET Core (.NET 10)**, dividido em duas aplicações: uma **API REST** (Entity Framework Core, SQL Server, JWT) e um **cliente Web MVC** que a consome por `HttpClient`. Gere empresas, contactos, oportunidades de venda, interações e tarefas, com acesso por perfis (Gestor e Comercial) e um dashboard de métricas comerciais.

> **Estado atual:** a lógica (API e Web em C#) está completa. A interface está na **versão mínima, antes do redesign**: as Views em HTML simples vão ser redesenhadas com IA (ver [Como foi construído](#como-foi-construído)). As capturas abaixo mostram esta versão mínima.

![Dashboard do Gestor](docs/images/web-dashboard-gestor.png)

## Estrutura da solução

```
crm-system
└── CRMSystem
    ├── CRMSystem.API   # Web API: controllers, EF Core, SQL Server, JWT
    └── CRMSystem.Web   # Cliente MVC: controllers, ViewModels, Views
```

A Web não acede à base de dados: todas as operações passam pela API. A API aplica as regras de negócio e de permissões, e a Web adapta a interface ao perfil do utilizador.

## Funcionalidades

**API**
- Autenticação JWT com dois perfis: **Gestor** e **Comercial**
- Acesso por perfil: o Gestor vê tudo, o Comercial vê apenas os seus dados
- CRUD de Empresas, Contactos, Oportunidades, Interações, Tarefas, Áreas e Fases
- Eliminação lógica (`IsActive`) e filtro `includeInactive` restrito ao Gestor
- Dashboard com KPIs, pipeline, oportunidades a fechar, tarefas, atividade recente e desempenho por utilizador
- Gestão de utilizadores para o Gestor
- Middleware global de erros, DTOs com validação, CORS e Swagger/OpenAPI

**Web (MVC)**
- Login por cookie de autenticação ASP.NET, com o JWT guardado dentro do cookie
- `JwtHandler` (`DelegatingHandler`) que anexa o token a todos os pedidos à API
- Sessão expirada ou token inválido (401) termina a sessão e volta ao login
- Páginas de **Empresas**, **Contactos**, **Oportunidades** e **Tarefas** (listar, detalhe, criar, editar) e **Dashboard**
- Botões e campos adaptados ao perfil (ex.: só o Gestor desativa registos ou atribui tarefas a outros)
- Erros da API (403, 404, 400) convertidos em mensagens claras para o utilizador

![Login](docs/images/web-login.png)

## Permissões por perfil

| Ação | Gestor | Comercial |
|---|---|---|
| Ver empresas, oportunidades e tarefas | Todas | Apenas as suas |
| Editar empresa, contacto ou oportunidade | Todas | Apenas as suas |
| Desativar registos | Sim | Não |
| Mudar a fase de uma oportunidade | Todas | Apenas as suas |
| Atribuir tarefas a outro utilizador | Sim | Não (a tarefa fica sempre sua) |
| Apagar tarefas | Sim | Não |
| Ver desempenho por utilizador | Sim | Não |

As regras são impostas na API (a Web nunca é a única barreira); a Web apenas esconde o que o utilizador não pode fazer.

![Oportunidade com mudança de fase](docs/images/web-opportunity-details.png)

## Tecnologias

| Área | Tecnologia |
|---|---|
| Framework | ASP.NET Core Web API e MVC (.NET 10) |
| Acesso a dados | Entity Framework Core (Code First, migrations) |
| Base de dados | SQL Server |
| Autenticação | JWT Bearer, hash de passwords, cookie auth na Web |
| Comunicação Web → API | `IHttpClientFactory`, `DelegatingHandler` |
| Documentação | Swagger / OpenAPI |

## Base de dados

![Visão geral da base de dados](docs/images/database-overview.png)

Documentação detalhada de todas as tabelas, colunas e relações: [docs/modelo-de-dados.md](docs/modelo-de-dados.md).

## API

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

Com a API a correr, abre `/swagger` para ver a lista interativa de endpoints. Para testar: `POST /api/Auth/login`, copia o token e clica em **Authorize**.

![Visão geral do Swagger](docs/images/swagger-overview.png)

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

### Tratamento de erros

As exceções não tratadas são apanhadas por um middleware global, registadas em log e devolvidas como `{ "message": "Ocorreu um erro inesperado. Tente novamente mais tarde." }` com o código `500`.

## Como executar

### Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (ou SQL Server Express)
- EF Core CLI: `dotnet tool install --global dotnet-ef`

### 1. Clonar e configurar a API

```bash
git clone https://github.com/gabrieldias008/crm-system.git
cd crm-system/CRMSystem/CRMSystem.API
```

1. Define a connection string em `appsettings.json` (`ConnectionStrings`).
2. Guarda a chave JWT com user secrets (nunca a faças commit):

```bash
dotnet user-secrets init
dotnet user-secrets set "Jwt:Key" "<uma-chave-secreta-longa-e-aleatoria>"
```

3. Cria a base de dados e arranca a API:

```bash
dotnet ef database update
dotnet run
```

O Swagger fica em `https://localhost:7043/swagger`.

### 2. Arrancar a Web

Noutro terminal:

```bash
cd crm-system/CRMSystem/CRMSystem.Web
dotnet run
```

O endereço da API está em `appsettings.json` (`API:BaseUrl`, por defeito `https://localhost:7043/`); a aplicação valida-o ao arrancar. A Web fica em `https://localhost:7032`. Cria os utilizadores (um Gestor e um Comercial) pela API para poderes entrar.

> Em Visual Studio, podes definir **vários projetos de arranque** (API e Web) para correr os dois em simultâneo.

## Como foi construído

Este projeto faz parte do meu portefólio como developer back-end .NET em início de carreira.

- **Escrito por mim, passo a passo:** modelo de dados, API (autenticação, permissões, validações, erros) e a parte C# da Web (controllers, `HttpClient`, autenticação por cookie, tratamento de erros). Usei o Claude como mentor, para explicar conceitos e rever o meu código, mas fui eu a escrever e a testar cada funcionalidade.
- **Interface mínima de propósito:** as Views estão em HTML simples, sem estilo. A minha stack principal é ASP.NET, C#, SQL Server, EF Core, MVC e APIs REST, e quis que o foco do projeto fosse a lógica, a segurança e a arquitetura, não o design.
- **Design com IA, mais tarde:** o HTML, o CSS e o JavaScript das Views vão ser refeitos com apoio de IA (Claude Code), seguindo uma especificação escrita por mim (páginas, campos, permissões por perfil). Os controllers, os ViewModels e a API não mudam; a IA só toca nas Views. Vou rever e testar o resultado.
- **Porquê:** quero ter já um produto funcional e bem estruturado, e voltar ao front-end com calma (HTML, CSS, TypeScript e React) depois de aprofundar o back-end e a infraestrutura.

### O que vem a seguir

Prioridades de aprendizagem: **Docker e Kubernetes**, **TypeScript**, **CI/CD** e **AWS** (deploy deste projeto). Depois, mais profundidade em HTML, CSS, bibliotecas de design e frameworks como React.

## Aprendizagens

- **Autenticação ponta a ponta:** do hash de passwords e da emissão do JWT na API até à Web, onde o token vai dentro de um cookie e um `DelegatingHandler` (`JwtHandler`) o anexa a cada pedido. Aprendi como os claims (`NameIdentifier`, `Name`, `Role`) ligam o utilizador autenticado às regras de permissões.
- **Separar API e Web:** cada funcionalidade nasce como endpoint e só depois como página. A API garante as regras; a Web converte os códigos HTTP (401, 403, 404, 400) em comportamentos e mensagens claras.
- **Ownership e permissões por perfil:** foi a parte que precisei de corrigir mais vezes (2 a 3 iterações) até ficar coerente entre todas as entidades. Aprendi que a regra tem de ser definida **uma vez** e aplicada da mesma forma em todos os controllers.
- **O que faria diferente:** planearia de antemão não só o modelo de dados, mas também a estrutura dos DTOs e os métodos de cada controller, para evitar retrabalho.

## Limitações conhecidas

- O JWT de um utilizador desativado continua válido até expirar.
- Os ids das fases "ganha" e "perdida" estão fixos no código do dashboard.
- O contacto principal (`IsPrimary`) é único por empresa na API, mas a Web não permite trocar de principal num só passo.
- A interface Web é uma versão mínima (HTML sem estilo); o design, os gráficos e os widgets do dashboard estão previstos.

## Roadmap

- [x] API REST com autenticação e perfis
- [x] Tratamento global de erros
- [x] Gestão de utilizadores
- [x] Dashboard (API)
- [x] Cliente Web (MVC): login, Empresas, Contactos, Oportunidades, Tarefas e Dashboard
- [ ] Interface: design, CSS, gráficos e widgets
- [ ] Notas e histórico de interações na Web
- [ ] Paginação
- [ ] Refactor para camada de serviços
- [ ] Testes unitários (xUnit)

## Demo

Vídeo curto a mostrar a aplicação a funcionar: *(em breve, depois do redesign da interface)*

## Autor

**Gabriel Dias** — diaspessoal08@gmail.com
