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
| `_PageHeader` | (lê `ViewData`) | Título, breadcrumbs, subtítulo e etiquetas da página; o layout acrescenta as ações |
| `_FieldError` | nome da propriedade | Erro de validação de um campo, em português |
| `_ValidationSummary` | (lê `ModelState`) | Resumo no topo do formulário: mensagens gerais e aviso para os campos com erro |
| `_ErrorText` | `(Field, Message)` | Traduz as mensagens de validação padrão do ASP.NET, que vêm em inglês dos ViewModels |

## Cabeçalho de página

O `_Layout` desenha o cabeçalho com o partial `_PageHeader` e a secção de ações, a partir do que cada View define:

- `ViewData["Title"]`: título (h1).
- `ViewData["Breadcrumbs"]`: lista de `(Text, Href)`, opcional.
- `ViewData["Subtitle"]`: texto por baixo do título, opcional.
- `ViewData["HeaderStage"]`, `ViewData["HeaderStageLink"]` e `ViewData["HeaderPills"]` (lista de `(Text, Tone)`): etiqueta de fase, ligação "Mudar fase" e etiquetas de estado por baixo do título, opcionais.

### Páginas Editar

As quatro páginas Editar seguem o mesmo padrão: migalhas (lista, nome, Editar), título "Editar ...", etiquetas de estado, ação "Ver detalhes" no cabeçalho, caixas de estado em `.form-check-group` e rodapé "Guardar alterações" + "Cancelar".

- Empresas: Ativa/Inativa. Contactos: Ativo/Inativo e Principal. Oportunidades: fase, Ativa/Inativa e "Mudar fase" (leva a `Details#mudar-fase`). Tarefas: Concluída, Pendente ou Em atraso.
- A fase vem de `ViewBag.StageName` (Editar de oportunidade, também depois de um erro no POST) e o estado da tarefa de `ViewBag.IsCompleted`. O POST do Editar de tarefa não define `ViewBag.IsCompleted`, por isso depois de um erro a etiqueta não aparece.
- `@section PageActions { ... }`: botões à direita do título.
- `ViewData["HideHeader"] = true` e `ViewData["BodyClass"] = "page-auth"`: usados no Login.

## Classes CSS principais

- Botões: `btn` com `btn-primary`, `btn-secondary`, `btn-danger`, `btn-link` e o tamanho `btn-sm`.
- Formulários: `form-card`, `form-grid`, `form-field` (com `form-field--full`), `form-section-title`, `form-check`, `form-help`, `form-static`, `form-actions`, `inline-form`.
- Conteúdo: `card` (com `card--flush`), `card__header`, `grid--2`, `grid--4`, `kpi` (com `kpi--link` quando o cartão inteiro é ligação), `row-link` e `row-link__target` (linha de tabela clicável), `filter-bar`, `table-wrap`, `table`, `detail-list`, `list`, `empty-state`, `skeleton`.

## Comportamento em JavaScript

- `data-confirm="..."` num `<form>`: pede confirmação antes de o enviar. O atributo só existe quando há pergunta (no `_ContextMenu`, `Confirm` nulo não gera atributo).
- Textos de desativação: dizem que o registo fica marcado como inativo e deixa de aparecer nos formulários e nas listas dos comerciais (nas oportunidades, também no Dashboard). Não prometem reativação, porque a interface não a tem.
- `data-loading-text="..."` num botão: texto mostrado enquanto o pedido decorre (por defeito "A guardar...").
- Ao submeter um formulário ou seguir uma ligação interna, o botão fica desativado e, se a página seguinte demorar mais de 300 ms, o `<main>` recebe `is-loading` e mostra o skeleton: blocos cinzentos a imitar o título, quatro KPIs e uma tabela (também a partir do login).
- Alertas com `data-autodismiss` fecham-se ao fim de 6 segundos; todos têm botão de fechar.
- Os alertas criados no cliente (Kanban) ficam numa pilha fixa no canto inferior direito (`.alert-stack`), sem empurrar o conteúdo: no máximo 3 visíveis (o mais antigo sai quando entra o quarto), os de sucesso fecham-se ao fim de 6 segundos e os de erro ao fim de 10. Cada alerta tem uma chave (`fase-{id}`); um novo alerta da mesma oportunidade substitui o anterior.
- Formulário devolvido com erros: o foco vai para o primeiro campo inválido.

## Gráfico do Dashboard

- `wwwroot/js/dashboard.js` desenha o pipeline com Chart.js 4.4.6 (CDN jsDelivr, versão fixa), só carregado no Dashboard.
- Os dados vêm do modelo, num `<script type="application/json" id="pipeline-data">`.
- As cores saem das variáveis CSS, com o mesmo mapeamento das pills de fase; a moeda é formatada em pt-PT.
- Enquanto o gráfico não é desenhado aparece um skeleton. Se o Chart.js não carregar, fica só a tabela, que tem os mesmos valores.
- Com `prefers-reduced-motion` o gráfico não anima.
- Os KPIs, as linhas da tabela do pipeline e as barras do gráfico são clicáveis e levam às listas: Em aberto para `/Opportunities?estado=abertas`, Ganho e cada fase para `/Opportunities?fase=<fase>`, Conversão para `/Opportunities`, Tarefas em atraso para `/Tasks?estado=em-atraso`.
- Estes filtros são aplicados nas Views de lista sobre os dados já devolvidos pela API (o controller não os conhece); mostram uma barra "A mostrar: ..." com "Limpar filtro" e, quando nada corresponde, o estado vazio "Nenhuma tarefa/oportunidade corresponde ao filtro." com o botão "Limpar filtro" (mesmo que a lista sem filtro também esteja vazia).

## Dropdowns dependentes

- `select[data-filter-by][data-filter-map]`: mostra só as opções ligadas ao valor do campo `data-filter-by`, segundo o JSON (`[{contactId, companyId}]`) no `<script type="application/json">` indicado em `data-filter-map`. As opções sem valor ("Sem contacto") ficam sempre; se a opção escolhida deixar de corresponder, volta a "Sem contacto".
- Usado em `Opportunities/Create` com `ViewBag.ContactCompanies`. No Editar a empresa não muda e o controller já só envia os contactos dela. Os formulários de tarefa não têm contacto.

## Página de erro

- `Views/Home/StatusCode.cshtml`, mostrada pelo `UseStatusCodePagesWithReExecute`: código em grande, título (400, 401, 403, 404, 5xx), `ViewBag.Message` e "Voltar ao início", no layout normal.
- Limites: o `HomeController` tem `[Authorize]`, por isso sem sessão um erro leva ao login. Num POST recusado pelo antiforgery a reexecução continua a ser POST e é recusada outra vez, por isso o 400 sai em branco.

## Antiforgery

- O `Program.cs` valida o token em todos os POST. Os formulários com `asp-action` recebem-no do tag helper; o `_ContextMenu` usa `@Html.AntiForgeryToken()`; o Kanban envia `__RequestVerificationToken` no corpo do `fetch`.

## Formulários e autocompletar

- `input`, `select`, `textarea` e `button` usam `font-family: inherit`; `:-webkit-autofill`, `:-webkit-autofill::first-line` e `:autofill` têm regras separadas com `!important` (um seletor desconhecido numa lista anularia a regra toda).
- Limite conhecido: enquanto o Chrome só mostra a sugestão de autocompletar (antes de qualquer clique na página), desenha o valor com a fonte do sistema e não deixa a página alterá-la, por segurança. Ao primeiro clique passa para a Inter.
- Campo Valor das oportunidades: dica "Usa vírgula, ex.: 3200,50" (`.form-help` ligada por `aria-describedby`). Em `Create` o campo abre vazio em vez de "0,00" (o texto escrito juntava-se ao valor pré-preenchido); depois de um erro mostra o valor tal como foi escrito. O ponto decimal continua a ser recusado pelo servidor.
- Password no login: `.password-field` com o botão `[data-password-toggle]` (ícone de olho, `aria-label="Mostrar password"`, `aria-pressed` alterna). Sem JavaScript o botão fica escondido.

## Oportunidades: Tabela e Cards

- Alternância `[data-view-switch]` com botões `aria-pressed`; os painéis têm `data-view-panel="tabela|cards"`. A escolha fica em `localStorage` (`vista-oportunidades`). Sem JavaScript só aparece a tabela.
- Kanban (`.kanban`): só oportunidades ativas (a tabela continua a mostrar as inativas marcadas). Colunas de 280px fixos, com scroll só horizontal no quadro. Título (3 linhas), empresa e notas (2 linhas) partem em qualquer ponto (`overflow-wrap: anywhere`) e terminam com reticências. Uma coluna por fase, pela ordem Novo, Contactado, Proposta, Negociação, Ganho, Perdido (mais alguma fase nova que venha da API), com contagem e total com duas casas decimais (`N2`, "16 500,50 €", o mesmo formato dos cards, do Dashboard e das listas), que o `site.js` recalcula com `Intl.NumberFormat("pt-PT")` e soma em cêntimos a partir de `data-amount` quando a pesquisa esconde cards (colunas sem resultados mostram "Nenhum resultado nesta fase"). Cada card tem título (ligação aos detalhes), empresa, valor e data de fecho prevista. Usa a mesma lista da tabela, por isso respeita os filtros `?fase=` e `?estado=`.

## Mudar de fase no Kanban

- Arrastar com o rato: só os cards que o utilizador pode editar têm `draggable="true"` (num atributo `data-*` o Razor não remove o valor nulo, por isso não serve de marca). A coluna de destino fica tracejada.
- Teclado e menu: "Mover para..." (cards e linhas da tabela) troca as opções do menu pela lista das outras fases. Sem JavaScript, a ligação leva ao formulário de fase dos detalhes (`#mudar-fase`).
- O card muda logo de coluna e o `site.js` envia por `fetch` um POST a `/Opportunities/ChangeStage/{id}` (a ação do botão "Atualizar fase"), com `stageId` e `__RequestVerificationToken` no corpo. A ação responde com um redirect para os detalhes; o alerta de sucesso ou de erro do TempData nessa página diz o resultado.
- Se o servidor recusar ou não houver ligação, o card volta à posição original e aparece um alerta com o motivo. Contadores e totais das colunas, a etiqueta de fase na tabela e as ligações "Editar" acompanham a mudança.
- As colunas e os ids das fases vêm de `ViewBag.Stages` (ordenadas por `Position`, `data-stage-id` em cada coluna), por isso aparecem também as fases vazias. Se a API não devolver fases, as colunas saem das oportunidades recebidas e não há arrastar nem "Mover para...".
- O quadro traz o seu próprio token (`@Html.AntiForgeryToken()`); um 400 do servidor mostra "O pedido foi recusado por segurança".

## Menu de contexto

- Linhas e cards com `data-context` abrem um menu (`role="menu"`) com o botão direito, `Shift+F10` ou a tecla de menu; os cards têm ainda o botão "Mais ações". Ctrl + botão direito mantém o menu do browser.
- Teclado: setas, Home/End para navegar, Enter para escolher, Esc fecha e devolve o foco, Tab fecha.
- As opções respeitam as mesmas permissões dos botões da linha. Atalhos por lista:
  - Oportunidades: ver detalhes, editar, mover para (só quem pode editar e oportunidades ativas), nova tarefa (empresa e oportunidade pré-selecionadas), ver empresa, ver contacto, desativar.
  - Empresas: ver detalhes, editar, novo contacto (só Gestor ou dono da empresa, porque a API recusa os outros), nova oportunidade, nova tarefa (empresa pré-selecionada), desativar.
  - Contactos: ver detalhes, editar, ver empresa, nova oportunidade (empresa e contacto pré-selecionados), nova tarefa, desativar.
  - Tarefas: ver detalhes, concluir, editar, ver empresa, ver oportunidade, apagar.
- O pré-preenchimento lê `companyId`, `contactId` e `opportunityId` da query string nas Views `Create`, só em GET.

## Responsivo

- Abaixo de 900px o menu colapsa e o pipeline passa a gráfico por cima da tabela.
- Abaixo de 720px as tabelas têm scroll horizontal com a primeira coluna fixa.
- `.table-wrap`, `.table-scroll` e `.kanban-card` têm `position: relative` para que o texto `visually-hidden` (absoluto) fique preso ao contentor e não crie scroll horizontal na página.
