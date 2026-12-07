(function () {
    "use strict";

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
})();
