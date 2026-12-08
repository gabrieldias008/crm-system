(function () {
    "use strict";

    var figure = document.querySelector("[data-chart]");
    var canvas = document.getElementById("pipeline-chart");
    var dataElement = document.getElementById("pipeline-data");

    if (!figure || !canvas || !dataElement) {
        return;
    }

    var skeleton = figure.querySelector("[data-chart-skeleton]");

    // Sem Chart.js (por exemplo, CDN indisponível) fica só a tabela, que tem os mesmos valores.
    if (typeof window.Chart === "undefined") {
        figure.hidden = true;
        return;
    }

    var styles = getComputedStyle(document.documentElement);
    var cssVar = function (name) {
        return styles.getPropertyValue(name).trim();
    };

    // Mesmo mapeamento de cores das pills de fase (_StagePill)
    var stageColors = {
        "Novo": "--color-info",
        "Contactado": "--color-gray-600",
        "Proposta": "--color-warning",
        "Negociação": "--color-secondary",
        "Ganho": "--color-success",
        "Perdido": "--color-error"
    };

    var stages = JSON.parse(dataElement.textContent);
    var stageUrl = dataElement.getAttribute("data-stage-url");
    // useGrouping "always" agrupa também os milhares de 4 dígitos, como o servidor ("2 500,00 €")
    var currency = new Intl.NumberFormat("pt-PT", { style: "currency", currency: "EUR", useGrouping: "always" });
    var reduceMotion = window.matchMedia("(prefers-reduced-motion: reduce)").matches;

    window.Chart.defaults.font.family = cssVar("--font-sans");

    // Espera pela fonte Inter, senão o Chart.js mede as etiquetas com a fonte de recurso e corta-as
    var fontsReady = document.fonts && document.fonts.ready ? document.fonts.ready : Promise.resolve();

    fontsReady.then(function () {
        new window.Chart(canvas, {
            type: "bar",
            data: {
                labels: stages.map(function (s) { return s.stageName + " (" + s.count + ")"; }),
                datasets: [{
                    label: "Valor total",
                    data: stages.map(function (s) { return s.totalAmount; }),
                    backgroundColor: stages.map(function (s) { return cssVar(stageColors[s.stageName] || "--color-secondary"); }),
                    borderRadius: 4,
                    maxBarThickness: 28
                }]
            },
            options: {
                indexAxis: "y",
                responsive: true,
                maintainAspectRatio: false,
                animation: reduceMotion ? false : { duration: 400 },
                // Clicar numa barra abre a lista de oportunidades dessa fase, como as linhas da tabela
                onClick: function (event, elements) {
                    if (stageUrl && elements.length) {
                        window.location.href = stageUrl + "?fase=" + encodeURIComponent(stages[elements[0].index].stageName);
                    }
                },
                onHover: function (event, elements) {
                    canvas.style.cursor = stageUrl && elements.length ? "pointer" : "default";
                },
                plugins: {
                    legend: { display: false },
                    tooltip: {
                        backgroundColor: cssVar("--color-primary"),
                        titleColor: cssVar("--color-white"),
                        bodyColor: cssVar("--color-white"),
                        displayColors: false,
                        callbacks: {
                            label: function (context) { return currency.format(context.parsed.x); }
                        }
                    }
                },
                scales: {
                    x: {
                        beginAtZero: true,
                        border: { display: false },
                        grid: { color: cssVar("--color-gray-200") },
                        ticks: {
                            color: cssVar("--color-gray-600"),
                            // Menos marcas em ecrã estreito para os valores não se sobreporem
                            maxTicksLimit: canvas.clientWidth < 420 ? 4 : 8,
                            callback: function (value) { return currency.format(value).replace(",00", ""); }
                        }
                    },
                    y: {
                        border: { display: false },
                        grid: { display: false },
                        ticks: { color: cssVar("--color-ink") }
                    }
                }
            },
            plugins: [{
                id: "hideSkeleton",
                afterRender: function () {
                    if (skeleton) {
                        skeleton.hidden = true;
                        canvas.parentElement.classList.add("is-ready");
                    }
                }
            }]
        });
    });
})();
