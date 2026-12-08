# Especificação da interface (Web MVC)

> Documento de especificação (SDD) para o redesign das Views do `CRMSystem.Web`. A implementação deve seguir este documento; em caso de dúvida, não improvisar: registar a dúvida e usar a opção mais simples que cumpra os critérios de aceitação.

## 1. Objetivo

Substituir a interface mínima (HTML sem estilo) por uma interface profissional, sóbria e consistente para um CRM B2B, mantendo **exatamente** o comportamento, as rotas e as regras de permissões que já existem e estão testados.

**Resultado esperado:** o utilizador percebe de imediato onde está, o que pode fazer e o estado de cada registo; as páginas têm hierarquia visual clara, estados vazios e de erro bem tratados, e o Dashboard apresenta indicadores e gráficos legíveis.

## 2. Âmbito

### Dentro do âmbito
- Views Razor (`.cshtml`) de: Login, Dashboard, Empresas, Contactos, Oportunidades e Tarefas (Index, Details, Create, Edit).
- `_Layout.cshtml` e partial views reutilizáveis (componentes).
- CSS em `wwwroot/css/` (ficheiro próprio com variáveis) e JavaScript em `wwwroot/js/`.
- Gráficos do Dashboard com Chart.js.

### Fora do âmbito (NÃO alterar)
- **Controllers, ViewModels, `Program.cs`, Handlers e todo o projeto `CRMSystem.API`.**
- Rotas, nomes de ações, nomes dos campos dos formulários e valores enviados.
- Lógica de autenticação e de permissões (a API continua a ser a barreira).
- Novas funcionalidades (Kanban com drag and drop, Notas e Interações, paginação). Estão no roadmap.

### Restrições obrigatórias
1. Não renomear nem remover `asp-for`, `asp-action`, `asp-controller`, `asp-route-*` nem `name` de campos. Podem mudar os elementos HTML à volta, a ordem visual e as classes.
2. Manter os `ViewBag` usados pelas Views: `Areas`, `Companies`, `Contacts`, `Opportunities`, `Users`, `Stages`, e `TempData["Success"]` / `TempData["Error"]`.
3. Manter os formulários com `method="post"` (o token anti-CSRF do Razor continua a ser gerado pelos tag helpers) e os botões de ação como `<form>` POST (ex.: Desativar, Concluir, Apagar).
4. Manter as verificações de perfil já existentes nas Views (`User.IsInRole("Gestor")` e comparação com o id do utilizador). Só mudam o aspeto, nunca as regras.
5. Sem emojis em lado nenhum da interface.
6. Texto da interface em **português de Portugal**.

## 3. Contexto técnico

- ASP.NET Core MVC (.NET 10), Razor, Bootstrap 5 já incluído em `wwwroot/lib`.
- A Web consome a API; não há acesso a base de dados na Web.
- O utilizador autenticado tem os claims `NameIdentifier` (id), `Name` (nome) e `Role` (`Gestor` ou `Comercial`).
- Views atuais: `Views/{Companies,Contacts,Opportunities,Tasks,Dashboard,Account,Home,Shared}`. Cada módulo tem Index, Details, Create e Edit.

### Modelos de dados (campos usados nas Views)
| Módulo | Campos principais |
|---|---|
| Empresa | `CompanyName`, `AreaName`, `OwnerName`, `OwnerId`, `City`, `Email`, `PhoneNumber`, `Website`, `StreetAddress`, `PostalCode`, `Country`, `IsActive`, `CreatedAt` |
| Contacto | `FullName`, `CompanyName`, `CompanyOwnerId`, `JobTitle`, `Email`, `PhoneNumber`, `IsPrimary`, `IsActive` |
| Oportunidade | `Title`, `CompanyName`, `ContactName`, `OwnerName`, `OwnerId`, `StageName`, `Amount`, `ExpectedCloseDate`, `ClosedAt`, `Notes`, `IsActive` |
| Tarefa | `Title`, `Description`, `DueDate`, `AssignedToName`, `AssignedToId`, `CompanyName`, `OpportunityTitle`, `IsCompleted`, `CompletedAt` |
| Dashboard | `Kpis` (`OpenAmount`, `WonAmount`, `ConversionRate`, `OverdueTasks`), `Pipeline`, `ClosingSoon`, `MyTasks`, `RecentActivity`, `ByUser` (nulo para o Comercial) |

## 4. Sistema de design

### 4.1 Direção visual
Sóbria, profissional e com muito espaço em branco. **Um único acento** (azul-marinho), neutros frios, bordas finas, sombras leves e densidade compacta dentro de cartões e tabelas.

**O que retirar de cada referência:**
| Referência | Aproveitar | Não aproveitar |
|---|---|---|
| **Attio** (base do layout) | Fundo branco, tipografia sóbria, raios de 10px em botões e inputs, 7px em etiquetas, 11 a 14px em cartões, bordas de 1px, sombras muito leves com tom azul-marinho, botão primário escuro, abas com sublinhado, peso 500 como peso base de UI | Serif de citações, banner de promoção, gradientes |
| **Relate** (CRM) | Pontos de estado de 4 a 6px, cartões do pipeline com cabeçalho (ponto + nome + contagem + valor), valores monetários em destaque, densidade compacta, secções com 80px de intervalo | Gradientes e vidro fosco (glassmorphism), botões em pílula |
| **monday.com** | Apenas as **etiquetas de estado** (pills pequenas com fundo tingido e texto escuro) e a pilha de avatares, se vier a ser útil | Pastéis, botões muito redondos (160px), gradientes, cartões coloridos |

### 4.2 Cores (variáveis CSS)
```css
:root {
  /* Marca */
  --color-primary: #101C2C;      /* Midnight Navy: botão primário, títulos, topo/barra lateral */
  --color-secondary: #293D55;    /* Slate Navy: hover do primário, texto secundário forte */
  --color-accent: #A9BBD0;       /* Steel Blue: fundos suaves, bordas de foco, selecionado. NUNCA como texto sobre branco */

  /* Neutros */
  --color-white: #FFFFFF;
  --color-ivory: #F8F7F4;        /* fundo da página */
  --color-gray-100: #EEF0F2;     /* fundos de grupo, cabeçalho de tabela */
  --color-gray-200: #DCE2E8;     /* bordas e divisórias */
  --color-gray-400: #A0A7B0;     /* placeholders, ícones desativados */
  --color-gray-600: #525B66;     /* texto secundário */
  --color-ink: #17191D;          /* texto principal */

  /* Semânticas */
  --color-success: #26856A;
  --color-error: #C45151;
  --color-warning: #C28B39;
  --color-info: #477DA8;
}
```
Regras de cor:
- Texto principal `--color-ink`; secundário `--color-gray-600`; títulos `--color-primary`.
- Fundo da página `--color-ivory`; cartões e tabelas `--color-white`.
- Estados usam as cores semânticas num **ponto** ou numa **pill** (fundo claro derivado da cor a ~12% de opacidade e texto na cor escura da própria semântica). Nunca texto `--color-warning` sobre branco sem fundo tingido, por falta de contraste.
- Contraste mínimo de texto: 4.5:1 (AA).

### 4.3 Tipografia
- Família: **Inter** (local ou Google Fonts), com `font-feature-settings: "ss03" on` se disponível; *fallback*: `system-ui, sans-serif`.
- Pesos: 400, 500 (peso por defeito de UI, botões e navegação) e 600 (títulos).

| Papel | Tamanho | Peso | Altura de linha | Tracking |
|---|---|---|---|---|
| Título de página (h1) | 28px | 600 | 1.2 | -0.02em |
| Título de secção (h2) | 20px | 600 | 1.3 | -0.01em |
| Subtítulo de cartão (h3) | 16px | 600 | 1.4 | 0 |
| Corpo | 14px | 500 | 1.5 | 0 |
| Corpo pequeno e etiquetas | 12px a 13px | 500 | 1.4 | 0 |
| Número de KPI | 32px | 600 | 1.1 | -0.02em |

### 4.4 Espaçamento, raios, sombras e layout
- Unidade base 4px; escala: 4, 8, 12, 16, 24, 32, 48, 80.
- Largura máxima do conteúdo: 1200px; intervalo entre secções: 32px (dentro da app) e 48px no Dashboard.
- Padding de cartão: 24px; células de tabela: 12px 16px.
- Raios: botões e inputs **10px**; etiquetas/pills **7px**; cartões **12px**; sem cantos retos em elementos interativos.
- Sombras (tom azul-marinho, muito leves):
  - cartão: `0 2px 3px -2px rgba(16,28,44,.10), 0 4px 6px -2px rgba(16,28,44,.04)`
  - cartão elevado/hover: `0 2px 6px rgba(16,28,44,.06), 0 6px 20px -2px rgba(16,28,44,.08)`
  - anel de foco: `0 0 0 4px rgba(169,187,208,.5)`
- Bordas: `1px solid var(--color-gray-200)`.
- Transições: `150ms ease` em cor, fundo, borda e sombra. Sem animações de entrada.

## 5. Componentes (partial views reutilizáveis)

Criar em `Views/Shared/Components/` (ou `Views/Shared/` como partials) e reutilizar em todas as páginas.

| Componente | Especificação |
|---|---|
| **Layout (`_Layout`)** | Barra de topo branca com borda inferior; logótipo/nome à esquerda; ligações (Dashboard, Empresas, Contactos, Oportunidades, Tarefas) com item ativo sublinhado a 2px `--color-primary`; à direita nome do utilizador, perfil e botão "Sair" (POST). Remover as ligações "Home" e "Privacy". |
| **Botão primário** | Fundo `--color-primary`, texto branco, 10px de raio, altura 40px, peso 500; hover `--color-secondary`; foco com anel. Uma única ação primária por ecrã. |
| **Botão secundário** | Fundo branco, borda `--color-gray-200`, texto `--color-ink`; hover fundo `--color-gray-100`. |
| **Botão de perigo** | Igual ao secundário, mas texto e borda `--color-error`; hover fundo tingido de erro. Usado em Desativar e Apagar. |
| **Botão de texto/ligação** | Sem fundo nem borda, texto `--color-primary`, sublinhado no hover. |
| **Campo de formulário** | Etiqueta acima (13px, 500), input com 40px de altura, borda `--color-gray-200`, 10px de raio, placeholder `--color-gray-400`; foco com borda `--color-primary` e anel; erro com borda `--color-error` e mensagem de validação por baixo. |
| **Formulário** | Cartão branco, grelha de 2 colunas em ecrã largo (1 em móvel), ações no fim (Guardar primário à esquerda, Cancelar secundário). Resumo de validação no topo em alerta de erro. |
| **Tabela** | Cartão com bordas, cabeçalho em `--color-gray-100` (12px, 600, maiúsculas não), linhas com borda inferior, hover com fundo `--color-ivory`, primeira coluna como ligação. Coluna "Ações" alinhada à direita. Moeda alinhada à direita. |
| **Pill de estado** | 12px, peso 500, padding 2px 8px, 7px de raio, ponto de 6px à esquerda. Ver mapeamento abaixo. |
| **Alerta (TempData)** | Faixa no topo do conteúdo: Success (verde), Error (vermelho), com fundo tingido, borda esquerda de 3px e botão de fechar. Substitui os `<p>` atuais. |
| **Cartão** | Fundo branco, borda 1px, 12px de raio, sombra de cartão, padding 24px. |
| **Cartão de KPI** | Rótulo (13px, `--color-gray-600`), valor (32px, 600), opcionalmente um ponto de cor. |
| **Skeleton (carregamento)** | Blocos cinzentos arredondados (`--color-gray-100`, raio de 10px) com animação suave de brilho (shimmer: gradiente que se desloca da esquerda para a direita, 1,5s, em ciclo, apenas `--color-gray-100` e `--color-gray-200`). Variantes: linha de texto, título, cartão de KPI, linha de tabela e área de gráfico. Respeitar `prefers-reduced-motion` (sem animação, só o bloco cinzento). |
| **Estado vazio** | Cartão com texto curto ("Sem tarefas pendentes.") e, quando fizer sentido, ligação para criar. |
| **Cabeçalho de página** | Título h1 à esquerda e ação primária ("Nova empresa") à direita; breadcrumbs opcionais nas páginas de detalhe. |
| **Lista de detalhe (`dl`)** | Grelha de 2 colunas: rótulo (13px, cinza) e valor; secções agrupadas em cartões. |

**Mapeamento das pills de estado**
| Estado | Cor |
|---|---|
| Fase Novo | `--color-info` |
| Fase Contactado | `--color-gray-600` |
| Fase Proposta | `--color-warning` |
| Fase Negociação | `--color-secondary` |
| Fase Ganho / Ativa / Concluída | `--color-success` |
| Fase Perdido / Inativa / em atraso | `--color-error` |

## 6. Copywriting e microcopy

O texto faz parte da interface. Deve ser claro, curto e consistente, em **português de Portugal**.

### 6.1 Tom de voz
- **Profissional e direto**, sem gíria e sem exclamações. Tratamento por "tu" implícito (verbos no imperativo ou infinitivo), sem "você".
- Frases curtas, voz ativa, uma ideia por mensagem. Dizer o que aconteceu e o que fazer a seguir.
- Sem emojis, sem maiúsculas para gritar e sem jargão técnico (nunca mostrar "401", "403" ou "exceção" ao utilizador).

### 6.2 Regras de escrita
| Elemento | Regra | Exemplo |
|---|---|---|
| **Botões** | Verbo + objeto, no infinitivo; o botão primário diz exatamente o que faz | "Guardar empresa", "Criar tarefa", "Atualizar fase" |
| **Títulos de página** | Substantivo, sem pontuação final | "Oportunidades", "Nova tarefa" |
| **Rótulos de campos** | Substantivo curto; indicar "(opcional)" quando for o caso | "Contacto (opcional)" |
| **Placeholders** | Exemplo de formato, nunca repetem o rótulo | "nome@empresa.pt" |
| **Ações destrutivas** | Dizer o que se perde e se é reversível | "Desativar esta empresa? Fica marcada como inativa e deixa de aparecer nos formulários e nas listas dos comerciais." |
| **Datas** | `dd/MM/yyyy` e `dd/MM/yyyy HH:mm`; prazos em atraso com o texto "Em atraso" | "10/12/2026" |
| **Valores** | Formato português, símbolo depois do valor com espaço | "2 500,00 €" |
| **Vazios** | Explicar e oferecer a próxima ação | "Ainda não tens tarefas. Cria a primeira." |

### 6.3 Vocabulário (usar sempre os mesmos termos)
Empresa, Contacto, Oportunidade, Tarefa, Fase, Responsável, Prazo, Valor, Fecho previsto, Ativa/Inativa, Gestor, Comercial. Não alternar com sinónimos (por exemplo, não usar "Cliente" ou "Negócio" para Empresa ou Oportunidade).

### 6.4 Mensagens padrão
| Situação | Texto |
|---|---|
| Criado | "Empresa criada com sucesso." (substituir pelo objeto) |
| Editado | "Alterações guardadas." |
| Desativado | "Empresa desativada." |
| Fase atualizada | "Fase atualizada com sucesso." |
| Tarefa concluída | "Tarefa concluída." |
| Sem permissão | "Não tens permissão para esta ação. Só o responsável ou um Gestor a pode fazer." |
| Não encontrado | "Não encontrámos este registo. Pode ter sido removido." |
| Erro genérico | "Não foi possível concluir a ação. Tenta novamente dentro de instantes." |
| Sessão expirada | "A tua sessão expirou. Inicia sessão novamente." |
| Login inválido | "Email ou password incorretos." |
| Campo obrigatório | "Preenche este campo." |

As mensagens que já existem nos controllers (`TempData`, `ModelState`) **não se alteram** (fora do âmbito); a spec define o texto das mensagens geradas pelas Views, dos estados vazios, dos rótulos e dos textos de ajuda.

## 7. Princípios de UX

1. **Clareza antes de decoração:** cada ecrã tem um propósito e uma ação principal evidente.
2. **Hierarquia visual:** título de página, ação primária, conteúdo, ações secundárias, por esta ordem de peso. Máximo de uma ação primária por ecrã.
3. **Consistência:** o mesmo padrão em todos os módulos (listas, detalhes, formulários, ações). Quem aprende um módulo sabe usar os outros.
4. **Feedback imediato:** toda a ação mostra o resultado (alerta de sucesso ou erro) e o estado do botão ao submeter (desativado com texto "A guardar..." para evitar duplo envio).
5. **Prevenção de erros:** confirmação nas ações destrutivas, campos com o tipo certo (`date`, `email`, `tel`), valores por defeito úteis (responsável = utilizador atual, prazo = hoje).
6. **Estados completos:** cada lista e página tem estado normal, vazio, de erro e de carregamento.
7. **Ações no contexto:** as ações aparecem junto ao registo a que se referem e só quando o utilizador as pode fazer (as indisponíveis ficam escondidas, não desativadas).
8. **Reconhecimento em vez de memória:** rótulos sempre visíveis (não só placeholders), pills de estado com texto, ligações entre registos relacionados (empresa, contacto, oportunidade).
9. **Densidade compacta e legível:** muita informação por ecrã sem apertar; espaço em branco para agrupar, não para encher.
10. **Orientação:** breadcrumbs nas páginas de detalhe e edição ("Empresas / Empresa Teste / Editar"), item ativo no menu, e "Voltar à lista" sempre disponível.

### 7.1 Fluxos principais (devem ser possíveis em poucos cliques)
| Fluxo | Passos |
|---|---|
| Registar uma oportunidade | Oportunidades, "Nova oportunidade", preencher, "Guardar oportunidade", volta à lista com alerta |
| Avançar uma oportunidade | Abrir a oportunidade, escolher a fase, "Atualizar fase" |
| Concluir uma tarefa | Dashboard ou lista de tarefas, "Concluir" (um clique, sem abrir o detalhe) |
| Perceber o estado do negócio | Dashboard na primeira página após o login |

### 7.2 Formulários
- Uma coluna em móvel, duas em ecrã largo; campos relacionados agrupados com um subtítulo (por exemplo "Contactos da empresa", "Morada").
- Obrigatórios identificados de forma consistente; erros por baixo do campo, em texto, e foco no primeiro campo com erro.
- Ordem lógica (do mais importante para o menos) e botão primário à esquerda das ações do formulário.

### 7.3 Tabelas e listas
- Colunas por ordem de importância; a primeira é sempre a ligação para o detalhe.
- Ordenação por clique no cabeçalho é desejável (opcional); pesquisa de texto no topo.
- Muitas colunas: em móvel, scroll horizontal com a primeira coluna fixa, ou colunas secundárias escondidas.

### 7.4 Dashboard
- Responde a três perguntas: "Como estou?" (KPIs), "O que fazer a seguir?" (a fechar em breve e minhas tarefas) e "O que aconteceu?" (atividade recente).
- Os números têm contexto (rótulo claro e unidade); um valor a vermelho exige sempre uma ação possível (por exemplo, ligação às tarefas em atraso).
- Os gráficos têm título, legenda e valores acessíveis em texto (a tabela ao lado), nunca só cor.

## 8. Páginas

Para cada página mantêm-se os dados e as ações que já existem; muda só a apresentação.

### 8.1 Login
Página centrada, sem barra de navegação completa: cartão com título, campos Email e Password, botão "Entrar" e mensagem de erro do `asp-validation-summary` em alerta.

### 8.2 Dashboard
1. **Linha de KPIs** (4 cartões): Em aberto, Ganho (valores em euros, 2 casas decimais), Conversão (%), Tarefas em atraso (número; ponto vermelho se > 0).
2. **Pipeline:** gráfico de barras horizontais (Chart.js) por fase com o total em euros, com a legenda do número de oportunidades; ao lado ou abaixo, tabela compacta com Fase, Nº e Total.
3. **A fechar em breve:** tabela com ligação para a oportunidade, empresa, pill de fase, valor e data de fecho.
4. **As minhas tarefas:** lista de tarefas pendentes com prazo (em vermelho se já passou) e ligação ao detalhe.
5. **Atividade recente:** lista cronológica com tipo (pill), empresa, utilizador, data e resumo.
6. **Desempenho por utilizador:** tabela (e barra de valor ganho) **só quando `Model.ByUser != null`** (Gestor).

Os dados dos gráficos são lidos do modelo na própria View (`@Json.Serialize(Model.Pipeline)` dentro de um `<script>`), sem alterar controllers.

### 8.3 Empresas, Contactos, Oportunidades e Tarefas
Mesma estrutura nos quatro módulos:
- **Index:** cabeçalho de página com ação primária "Nova ...", tabela com colunas atuais, pills de estado e ações por linha (Editar, Desativar/Concluir/Apagar). Campo de pesquisa por texto no topo da tabela (filtro no cliente, JavaScript). Estado vazio quando não há registos.
- **Details:** cartão(s) com a lista de detalhe, pills de estado e ações no cabeçalho. Em Oportunidades, o formulário "Mudar de fase" num cartão próprio; em Tarefas, "Concluir" visível só quando aplicável.
- **Create e Edit:** formulário conforme o componente; campos opcionais identificados; para datas, `type="date"`.

**Particularidades a preservar**
- Oportunidades: no Create/Edit o campo Contacto é opcional e tem de ser da empresa escolhida; checkbox "Ativa" só para o Gestor (hidden para os outros); Details mostra "Fechada em" quando existe.
- Tarefas: campo "Responsável" (dropdown de utilizadores ativos) **só para o Gestor**; para o Comercial mantém-se o campo escondido; empresa e oportunidade opcionais.
- Contactos: checkbox "Contacto principal" e mensagem de erro de unicidade vinda da API.
- Empresas: Editar apenas para o Gestor ou dono; Desativar apenas para o Gestor.

## 9. Permissões (apenas visuais; a API é a barreira)

| Elemento | Gestor | Comercial |
|---|---|---|
| Editar empresa, contacto, oportunidade | Sempre | Só se for o dono |
| Desativar | Sim | Escondido |
| Concluir tarefa | Sempre | Só nas suas |
| Apagar tarefa | Sim | Escondido |
| Dropdown "Responsável" (tarefas) | Visível | Escondido (campo oculto) |
| Checkbox "Ativa" (oportunidades) | Visível | Oculto |
| Desempenho por utilizador | Visível | Não existe |

## 10. Interações em JavaScript (simples, sem frameworks)
- Confirmação antes de **Desativar** e **Apagar** (`confirm` ou modal simples).
- Pesquisa/filtro de texto nas tabelas (filtro no cliente).
- Fecho dos alertas (botão fechar; desaparecem sozinhos ao fim de 6 segundos os de sucesso).
- Menu responsivo (colapsa em ecrãs estreitos).
- Gráficos do Dashboard com Chart.js (cores das variáveis CSS).
- **Skeleton:** (1) nas áreas dos gráficos do Dashboard, o skeleton aparece até o Chart.js desenhar o gráfico; (2) ao clicar numa ligação interna ou submeter um formulário, a área de conteúdo mostra skeletons (cabeçalho, linhas de tabela ou cartões, conforme a página) até a nova página carregar, e o botão submetido passa a "A guardar..." e fica desativado. Implementação simples: uma classe `is-loading` no `<main>` e blocos `.skeleton` em CSS; sem bibliotecas.
- Sem dependências de build (sem npm obrigatório): bibliotecas em `wwwroot/lib` ou CDN com versão fixada.

## 11. Responsivo e acessibilidade
- Funcional a partir de 360px de largura; tabelas com scroll horizontal em móvel.
- Navegação por teclado completa e foco sempre visível.
- Etiquetas associadas a todos os campos; `aria-label` em ícones sem texto; `role="alert"` nos alertas.
- Não depender só da cor para transmitir estado (pill tem sempre texto).

## 12. Critérios de aceitação

O redesign só está concluído quando **todos** forem verdadeiros:

**Integridade**
1. O projeto compila sem erros e **nenhum ficheiro** de `CRMSystem.API`, `Controllers`, `Models` (ViewModels) ou `Program.cs` foi alterado (verificar em `git diff`).
2. Todos os fluxos existentes continuam a funcionar: login, listar, ver, criar, editar, desativar, mudar de fase, concluir e apagar.

**Perfis**
3. Como **Marta**: não vejo Desativar, Apagar nem "Desempenho por utilizador"; só vejo Editar/Concluir nos meus registos; na criação de tarefas não vejo a escolha de responsável.
4. Como **Gabriel**: vejo todas as ações, a dropdown de responsável e o "Desempenho por utilizador".

**Visual**
5. Todas as cores vêm das variáveis da secção 4.2; não há cores soltas no HTML.
6. Tipografia Inter nos tamanhos da secção 4.3; sem emojis.
7. Existem estados vazios, mensagens de sucesso/erro em alertas e foco visível em todos os controlos.
8. O Dashboard mostra 4 KPIs e um gráfico de pipeline com os dados reais; os números coincidem com os da versão anterior.
9. Funciona em 360px, 768px e 1280px sem sobreposições.

**Qualidade**
10. Componentes repetidos (botões, pills, alertas, cabeçalho de página, tabela) estão em partial views reutilizadas, não copiados.
11. Contraste mínimo AA nos textos.

**Copywriting e UX**
12. Todo o texto novo está em português de Portugal, sem emojis e com o vocabulário da secção 6.3.
13. Os botões seguem "verbo + objeto" e a ação primária de cada ecrã é única e evidente.
14. Existem breadcrumbs nas páginas de detalhe e edição, estados vazios com próxima ação e confirmação nas ações destrutivas.
15. Ao submeter um formulário o botão fica desativado ("A guardar...") e há sempre mensagem de sucesso ou erro visível.
16. Existe o componente skeleton (blocos cinzentos com animação suave) e é mostrado nos gráficos do Dashboard e durante a navegação entre páginas; com `prefers-reduced-motion` não anima.

## 13. Plano de implementação (ordem sugerida)

1. **Fundações:** `wwwroot/css/site.css` com as variáveis, tipografia e componentes base; fonte Inter; novo `_Layout`.
2. **Componentes:** partials de alerta, cabeçalho de página, pill de estado, botões e estado vazio.
3. **Login e Dashboard** (com Chart.js).
4. **Empresas**, depois **Contactos**, **Oportunidades** e **Tarefas**, validando cada módulo com os critérios 2 a 4 antes de passar ao seguinte.
5. **Revisão final:** responsivo, acessibilidade, critérios 1 e 5 a 16.

Cada passo termina com um commit pequeno e uma mensagem em português de Portugal.

## 14. Entregáveis
- CSS e JS em `wwwroot/`, Views e partials atualizadas, e uma nota curta em `docs/` a listar os componentes criados.
- Nenhuma alteração fora de `CRMSystem.Web/Views`, `wwwroot` e `docs`.
