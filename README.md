# CRM System

![.NET](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?logo=microsoftsqlserver&logoColor=white)
![JWT](https://img.shields.io/badge/Auth-JWT-000000?logo=jsonwebtokens&logoColor=white)
![Estado](https://img.shields.io/badge/estado-em%20desenvolvimento-orange)

CRM para gerir empresas, contactos, oportunidades de venda, interações e tarefas, com acesso por perfis (**Gestor** e **Comercial**) e um dashboard de métricas comerciais. É composto por duas aplicações ASP.NET Core (.NET 10): uma **API REST** e um **cliente Web MVC** que a consome.

> [!NOTE]
> **Estado atual:** a lógica (API e Web em C#) está completa e testada. A interface está na **versão mínima, antes do redesign**: as Views vão ser redesenhadas com IA (ver [Como foi construído](#como-foi-construído)). As capturas deste README mostram essa versão mínima.

![Dashboard do Gestor](docs/images/web-dashboard-gestor.png)

## Índice

1. [Visão geral](#visão-geral)
2. [Parte 1: API](#parte-1-api)
3. [Parte 2: Web (MVC)](#parte-2-web-mvc)
4. [Como executar](#como-executar)
5. [Como foi construído](#como-foi-construído)
6. [Aprendizagens](#aprendizagens)
7. [Limitações e roadmap](#limitações-e-roadmap)

## Visão geral

```mermaid
flowchart LR
    U[Utilizador] --> W[CRMSystem.Web<br/>ASP.NET Core MVC]
    W -- HttpClient + JWT --> A[CRMSystem.API<br/>ASP.NET Core Web API]
    A -- EF Core --> D[(SQL Server)]
```

| Projeto | Responsabilidade | Tecnologias |
|---|---|---|
| `CRMSystem.API` | Regras de negócio, permissões, acesso a dados, autenticação | ASP.NET Core Web API, EF Core, SQL Server, JWT, Swagger |
| `CRMSystem.Web` | Páginas e interação com o utilizador; nunca acede à base de dados | ASP.NET Core MVC, `IHttpClientFactory`, cookie auth |

```
crm-system
├── docs/                  # Modelo de dados e imagens
└── CRMSystem
    ├── CRMSystem.API      # Controllers, DTOs, Models, Data, Middleware
    └── CRMSystem.Web      # Controllers, ViewModels, Views, Handlers
```

## Parte 1: API

API REST que concentra **todas** as regras do sistema. A Web limita-se a consumi-la.

### O que faz

| Área | Descrição |
|---|---|
| **Autenticação** | Login com JWT e hash de passwords; dois perfis (Gestor e Comercial) |
| **Dados por perfil** | O Gestor vê tudo; o Comercial vê apenas o que é seu (ownership) |
| **CRUD** | Empresas, Contactos, Oportunidades, Interações, Tarefas, Áreas e Fases |
| **Eliminação lógica** | Campo `IsActive`; o filtro `includeInactive` é exclusivo do Gestor |
| **Dashboard** | KPIs, pipeline, oportunidades a fechar, tarefas, atividade recente e desempenho por utilizador |
| **Utilizadores** | O Gestor lista e ativa/desativa contas (não pode desativar a sua) |
| **Robustez** | DTOs com validação, middleware global de erros, CORS, Swagger/OpenAPI |

### Endpoints

| Controller | Função | Acesso |
|---|---|---|
| `Auth` | Login, devolve um JWT | Público |
| `Companies` | Gerir empresas | Autenticado |
| `Contacts` | Gerir contactos (um contacto principal por empresa) | Autenticado |
| `Opportunities` | Gerir oportunidades e mudar de fase | Autenticado |
| `Interactions` / `InteractionTypes` | Registar chamadas, reuniões e emails | Autenticado |
| `Tasks` | Gerir e concluir tarefas | Autenticado |
| `Areas` / `Stages` | Áreas de negócio e fases do pipeline | Autenticado |
| `Users` | Listar utilizadores, alterar estado | Apenas Gestor |
| `Dashboard` | Métricas comerciais (`ByUser`: apenas Gestor) | Autenticado |

Com a API a executar, abre `/swagger` para a lista interativa. Para testar, faz `POST /api/Auth/login`, copia o token e clica em **Authorize**.

![Visão geral do Swagger](docs/images/swagger-overview.png)
![Login no Swagger](docs/images/swagger-login.jpeg)

### Dashboard

| Endpoint | Devolve |
|---|---|
| `GET /api/Dashboard/KPIs` | Valor em aberto, valor ganho, taxa de conversão, tarefas em atraso |
| `GET /api/Dashboard/Pipeline` | Número e valor total por fase |
| `GET /api/Dashboard/ClosingSoon` | Oportunidades prestes a fechar |
| `GET /api/Dashboard/MyTasks` | Tarefas pendentes do utilizador |
| `GET /api/Dashboard/RecentActivity` | Últimas 5 interações |
| `GET /api/Dashboard/ByUser` | Desempenho por utilizador (apenas Gestor) |

Taxa de conversão = ganhas / (ganhas + perdidas) × 100, arredondada a 2 casas decimais.

![KPIs](docs/images/swagger-kpis.png)
![Pipeline](docs/images/swagger-pipeline.png)

### Base de dados

Modelo com 10 tabelas e relações restritivas (`Restrict`), criado com EF Core Code First e migrations.

![Visão geral da base de dados](docs/images/database-overview.png)

Documentação de todas as tabelas, colunas e relações: [docs/modelo-de-dados.md](docs/modelo-de-dados.md).

### Tratamento de erros

As exceções não tratadas são apanhadas por um middleware global, registadas em log e devolvidas com o código `500` e uma resposta JSON consistente:

```json
{ "message": "Ocorreu um erro inesperado. Tente novamente mais tarde." }
```

## Parte 2: Web (MVC)

Aplicação MVC que consome a API por `HttpClient`. Não tem acesso direto à base de dados: tudo passa pela API, que continua a ser a única barreira de segurança. A Web apenas adapta o que mostra a cada perfil.

![Login](docs/images/web-login.png)

### Autenticação

O utilizador entra com um cookie ASP.NET, e o JWT devolvido pela API fica guardado **dentro do cookie**. Um `DelegatingHandler` (`JwtHandler`) lê o token e anexa-o a cada pedido à API.

```mermaid
sequenceDiagram
    participant B as Browser
    participant W as Web (MVC)
    participant A as API
    B->>W: Login (email, password)
    W->>A: POST /api/Auth/login
    A-->>W: JWT + validade
    W-->>B: Cookie (com o JWT e os claims)
    B->>W: Pedido a uma página
    W->>A: Pedido + Bearer token (JwtHandler)
    A-->>W: Dados
    W-->>B: Página
```

Se a API responder **401** (sessão expirada ou token inválido), a Web termina a sessão e volta ao login. Os códigos **403**, **404** e **400** são convertidos em mensagens claras para o utilizador.

### Páginas

| Página | O que permite |
|---|---|
| **Dashboard** | Indicadores, pipeline, oportunidades a fechar, tarefas, atividade recente e desempenho por utilizador (Gestor) |
| **Empresas** | Listar, ver detalhe, criar, editar e desativar |
| **Contactos** | Listar, ver detalhe, criar, editar e desativar; contacto principal único por empresa |
| **Oportunidades** | Listar, detalhe, criar, editar, mudar de fase e desativar |
| **Tarefas** | Listar, detalhe, criar, editar, concluir e apagar |

![Oportunidade com mudança de fase](docs/images/web-opportunity-details.png)

### Permissões por perfil

As regras são impostas na API; a Web esconde o que o utilizador não pode fazer.

| Ação | Gestor | Comercial |
|---|---|---|
| Ver empresas, oportunidades e tarefas | Todas | Apenas as suas |
| Editar empresa, contacto ou oportunidade | Todas | Apenas as suas |
| Mudar a fase de uma oportunidade | Todas | Apenas as suas |
| Desativar registos | Sim | Não |
| Atribuir tarefas a outro utilizador | Sim | Não (fica sempre sua) |
| Apagar tarefas | Sim | Não |
| Ver desempenho por utilizador | Sim | Não |

## Como executar

**Pré-requisitos:** [.NET 10 SDK](https://dotnet.microsoft.com/download), SQL Server (ou Express) e a EF Core CLI (`dotnet tool install --global dotnet-ef`).

### 1. API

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

### 2. Web

Noutro terminal:

```bash
cd crm-system/CRMSystem/CRMSystem.Web
dotnet run
```

O endereço da API está em `appsettings.json` (`API:BaseUrl`, por defeito `https://localhost:7043/`) e é validado ao arrancar. A Web fica em `https://localhost:7032`. Cria um Gestor e um Comercial pela API para poderes entrar.

> No Visual Studio, podes definir **vários projetos de arranque** (API e Web) para executar os dois em simultâneo.

## Como foi construído

| Parte | Como |
|---|---|
| **Back-end** (modelo de dados, API, controllers e lógica da Web em C#) | Escrito por mim, funcionalidade a funcionalidade. Cada uma foi **testada manualmente** (Swagger na API, browser na Web, com utilizadores de perfis diferentes) antes de seguir para a próxima. |
| **Interface** (HTML, CSS e JavaScript das Views) | Versão mínima feita por mim. O redesign será feito com IA (Claude Code), seguindo a metodologia **SDD (Spec-Driven Development)**. |

**Porquê uma interface mínima?** A minha stack principal é ASP.NET, C#, SQL Server, EF Core, MVC e APIs REST, e quis que este projeto mostrasse lógica, segurança e arquitetura, não design. O resultado é um produto já funcional e testado, com as Views prontas a serem melhoradas.

**Como vai ser o redesign (SDD):**

1. Escrevo uma **especificação** com as páginas, os campos, as regras de permissões e o que não pode ser alterado.
2. A IA implementa **apenas as Views**. Controllers, ViewModels e API não mudam.
3. Reviso e testo o resultado contra a especificação.

## Aprendizagens

| Tema | O que aprendi |
|---|---|
| **Autenticação ponta a ponta** | Do hash de passwords e da emissão do JWT na API até à Web, onde o token vai no cookie e o `JwtHandler` o anexa a cada pedido. Percebi como os claims (`NameIdentifier`, `Name`, `Role`) ligam o utilizador às permissões. |
| **API + Web separadas** | Cada funcionalidade nasce como endpoint e só depois como página. A API garante as regras; a Web traduz os códigos HTTP em comportamentos claros. |
| **Ownership** | Foi o que precisei de corrigir mais vezes (2 a 3 iterações). A regra deve ser definida **uma vez** e aplicada da mesma forma em todos os controllers. |
| **Planeamento** | Faria diferente: planear de antemão não só o modelo de dados, mas também os DTOs e os métodos de cada controller, para evitar retrabalho. |

## Limitações e roadmap

**Limitações conhecidas**

- O JWT de um utilizador desativado continua válido até expirar.
- Os ids das fases "ganha" e "perdida" estão fixos no código do dashboard.
- A Web não permite trocar o contacto principal num só passo (a API garante que só existe um por empresa).

**Roadmap**

| | Item |
|---|---|
| ✅ | API REST com autenticação, perfis, dashboard e tratamento global de erros |
| ✅ | Cliente Web (MVC): login, Empresas, Contactos, Oportunidades, Tarefas e Dashboard |
| ⏳ | Redesign da interface (HTML, CSS, gráficos e widgets) com IA, seguindo SDD |
| ⏳ | Notas e histórico de interações na Web |
| ⏳ | Paginação, camada de serviços e testes unitários (xUnit) |
| 🎯 | Docker, CI/CD e deploy na AWS |
| 🎯 | TypeScript, e mais profundidade em HTML, CSS e React, nos próximos projetos de portefólio |

## Demo

Vídeo curto a mostrar a aplicação a funcionar: *(em breve, depois do redesign)*

## Autor

**Gabriel Dias** · diaspessoal08@gmail.com · [GitHub](https://github.com/gabrieldias008)
