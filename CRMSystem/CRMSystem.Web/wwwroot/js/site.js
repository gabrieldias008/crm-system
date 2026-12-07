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

    // Skeleton só ao fim de 200 ms, para não piscar quando a página seguinte chega depressa.
    var startLoading = function () {
        if (!main) {
            return;
        }
        clearTimeout(loadingTimer);
        loadingTimer = setTimeout(function () {
            main.classList.add("is-loading");
            main.setAttribute("aria-busy", "true");
        }, 200);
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
        });
    });
})();
