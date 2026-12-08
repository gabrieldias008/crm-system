(function () {
    "use strict";

    var main = document.querySelector(".app-main");
    var loadingTimer = null;

    // Abre e fecha o menu em ecrãs estreitos.
    var topbar = document.querySelector("[data-topbar]");
    var toggle = document.querySelector("[data-nav-toggle]");

    if (topbar && toggle) {
        var setOpen = function (open) {
            topbar.classList.toggle("is-open", open);
            toggle.setAttribute("aria-expanded", String(open));
            toggle.setAttribute("aria-label", open ? "Fechar menu" : "Abrir menu");
        };

        toggle.addEventListener("click", function () {
            setOpen(!topbar.classList.contains("is-open"));
        });

        document.addEventListener("keydown", function (event) {
            if (event.key === "Escape" && topbar.classList.contains("is-open")) {
                setOpen(false);
                toggle.focus();
            }
        });
    }

    // Alertas: botão de fechar e fecho automático dos de sucesso.
    var closeAlert = function (alert) {
        if (alert && alert.parentNode) {
            alert.parentNode.removeChild(alert);
        }
    };

    document.addEventListener("click", function (event) {
        var button = event.target.closest("[data-alert-close]");
        if (button) {
            closeAlert(button.closest(".alert"));
        }
    });

    document.querySelectorAll(".alert[data-autodismiss]").forEach(function (alert) {
        setTimeout(function () { closeAlert(alert); }, 6000);
    });

    // Mostrar/ocultar password: botão de alternância com aria-pressed, o rótulo fica igual.
    document.querySelectorAll("[data-password-toggle]").forEach(function (button) {
        var input = document.getElementById(button.getAttribute("aria-controls"));
        if (!input) {
            return;
        }
        button.hidden = false;
        button.setAttribute("aria-pressed", "false");
        button.addEventListener("click", function () {
            var show = input.type === "password";
            input.type = show ? "text" : "password";
            button.setAttribute("aria-pressed", String(show));
        });
    });

    // Formulário devolvido com erros: foco no primeiro campo inválido.
    var firstInvalid = document.querySelector(".input-validation-error");
    if (firstInvalid) {
        firstInvalid.focus();
    }

    // Skeleton só ao fim de 300 ms, para não piscar quando a página seguinte chega depressa.
    var startLoading = function () {
        if (!main) {
            return;
        }
        clearTimeout(loadingTimer);
        loadingTimer = setTimeout(function () {
            main.classList.add("is-loading");
            main.setAttribute("aria-busy", "true");
        }, 300);
    };

    var stopLoading = function () {
        clearTimeout(loadingTimer);
        if (main) {
            main.classList.remove("is-loading");
            main.removeAttribute("aria-busy");
        }
        document.querySelectorAll("[data-original-text]").forEach(function (button) {
            button.disabled = false;
            button.textContent = button.getAttribute("data-original-text");
            button.removeAttribute("data-original-text");
        });
    };

    // Formulários: confirmação nas ações destrutivas, depois botão "A guardar..." e skeleton.
    document.addEventListener("submit", function (event) {
        var form = event.target;

        if (event.defaultPrevented) {
            return;
        }

        var message = form.getAttribute("data-confirm");
        if (message && !window.confirm(message)) {
            event.preventDefault();
            return;
        }

        var button = event.submitter || form.querySelector("[type='submit']");
        if (button && !button.hasAttribute("data-original-text")) {
            button.setAttribute("data-original-text", button.textContent);
            button.textContent = button.getAttribute("data-loading-text") || "A guardar...";
            // Desativado no ciclo seguinte para não cortar o envio do formulário
            setTimeout(function () { button.disabled = true; }, 0);
        }

        startLoading();
    });

    // Ligações internas: skeleton enquanto a página seguinte carrega.
    document.addEventListener("click", function (event) {
        var link = event.target.closest("a[href]");

        if (!link || event.defaultPrevented || event.button !== 0 ||
            event.metaKey || event.ctrlKey || event.shiftKey || event.altKey ||
            link.target || link.hasAttribute("download") || link.origin !== window.location.origin) {
            return;
        }

        var samePage = link.pathname === window.location.pathname && link.search === window.location.search;
        if (samePage && link.hash) {
            return;
        }

        startLoading();
    });

    // Ao voltar atrás o browser pode repor a página tal como ficou: limpar o estado de carregamento.
    window.addEventListener("pageshow", stopLoading);

    // Kanban: número e total de cada coluna contam só os cards visíveis.
    // Duas casas e milhares agrupados também com 4 dígitos, como os cards e o servidor ("2 500,50").
    var euros = new Intl.NumberFormat("pt-PT", { minimumFractionDigits: 2, maximumFractionDigits: 2, useGrouping: "always" });

    var updateKanbanTotals = function (board) {
        board.querySelectorAll("[data-kanban-column]").forEach(function (column) {
            var cards = column.querySelectorAll("[data-filter-item]");
            var visible = Array.prototype.filter.call(cards, function (card) {
                return !card.hidden;
            });
            var empty = column.querySelector("[data-kanban-empty]");
            if (empty) {
                empty.hidden = cards.length > 0;
            }
            // Soma em cêntimos para evitar erros de vírgula flutuante (0,1 + 0,2)
            var total = visible.reduce(function (sum, card) {
                return sum + Math.round((parseFloat(card.getAttribute("data-amount")) || 0) * 100);
            }, 0) / 100;
            var count = column.querySelector("[data-kanban-count]");
            var sum = column.querySelector("[data-kanban-total]");
            var noResults = column.querySelector("[data-kanban-no-results]");
            if (count) {
                count.textContent = visible.length;
            }
            if (sum) {
                sum.textContent = euros.format(total);
            }
            if (noResults) {
                noResults.hidden = cards.length === 0 || visible.length > 0;
            }
        });
    };

    // Filtro de texto nas tabelas: esconde as linhas que não contêm o texto pesquisado.
    document.querySelectorAll("[data-table-filter]").forEach(function (input) {
        var table = document.getElementById(input.getAttribute("data-table-filter"));
        if (!table || !table.tBodies.length) {
            return;
        }

        var body = table.tBodies[0];
        var rows = Array.prototype.slice.call(body.rows);
        var columns = table.tHead ? table.tHead.rows[0].cells.length : 1;

        var emptyRow = document.createElement("tr");
        emptyRow.className = "table__no-results";
        emptyRow.hidden = true;
        var cell = document.createElement("td");
        cell.colSpan = columns;
        cell.textContent = "Nenhum resultado para esta pesquisa.";
        emptyRow.appendChild(cell);
        body.appendChild(emptyRow);

        input.addEventListener("input", function () {
            var term = input.value.trim().toLocaleLowerCase("pt-PT");
            var visible = 0;

            rows.forEach(function (row) {
                var match = row.textContent.toLocaleLowerCase("pt-PT").indexOf(term) !== -1;
                row.hidden = !match;
                if (match) {
                    visible++;
                }
            });

            emptyRow.hidden = visible > 0;

            // A mesma pesquisa filtra a vista de cards, se existir
            var cards = document.getElementById(table.id + "-cards");
            if (cards) {
                cards.querySelectorAll("[data-filter-item]").forEach(function (card) {
                    card.hidden = card.textContent.toLocaleLowerCase("pt-PT").indexOf(term) === -1;
                });
                updateKanbanTotals(cards);
            }
        });
    });

    // Alternância Tabela/Cards; a escolha fica guardada neste browser.
    document.querySelectorAll("[data-view-switch]").forEach(function (group) {
        var key = "vista-" + group.getAttribute("data-view-switch");
        var buttons = group.querySelectorAll("[data-view]");
        var container = group.closest(".stack") || document;

        var show = function (view) {
            buttons.forEach(function (button) {
                button.setAttribute("aria-pressed", String(button.getAttribute("data-view") === view));
            });
            container.querySelectorAll("[data-view-panel]").forEach(function (panel) {
                panel.hidden = panel.getAttribute("data-view-panel") !== view;
            });
        };

        var saved = null;
        try { saved = localStorage.getItem(key); } catch (e) { saved = null; }

        group.hidden = false;
        show(saved === "cards" ? "cards" : "tabela");

        buttons.forEach(function (button) {
            button.addEventListener("click", function () {
                var view = button.getAttribute("data-view");
                show(view);
                try { localStorage.setItem(key, view); } catch (e) { /* sem armazenamento: só não fica guardado */ }
            });
        });
    });

    // Menu de contexto nas linhas e cards: botão direito, Shift+F10, tecla de menu ou botão "Mais ações".
    var contextMenu = null;
    var contextReturnFocus = null;
    var contextTrigger = null;
    var contextOwner = null;

    var closeContextMenu = function (restoreFocus) {
        if (!contextMenu || contextMenu.hidden) {
            return;
        }
        contextMenu.hidden = true;
        contextMenu.innerHTML = "";
        if (contextTrigger) {
            contextTrigger.setAttribute("aria-expanded", "false");
            contextTrigger = null;
        }
        if (restoreFocus && contextReturnFocus) {
            contextReturnFocus.focus();
        }
        contextReturnFocus = null;
    };

    var menuItems = function () {
        return Array.prototype.slice.call(contextMenu.querySelectorAll("[role='menuitem']"));
    };

    var openContextMenu = function (owner, x, y, trigger) {
        var template = owner.querySelector("template[data-context-menu]");
        if (!template) {
            return;
        }

        if (!contextMenu) {
            contextMenu = document.createElement("div");
            contextMenu.className = "context-menu";
            contextMenu.setAttribute("role", "menu");
            contextMenu.hidden = true;
            document.body.appendChild(contextMenu);

            contextMenu.addEventListener("keydown", function (event) {
                var items = menuItems();
                var index = items.indexOf(document.activeElement);

                if (event.key === "ArrowDown" || event.key === "ArrowUp") {
                    event.preventDefault();
                    var step = event.key === "ArrowDown" ? 1 : -1;
                    items[(index + step + items.length) % items.length].focus();
                } else if (event.key === "Home" || event.key === "End") {
                    event.preventDefault();
                    items[event.key === "Home" ? 0 : items.length - 1].focus();
                } else if (event.key === "Escape") {
                    event.preventDefault();
                    closeContextMenu(true);
                } else if (event.key === "Tab") {
                    closeContextMenu(false);
                } else if (event.key === " " && document.activeElement.tagName === "A") {
                    event.preventDefault();
                    document.activeElement.click();
                }
            });
        }

        closeContextMenu(false);
        contextMenu.innerHTML = "";
        contextMenu.appendChild(template.content.cloneNode(true));
        contextMenu.setAttribute("aria-label", owner.getAttribute("data-context-label") || "Ações");
        contextOwner = owner;
        contextReturnFocus = trigger || document.activeElement;
        contextTrigger = trigger || null;
        if (contextTrigger) {
            contextTrigger.setAttribute("aria-expanded", "true");
        }

        // Posiciona junto ao ponteiro sem sair do ecrã
        contextMenu.style.left = "0px";
        contextMenu.style.top = "0px";
        contextMenu.hidden = false;
        var rect = contextMenu.getBoundingClientRect();
        var left = Math.min(x, window.innerWidth - rect.width - 8);
        var top = y + rect.height > window.innerHeight - 8 ? Math.max(8, y - rect.height) : y;
        contextMenu.style.left = Math.max(8, left) + "px";
        contextMenu.style.top = top + "px";

        var first = menuItems()[0];
        if (first) {
            first.focus();
        }
    };

    document.addEventListener("contextmenu", function (event) {
        var owner = event.target.closest("[data-context]");
        // Com Ctrl fica o menu do browser, para quem precise dele
        if (!owner || event.ctrlKey) {
            return;
        }
        event.preventDefault();
        if (event.button === 0 && event.clientX === 0 && event.clientY === 0) {
            // Aberto pela tecla de menu: posiciona junto ao elemento com foco
            var rect = (document.activeElement || owner).getBoundingClientRect();
            openContextMenu(owner, rect.left, rect.bottom + 4);
        } else {
            openContextMenu(owner, event.clientX, event.clientY);
        }
    });

    document.addEventListener("keydown", function (event) {
        if (event.key === "F10" && event.shiftKey) {
            var owner = document.activeElement && document.activeElement.closest("[data-context]");
            if (owner) {
                event.preventDefault();
                var rect = document.activeElement.getBoundingClientRect();
                openContextMenu(owner, rect.left, rect.bottom + 4);
            }
        }
    });

    document.addEventListener("click", function (event) {
        var trigger = event.target.closest("[data-context-trigger]");
        if (trigger) {
            if (contextTrigger === trigger) {
                closeContextMenu(true);
                return;
            }
            var rect = trigger.getBoundingClientRect();
            openContextMenu(trigger.closest("[data-context]"), rect.right - 220, rect.bottom + 4, trigger);
            return;
        }
        if (contextMenu && !contextMenu.contains(event.target)) {
            closeContextMenu(false);
        }
    });

    window.addEventListener("resize", function () { closeContextMenu(false); });
    window.addEventListener("scroll", function () { closeContextMenu(false); }, true);

    // Dropdown dependente: mostra só as opções ligadas ao valor de outro campo (ex.: contactos da empresa escolhida)
    document.querySelectorAll("select[data-filter-by][data-filter-map]").forEach(function (select) {
        var source = document.getElementById(select.getAttribute("data-filter-by"));
        var data = document.getElementById(select.getAttribute("data-filter-map"));
        if (!source || !data) {
            return;
        }

        var parentOf = {};
        try {
            JSON.parse(data.textContent).forEach(function (item) {
                parentOf[item.contactId] = String(item.companyId);
            });
        } catch (e) {
            return;
        }

        // Cópia de todas as opções; as sem valor ("Sem contacto") ficam sempre
        var options = Array.prototype.slice.call(select.options);

        var apply = function () {
            var selected = select.value;
            var parent = source.value;
            select.innerHTML = "";
            options.forEach(function (option) {
                if (!option.value || parentOf[option.value] === parent) {
                    select.appendChild(option);
                }
            });
            // Se o contacto escolhido não é da empresa nova, volta a "Sem contacto"
            select.value = Array.prototype.some.call(select.options, function (o) { return o.value === selected; }) ? selected : "";
        };

        source.addEventListener("change", apply);
        apply();
    });

    // Alertas criados no cliente: numa pilha fixa que não empurra a página, com no máximo 3 visíveis
    var alertStack = null;
    var maxAlerts = 3;

    var removeAlert = function (alert) {
        clearTimeout(alert.alertTimer);
        closeAlert(alert);
    };

    // key: alertas com a mesma chave (ex.: a mesma oportunidade) substituem o anterior
    var showAlert = function (message, tone, key) {
        if (!alertStack) {
            alertStack = document.createElement("div");
            alertStack.className = "alert-stack";
            document.body.appendChild(alertStack);
        }

        if (key) {
            Array.prototype.slice.call(alertStack.querySelectorAll("[data-alert-key]")).forEach(function (old) {
                if (old.getAttribute("data-alert-key") === key) {
                    removeAlert(old);
                }
            });
        }

        var alert = document.createElement("div");
        alert.className = "alert alert--" + tone;
        alert.setAttribute("role", tone === "error" ? "alert" : "status");
        if (key) {
            alert.setAttribute("data-alert-key", key);
        }
        var body = document.createElement("p");
        body.className = "alert__body";
        body.textContent = message;
        var close = document.createElement("button");
        close.type = "button";
        close.className = "alert__close";
        close.setAttribute("data-alert-close", "");
        close.setAttribute("aria-label", "Fechar mensagem");
        close.innerHTML = '<svg width="14" height="14" viewBox="0 0 14 14" aria-hidden="true"><path d="M3 3l8 8M11 3l-8 8" stroke="currentColor" stroke-width="1.6" stroke-linecap="round" /></svg>';
        alert.appendChild(body);
        alert.appendChild(close);
        alertStack.appendChild(alert);

        // O mais antigo sai quando entra o quarto
        while (alertStack.children.length > maxAlerts) {
            removeAlert(alertStack.firstElementChild);
        }

        // Sucesso fecha aos 6 segundos, como os do servidor; os erros ficam um pouco mais para dar tempo a ler
        alert.alertTimer = setTimeout(function () { closeAlert(alert); }, tone === "error" ? 10000 : 6000);
    };

    // Mudança de fase no Kanban (arrastar ou "Mover para..."), pela mesma ação do botão "Atualizar fase"
    var board = document.querySelector("[data-kanban]");
    if (!board) {
        return;
    }

    var columns = Array.prototype.slice.call(board.querySelectorAll("[data-kanban-column]"));
    var antiforgeryToken = null;
    var moving = {};

    var columnFor = function (stage) {
        return columns.filter(function (column) { return column.getAttribute("data-stage") === stage; })[0] || null;
    };

    // O Kanban traz o seu token; os menus (dentro de <template>) ficam de reserva
    var findToken = function () {
        if (antiforgeryToken) {
            return antiforgeryToken;
        }
        var input = document.querySelector("input[name='__RequestVerificationToken']");
        if (!input) {
            Array.prototype.some.call(document.querySelectorAll("template"), function (template) {
                input = template.content.querySelector("input[name='__RequestVerificationToken']");
                return !!input;
            });
        }
        antiforgeryToken = input ? input.value : null;
        return antiforgeryToken;
    };

    var parseHtml = function (html) {
        return new DOMParser().parseFromString(html, "text/html");
    };

    // Erro com mensagem para mostrar; os outros (rede) recebem uma mensagem genérica
    var userError = function (message) {
        var error = new Error(message);
        error.userMessage = message;
        return error;
    };

    var placeCard = function (card, column, before) {
        var list = column.querySelector("[data-kanban-list]");
        list.insertBefore(card, before && before.parentNode === list ? before : list.firstChild);
    };

    // Depois de o servidor aceitar: card e linha da tabela passam a ter a nova fase
    var applyStage = function (id, stage) {
        document.querySelectorAll("[data-opportunity-id='" + id + "']").forEach(function (item) {
            item.setAttribute("data-stage", stage);
        });
        var pillCell = document.querySelector("tr[data-opportunity-id='" + id + "'] [data-stage-pill]");
        var columnPill = columnFor(stage).querySelector(".kanban__title .pill");
        if (pillCell && columnPill) {
            pillCell.innerHTML = "";
            pillCell.appendChild(columnPill.cloneNode(true));
        }
    };

    var moveOpportunity = function (id, stage) {
        var card = board.querySelector("[data-opportunity-id='" + id + "']");
        var row = document.querySelector("tr[data-opportunity-id='" + id + "']");
        var source = card || row;
        var target = columnFor(stage);
        if (!source || !target || moving[id] || source.getAttribute("data-stage") === stage) {
            return;
        }

        var url = source.getAttribute("data-change-stage-url");
        var title = (source.getAttribute("data-context-label") || "").replace(/^Ações de /, "");
        var fromColumn = card ? card.closest("[data-kanban-column]") : null;
        var nextCard = card ? card.nextElementSibling : null;
        var hadFocus = card && card.contains(document.activeElement);

        // O card muda logo de coluna e volta para trás se o servidor recusar
        moving[id] = true;
        if (card) {
            placeCard(card, target);
            card.setAttribute("aria-busy", "true");
            if (hadFocus) {
                card.querySelector(".kanban-card__title").focus();
            }
            updateKanbanTotals(board);
        }

        Promise.resolve().then(function () {
            var stageId = target.getAttribute("data-stage-id");
            if (!stageId || !findToken()) {
                throw userError("Não foi possível mudar a fase. Usa o formulário nos detalhes da oportunidade.");
            }
            var body = new URLSearchParams();
            body.append("__RequestVerificationToken", findToken() || "");
            body.append("stageId", stageId);
            return fetch(url, { method: "POST", body: body, credentials: "same-origin" });
        }).then(function (response) {
            // A ação responde com um redirect para os detalhes, que trazem a mensagem do TempData
            if (/\/Account\/Login/i.test(response.url)) {
                throw userError("A sessão expirou. Entra de novo para mudar a fase.");
            }
            if (response.status === 400) {
                throw userError("O pedido foi recusado por segurança. Recarrega a página e tenta novamente.");
            }
            if (response.status === 404) {
                throw userError("Esta oportunidade já não existe.");
            }
            if (!response.ok) {
                throw userError("Não foi possível mudar a fase. Tenta novamente.");
            }
            return response.text();
        }).then(function (html) {
            var doc = parseHtml(html);
            var error = doc.querySelector(".alert--error .alert__body");
            if (error) {
                throw userError(error.textContent.trim());
            }
            if (!doc.querySelector(".alert--success")) {
                throw userError("Não foi possível confirmar a mudança de fase. Recarrega a página para ver a fase atual.");
            }
            applyStage(id, stage);
            showAlert("Fase de \u201c" + title + "\u201d atualizada para " + stage + ".", "success", "fase-" + id);
        }).catch(function (error) {
            if (card && fromColumn) {
                placeCard(card, fromColumn, nextCard);
            }
            showAlert(error.userMessage || "Sem ligação ao servidor. A fase não foi alterada.", "error", "fase-" + id);
        }).then(function () {
            delete moving[id];
            if (card) {
                card.removeAttribute("aria-busy");
                if (hadFocus) {
                    card.querySelector(".kanban-card__title").focus();
                }
            }
            updateKanbanTotals(board);
        });
    };

    // Arrastar com o rato: só os cards que o utilizador pode editar têm draggable="true"
    var dragged = null;

    var clearDropTargets = function () {
        columns.forEach(function (column) { column.classList.remove("is-drop-target"); });
    };

    board.addEventListener("dragstart", function (event) {
        var card = event.target.closest && event.target.closest(".kanban-card[draggable='true']");
        if (!card) {
            return;
        }
        dragged = card;
        card.classList.add("is-dragging");
        event.dataTransfer.effectAllowed = "move";
        event.dataTransfer.setData("text/plain", card.getAttribute("data-opportunity-id"));
        closeContextMenu(false);
    });

    board.addEventListener("dragend", function () {
        if (dragged) {
            dragged.classList.remove("is-dragging");
        }
        dragged = null;
        clearDropTargets();
    });

    board.addEventListener("dragover", function (event) {
        var column = dragged && event.target.closest("[data-kanban-column]");
        if (!column || column.getAttribute("data-stage") === dragged.getAttribute("data-stage")) {
            return;
        }
        event.preventDefault();
        event.dataTransfer.dropEffect = "move";
        if (!column.classList.contains("is-drop-target")) {
            clearDropTargets();
            column.classList.add("is-drop-target");
        }
    });

    board.addEventListener("dragleave", function (event) {
        var column = event.target.closest("[data-kanban-column]");
        if (column && !column.contains(event.relatedTarget)) {
            column.classList.remove("is-drop-target");
        }
    });

    board.addEventListener("drop", function (event) {
        var column = dragged && event.target.closest("[data-kanban-column]");
        if (!column) {
            return;
        }
        event.preventDefault();
        clearDropTargets();
        moveOpportunity(dragged.getAttribute("data-opportunity-id"), column.getAttribute("data-stage"));
    });

    // Teclado e menu: "Mover para..." troca as opções do menu pela lista de fases
    var showMoveMenu = function (owner) {
        var current = owner.getAttribute("data-stage");
        contextMenu.innerHTML = "";
        contextMenu.setAttribute("aria-label", "Mover para");
        var heading = document.createElement("p");
        heading.className = "context-menu__heading";
        heading.setAttribute("aria-hidden", "true");
        heading.textContent = "Mover para";
        contextMenu.appendChild(heading);
        columns.forEach(function (column) {
            var stage = column.getAttribute("data-stage");
            if (stage === current) {
                return;
            }
            var item = document.createElement("button");
            item.type = "button";
            item.className = "context-menu__item";
            item.setAttribute("role", "menuitem");
            item.tabIndex = -1;
            item.setAttribute("data-move-to", stage);
            item.textContent = stage;
            contextMenu.appendChild(item);
        });
        var first = menuItems()[0];
        if (first) {
            first.focus();
        }
    };

    // Em captura, para correr antes do skeleton das ligações internas
    document.addEventListener("click", function (event) {
        if (!contextMenu || !contextMenu.contains(event.target) || !contextOwner) {
            return;
        }
        var moveLink = event.target.closest("a[href$='#mudar-fase']");
        var moveTo = event.target.closest("[data-move-to]");
        if (moveLink && contextOwner.hasAttribute("data-opportunity-id")) {
            event.preventDefault();
            event.stopPropagation();
            showMoveMenu(contextOwner);
        } else if (moveTo) {
            event.preventDefault();
            event.stopPropagation();
            var id = contextOwner.getAttribute("data-opportunity-id");
            closeContextMenu(true);
            moveOpportunity(id, moveTo.getAttribute("data-move-to"));
        }
    }, true);
})();
