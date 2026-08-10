(() => {
    "use strict";

    const overlay = document.getElementById("overlayCarga");
    const overlayTexto = overlay ? overlay.querySelector(".overlay-carga-texto") : null;

    function crearSpinner(tamano) {
        const spinner = document.createElement("span");
        spinner.className = tamano ? `spinner ${tamano}` : "spinner";
        spinner.setAttribute("role", "status");
        spinner.setAttribute("aria-label", "Cargando");

        return spinner;
    }

    function mostrarOverlay(texto) {
        if (!overlay) {
            return;
        }

        if (overlayTexto) {
            overlayTexto.textContent = texto || "Cargando...";
        }

        overlay.classList.add("overlay-visible");
    }

    function ocultarOverlay() {
        if (!overlay) {
            return;
        }

        overlay.classList.remove("overlay-visible");
    }

    function enZona(elemento, activo) {
        if (!elemento) {
            return;
        }

        const capaExistente = elemento.querySelector(":scope > .zona-carga-capa");

        if (!activo) {
            elemento.classList.remove("zona-carga");

            if (capaExistente) {
                capaExistente.remove();
            }

            return;
        }

        elemento.classList.add("zona-carga");

        if (capaExistente) {
            return;
        }

        const capa = document.createElement("div");
        capa.className = "zona-carga-capa";
        capa.appendChild(crearSpinner("spinner-lg"));

        elemento.appendChild(capa);
    }

    function enBoton(boton) {
        if (!boton || boton.classList.contains("boton-cargando")) {
            return;
        }

        boton.dataset.anchoOriginal = `${boton.offsetWidth}px`;
        boton.style.minWidth = boton.dataset.anchoOriginal;
        boton.classList.add("boton-cargando");
        boton.setAttribute("aria-busy", "true");
        boton.insertBefore(crearSpinner("spinner-sm"), boton.firstChild);
    }

    function restaurarBoton(boton) {
        if (!boton) {
            return;
        }

        const spinner = boton.querySelector(":scope > .spinner");

        if (spinner) {
            spinner.remove();
        }

        boton.classList.remove("boton-cargando");
        boton.removeAttribute("aria-busy");
        boton.style.minWidth = "";
    }

    function restaurarFormulario(formulario) {
        formulario.dataset.enviando = "";

        formulario
            .querySelectorAll(".boton-cargando")
            .forEach(restaurarBoton);
    }

    function conectarFormularios() {
        const formularios = document.querySelectorAll('form[method="post"]:not([data-sin-spinner])');

        formularios.forEach(formulario => {
            formulario.addEventListener("submit", (evento) => {
                if (formulario.dataset.enviando === "si") {
                    evento.preventDefault();
                    return;
                }

                setTimeout(() => {
                    if (evento.defaultPrevented) {
                        return;
                    }

                    formulario.dataset.enviando = "si";

                    const boton = formulario.querySelector('button[type="submit"], input[type="submit"]');

                    if (boton && boton.tagName === "BUTTON") {
                        enBoton(boton);
                    }
                }, 0);
            });
        });
    }

    function conectarEnlaces() {
        document.addEventListener("click", (evento) => {
            const disparador = evento.target.closest("[data-carga]");

            if (!disparador || disparador.dataset.carga === "no") {
                return;
            }

            mostrarOverlay(disparador.dataset.carga);
        });
    }

    window.addEventListener("pageshow", () => {
        ocultarOverlay();

        document
            .querySelectorAll('form[method="post"]')
            .forEach(restaurarFormulario);
    });

    window.spinner = {
        mostrar: mostrarOverlay,
        ocultar: ocultarOverlay,
        enZona: enZona,
        enBoton: enBoton,
        restaurarBoton: restaurarBoton,
        crear: crearSpinner
    };

    conectarFormularios();
    conectarEnlaces();
})();
