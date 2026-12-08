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
})();
