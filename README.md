# CRM System

CRM B2B para gerir empresas, contactos, oportunidades de venda, interações e tarefas, com acesso por perfis (**Gestor** e **Comercial**) e um dashboard de métricas comerciais. É composto por duas aplicações ASP.NET Core (.NET 10): uma **API REST** e um **cliente Web MVC** que a consome.

## Estado atual

| Versão | Conteúdo |
|---|---|
| **v3.0** (atual) | API REST + cliente Web MVC com a **interface redesenhada** seguindo SDD (especificação em [docs/spec-interface.md](docs/spec-interface.md)) e **dados de demonstração** realistas |
| v2.0 | API REST + cliente Web MVC com interface mínima |
| v1.0 | API REST com autenticação, perfis e dashboard |

![Dashboard do Gestor (v3.0)](docs/images/v3-dashboard-gestor.png)

## Índice

1. [Estado atual](#estado-atual)
2. [Visão geral](#visão-geral)
3. [Parte 1: API](#parte-1-api)
4. [Parte 2: Web (MVC)](#parte-2-web-mvc)
5. [Capturas de ecrã](#capturas-de-ecrã)
6. [Como executar](#como-executar)
7. [Como foi construído](#como-foi-construído)
8. [Aprendizagens](#aprendizagens)
9. [Limitações conhecidas](#limitações-conhecidas)
10. [Roadmap](#roadmap)
11. [Vídeo de demonstração](#vídeo-de-demonstração)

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
├── docs/                  # Modelo de dados, especificação da interface e imagens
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
| **Dados por perfil** | O Gestor vê tudo, incluindo inativos; o Comercial vê os registos ativos e só edita os seus (ownership) |
| **CRUD** | Empresas, Contactos, Oportunidades, Interações (sem edição), Tarefas, Áreas e Fases |
| **Eliminação lógica** | Campo `IsActive`; o filtro `includeInactive` é exclusivo do Gestor |
| **Dashboard** | KPIs, pipeline, oportunidades a fechar, tarefas, atividade recente e desempenho por utilizador |
| **Utilizadores** | O Gestor lista e ativa/desativa contas (não pode desativar a sua) |
| **Robustez** | DTOs com validação, middleware global de erros, CORS, Swagger/OpenAPI |

### Endpoints

| Controller | Função | Acesso |
|---|---|---|
| `Auth` | Login, registo de utilizadores (Gestor), primeiro Gestor (setup), perfil e alterar password | Público (login e setup); restante autenticado |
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
| **Oportunidades** | Listar em tabela ou em Kanban (arrastar cards entre fases), detalhe, criar, editar, mudar de fase e desativar |
| **Tarefas** | Listar, detalhe, criar, editar, concluir e apagar |

### Permissões por perfil

As regras são impostas na API; a Web esconde o que o utilizador não pode fazer.

| Ação | Gestor | Comercial |
|---|---|---|
| Ver empresas, contactos e oportunidades ativos | Todos | Todos |
| Ver registos inativos | Sim | Não |
| Editar empresa, contacto ou oportunidade | Todos | Apenas os seus |
| Mudar a fase de uma oportunidade | Todas | Apenas as suas |
| Editar e concluir tarefas | Todas | Apenas as atribuídas a si |
| Desativar registos | Sim | Não |
| Atribuir tarefas a outro utilizador | Sim | Não (fica sempre sua) |
| Apagar tarefas | Sim | Não |
| Ver desempenho por utilizador | Sim | Não |

## Capturas de ecrã

### Interface redesenhada (v3.0)

| | |
|---|---|
| ![Login](docs/images/v3-login.png) | ![Dashboard do Gestor](docs/images/v3-dashboard-gestor.png) |
| Login com mostrar/esconder password | Dashboard do Gestor com KPIs, pipeline e desempenho por utilizador |
| ![Kanban](docs/images/v3-kanban.png) | ![Detalhe da oportunidade](docs/images/v3-opportunity-details.png) |
| Kanban de oportunidades com arrastar entre fases | Detalhe da oportunidade com mudança de fase |
| ![Menu de contexto](docs/images/v3-context-menu.png) | ![Empresas](docs/images/v3-empresas.png) |
| Menu de contexto nas linhas das listas (Tarefas) | Empresas vistas pela Comercial: vê todas, edita só as suas |
| ![Skeleton](docs/images/v3-skeleton.png) | ![Página 404](docs/images/v3-form-erros.png) |
| Estado de carregamento (skeleton) | Página de erro 404 |

### Interface mínima (v2.0)

| | | |
|---|---|---|
| ![Login](docs/images/web-login.png) | ![Dashboard do Gestor](docs/images/web-dashboard-gestor.png) | ![Detalhe da oportunidade](docs/images/web-opportunity-details.png) |
| Login | Dashboard do Gestor | Detalhe da oportunidade com mudança de fase |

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
| **Interface** (HTML, CSS e JavaScript das Views) | Versão mínima (v2.0) feita por mim. Na v3.0, redesenhada com **Claude Code** a partir de uma especificação, seguindo a metodologia **SDD (Spec-Driven Development)**. |

**Porquê esta divisão?** A minha stack principal é ASP.NET, C#, SQL Server, EF Core, MVC e APIs REST, e quis que este projeto mostrasse lógica, segurança e arquitetura escritas por mim. A interface foi a parte delegada à IA, com regras claras.

**Como foi feito o redesign (SDD):**

1. Escrevi uma **especificação** ([docs/spec-interface.md](docs/spec-interface.md)) com as páginas, os campos, as regras de permissões e o que não podia ser alterado.
2. O Claude Code implementou **apenas as Views** (HTML, CSS e JavaScript). Controllers, ViewModels e API ficaram a meu cargo.
3. Revi e testei o resultado contra a especificação, com os dois perfis e em vários tamanhos de ecrã. Os componentes reutilizáveis estão descritos em [docs/componentes-interface.md](docs/componentes-interface.md).

## Aprendizagens

| Tema | O que aprendi |
|---|---|
| **Autenticação ponta a ponta** | Do hash de passwords e da emissão do JWT na API até à Web, onde o token vai no cookie e o `JwtHandler` o anexa a cada pedido. Percebi como os claims (`NameIdentifier`, `Name`, `Role`) ligam o utilizador às permissões. |
| **API + Web separadas** | Cada funcionalidade nasce como endpoint e só depois como página. A API garante as regras; a Web traduz os códigos HTTP em comportamentos claros. |
| **Ownership** | Foi o que precisei de corrigir mais vezes (2 a 3 iterações). A regra deve ser definida **uma vez** e aplicada da mesma forma em todos os controllers. |
| **Planeamento** | Faria diferente: planear de antemão não só o modelo de dados, mas também os DTOs e os métodos de cada controller, para evitar retrabalho. |

## Limitações conhecidas

- Registos inativos continuam acessíveis ao Comercial por URL direto.
- O token JWT de um utilizador desativado continua válido até expirar.
- Os ids das fases Ganho e Perdido estão fixos no código do Dashboard.
- A data de fecho prevista de uma oportunidade aceita datas no passado.
- Os valores decimais só são aceites com vírgula (por exemplo, `3200,50`).
- As interações (chamadas, emails, reuniões) já têm API, mas ainda não têm páginas na interface; só aparecem na Atividade recente do Dashboard.
- Não é possível criar utilizadores pela interface.
- A lista de Tarefas mostra ao Comercial as tarefas de todos os utilizadores, embora só possa editar e concluir as suas.
- A API não verifica o dono da empresa ao criar oportunidades, tarefas e interações, por isso um Comercial pode criá-las em empresas de outros.
- Um Comercial pode reabrir oportunidades Ganhas ou Perdidas.
- Desativar um contacto principal não lhe retira o estatuto de principal.
- Não existe editar interações (só criar, listar e apagar, e apagar é só do Gestor).
- Não há testes automáticos nem camada de Services.

## Roadmap

| Versão | Foco | Itens |
|---|---|---|
| v3.1 | API e regras | Verificar `IsActive` a cada pedido, inativos com 403 para o Comercial, dono verificado ao criar, reatribuir responsável com oportunidades e tarefas abertas a acompanhar, histórico de fases e motivo de perda obrigatório, paginação, filtros e índices |
| v3.1 | Interface e extras | Interações na Web, criação de utilizadores, pesquisa global, tarefas ligadas a empresas e oportunidades, notas fixadas, previsão ponderada, exportar e importar CSV, auditoria, tags nas empresas, metas mensais, recuperar password |
| v3.2 | Qualidade | Camada de Services, testes unitários (xUnit), logging com Serilog, health check, Docker e CI |
| v4.0 | Deploy | Publicação em Azure |

## Vídeo de demonstração

*(em breve)*

## Autor

**Gabriel Dias** · diaspessoal08@gmail.com · [GitHub](https://github.com/gabrieldias008)
