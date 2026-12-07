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
| `_SearchBox` | id da tabela | Campo de pesquisa que filtra as linhas da tabela no cliente |

## Cabeçalho de página

O `_Layout` desenha o cabeçalho a partir do que cada View define:

- `ViewData["Title"]`: título (h1).
- `ViewData["Breadcrumbs"]`: lista de `(Text, Href)`, opcional.
- `ViewData["Subtitle"]`: texto por baixo do título, opcional.
- `@section PageActions { ... }`: botões à direita do título.
- `ViewData["HideHeader"] = true` e `ViewData["BodyClass"] = "page-auth"`: usados no Login.

## Classes CSS principais

- Botões: `btn` com `btn-primary`, `btn-secondary`, `btn-danger`, `btn-link` e o tamanho `btn-sm`.
- Formulários: `form-card`, `form-grid`, `form-field` (com `form-field--full`), `form-section-title`, `form-check`, `form-help`, `form-static`, `form-actions`, `inline-form`.
- Conteúdo: `card` (com `card--flush`), `card__header`, `grid--2`, `grid--4`, `kpi`, `table-wrap`, `table`, `detail-list`, `list`, `empty-state`, `skeleton`.

## Comportamento em JavaScript

- `data-confirm="..."` num `<form>`: pede confirmação antes de o enviar.
- `data-loading-text="..."` num botão: texto mostrado enquanto o pedido decorre (por defeito "A guardar...").
- Ao submeter um formulário ou seguir uma ligação interna, o botão fica desativado e, ao fim de 200 ms, o `<main>` recebe `is-loading` e mostra o skeleton.
- Alertas com `data-autodismiss` fecham-se ao fim de 6 segundos; todos têm botão de fechar.
