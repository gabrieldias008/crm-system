# Componentes da interface

Nota curta sobre os componentes do redesign (ver `docs/spec-interface.md`). Os estilos estão em `CRMSystem.Web/wwwroot/css/site.css` e as interações em `wwwroot/js/site.js`.

## Partial views (`Views/Shared`)

| Partial | Model | Uso |
|---|---|---|
| `_Alerts` | (lê `TempData`) | Alertas de sucesso e erro; o layout mostra-os em todas as páginas |
| `_Breadcrumbs` | lista de `(Text, Href)` | Breadcrumbs; o último item é a página atual |
| `_StatusPill` | `(Text, Tone)` | Pill de estado; tons `success`, `error`, `warning`, `info`, `secondary`, `gray` |
| `_StagePill` | nome da fase | Pill de fase com as cores da secção 5 da spec |
| `_EmptyState` | `(Message, ActionText, ActionHref)` | Estado vazio, com ação opcional |
| `_SearchBox` | id da tabela | Campo de pesquisa que filtra as linhas da tabela no cliente (e os cards em `<id>-cards`, se existirem) |
| `_ContextMenu` | lista de `(Text, Url, Post, Confirm, Danger)` | Opções do menu de contexto de uma linha ou card, num `<template>`; `Post` gera um formulário com token antiforgery |
| `_PageHeader` | (lê `ViewData`) | Título, breadcrumbs e subtítulo da página; o layout acrescenta as ações |
| `_FieldError` | nome da propriedade | Erro de validação de um campo, em português |
| `_ValidationSummary` | (lê `ModelState`) | Resumo no topo do formulário: mensagens gerais e aviso para os campos com erro |
| `_ErrorText` | `(Field, Message)` | Traduz as mensagens de validação padrão do ASP.NET, que vêm em inglês dos ViewModels |

## Cabeçalho de página

O `_Layout` desenha o cabeçalho com o partial `_PageHeader` e a secção de ações, a partir do que cada View define:

- `ViewData["Title"]`: título (h1).
- `ViewData["Breadcrumbs"]`: lista de `(Text, Href)`, opcional.
- `ViewData["Subtitle"]`: texto por baixo do título, opcional.
- `@section PageActions { ... }`: botões à direita do título.
- `ViewData["HideHeader"] = true` e `ViewData["BodyClass"] = "page-auth"`: usados no Login.

## Classes CSS principais

- Botões: `btn` com `btn-primary`, `btn-secondary`, `btn-danger`, `btn-link` e o tamanho `btn-sm`.
- Formulários: `form-card`, `form-grid`, `form-field` (com `form-field--full`), `form-section-title`, `form-check`, `form-help`, `form-static`, `form-actions`, `inline-form`.
- Conteúdo: `card` (com `card--flush`), `card__header`, `grid--2`, `grid--4`, `kpi` (com `kpi--link` quando o cartão inteiro é ligação), `row-link` e `row-link__target` (linha de tabela clicável), `filter-bar`, `table-wrap`, `table`, `detail-list`, `list`, `empty-state`, `skeleton`.

## Comportamento em JavaScript

- `data-confirm="..."` num `<form>`: pede confirmação antes de o enviar.
- `data-loading-text="..."` num botão: texto mostrado enquanto o pedido decorre (por defeito "A guardar...").
- Ao submeter um formulário ou seguir uma ligação interna, o botão fica desativado e, se a página seguinte demorar mais de 300 ms, o `<main>` recebe `is-loading` e mostra o skeleton: blocos cinzentos a imitar o título, quatro KPIs e uma tabela (também a partir do login).
- Alertas com `data-autodismiss` fecham-se ao fim de 6 segundos; todos têm botão de fechar.
- Formulário devolvido com erros: o foco vai para o primeiro campo inválido.

## Gráfico do Dashboard

- `wwwroot/js/dashboard.js` desenha o pipeline com Chart.js 4.4.6 (CDN jsDelivr, versão fixa), só carregado no Dashboard.
- Os dados vêm do modelo, num `<script type="application/json" id="pipeline-data">`.
- As cores saem das variáveis CSS, com o mesmo mapeamento das pills de fase; a moeda é formatada em pt-PT.
- Enquanto o gráfico não é desenhado aparece um skeleton. Se o Chart.js não carregar, fica só a tabela, que tem os mesmos valores.
- Com `prefers-reduced-motion` o gráfico não anima.
- Os KPIs, as linhas da tabela do pipeline e as barras do gráfico são clicáveis e levam às listas: Em aberto para `/Opportunities?estado=abertas`, Ganho e cada fase para `/Opportunities?fase=<fase>`, Conversão para `/Opportunities`, Tarefas em atraso para `/Tasks?estado=em-atraso`.
- Estes filtros são aplicados nas Views de lista sobre os dados já devolvidos pela API (o controller não os conhece); mostram uma barra "A mostrar: ..." com "Limpar filtro" e um estado vazio próprio quando nada corresponde.

## Formulários e autocompletar

- `input`, `select`, `textarea` e `button` usam `font-family: inherit`; `:-webkit-autofill`, `:-webkit-autofill::first-line` e `:autofill` têm regras separadas com `!important` (um seletor desconhecido numa lista anularia a regra toda).
- Limite conhecido: enquanto o Chrome só mostra a sugestão de autocompletar (antes de qualquer clique na página), desenha o valor com a fonte do sistema e não deixa a página alterá-la, por segurança. Ao primeiro clique passa para a Inter.
- Password no login: `.password-field` com o botão `[data-password-toggle]` (ícone de olho, `aria-label="Mostrar password"`, `aria-pressed` alterna). Sem JavaScript o botão fica escondido.

## Oportunidades: Tabela e Cards

- Alternância `[data-view-switch]` com botões `aria-pressed`; os painéis têm `data-view-panel="tabela|cards"`. A escolha fica em `localStorage` (`vista-oportunidades`). Sem JavaScript só aparece a tabela.
- Kanban (`.kanban`): uma coluna por fase, pela ordem Novo, Contactado, Proposta, Negociação, Ganho, Perdido (mais alguma fase nova que venha da API), com contagem e total. Cada card tem título (ligação aos detalhes), empresa, valor e data de fecho prevista. Usa a mesma lista da tabela, por isso respeita os filtros `?fase=` e `?estado=`.

## Menu de contexto

- Linhas e cards com `data-context` abrem um menu (`role="menu"`) com o botão direito, `Shift+F10` ou a tecla de menu; os cards têm ainda o botão "Mais ações". Ctrl + botão direito mantém o menu do browser.
- Teclado: setas, Home/End para navegar, Enter para escolher, Esc fecha e devolve o foco, Tab fecha.
- As opções respeitam as mesmas permissões dos botões da linha. Atalhos por lista:
  - Oportunidades: ver detalhes, editar, nova tarefa (empresa e oportunidade pré-selecionadas), ver empresa, ver contacto, desativar.
  - Empresas: ver detalhes, editar, novo contacto, nova oportunidade, nova tarefa (empresa pré-selecionada), desativar.
  - Contactos: ver detalhes, editar, ver empresa, nova oportunidade (empresa e contacto pré-selecionados), nova tarefa, desativar.
  - Tarefas: ver detalhes, concluir, editar, ver empresa, ver oportunidade, apagar.
- O pré-preenchimento lê `companyId`, `contactId` e `opportunityId` da query string nas Views `Create`, só em GET.

## Responsivo

- Abaixo de 900px o menu colapsa e o pipeline passa a gráfico por cima da tabela.
- Abaixo de 720px as tabelas têm scroll horizontal com a primeira coluna fixa.
