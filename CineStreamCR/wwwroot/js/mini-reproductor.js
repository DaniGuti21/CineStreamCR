(() => {
    "use strict";

    const host = document.getElementById("hostMiniReproductor");

    if (!host) {
        return;
    }

    const urlBase = host.dataset.url;

    function formatearTiempo(segundos) {
        if (isNaN(segundos) || !isFinite(segundos)) {
            return "00:00";
        }

        const minutos = Math.floor(segundos / 60).toString().padStart(2, "0");
        const resto = Math.floor(segundos % 60).toString().padStart(2, "0");

        return `${minutos}:${resto}`;
    }

    function cerrar() {
        const video = host.querySelector("[data-video]");

        if (video) {
            video.pause();
        }

        host.innerHTML = "";
        host.classList.remove("mini-reproductor-visible");
    }

    function activarControles() {
        const contenedor = host.querySelector(".mini-reproductor");

        if (!contenedor) {
            return;
        }

        const video = contenedor.querySelector("[data-video]");
        const botonPlay = contenedor.querySelector('[data-accion="reproducir"]');
        const progreso = contenedor.querySelector("[data-progreso]");
        const volumen = contenedor.querySelector("[data-volumen]");
        const tiempoActual = contenedor.querySelector("[data-tiempo-actual]");
        const tiempoTotal = contenedor.querySelector("[data-tiempo-total]");

        contenedor.addEventListener("click", (evento) => {
            const boton = evento.target.closest("[data-accion]");

            if (!boton) {
                return;
            }

            const accion = boton.dataset.accion;

            if (accion === "cerrar") {
                cerrar();
                return;
            }

            if (accion === "reproducir") {
                if (video.paused) {
                    video.play();
                } else {
                    video.pause();
                }

                return;
            }

            if (accion === "avanzar") {
                video.currentTime = Math.min(video.currentTime + 10, video.duration || 0);
                return;
            }

            if (accion === "retroceder") {
                video.currentTime = Math.max(video.currentTime - 10, 0);
            }
        });

        video.addEventListener("play", () => {
            botonPlay.textContent = "⏸";
        });

        video.addEventListener("pause", () => {
            botonPlay.textContent = "▶";
        });

        video.addEventListener("ended", () => {
            botonPlay.textContent = "▶";
        });

        video.addEventListener("loadedmetadata", () => {
            tiempoTotal.textContent = formatearTiempo(video.duration);
        });

        video.addEventListener("timeupdate", () => {
            if (isNaN(video.duration)) {
                return;
            }

            progreso.value = (video.currentTime / video.duration) * 100;
            tiempoActual.textContent = formatearTiempo(video.currentTime);
        });

        progreso.addEventListener("input", () => {
            if (isNaN(video.duration)) {
                return;
            }

            video.currentTime = (progreso.value / 100) * video.duration;
        });

        volumen.addEventListener("input", () => {
            video.volume = volumen.value;
        });

        video.play().catch(() => { });
    }

    async function abrir(peliculaId) {
        const actual = host.querySelector(".mini-reproductor");

        if (actual && actual.dataset.peliculaId === String(peliculaId)) {
            return;
        }

        host.classList.add("mini-reproductor-cargando");

        try {
            const respuesta = await fetch(`${urlBase}/${peliculaId}`, {
                headers: { "X-Requested-With": "XMLHttpRequest" }
            });

            if (!respuesta.ok) {
                throw new Error("No se pudo cargar el mini reproductor.");
            }

            cerrar();

            host.innerHTML = await respuesta.text();
            host.classList.add("mini-reproductor-visible");

            activarControles();
        }
        catch (error) {
            console.error(error);
            cerrar();

            if (window.toast) {
                window.toast.error("No se pudo abrir el mini reproductor.");
            }
        }
        finally {
            host.classList.remove("mini-reproductor-cargando");
        }
    }

    document.addEventListener("click", (evento) => {
        const disparador = evento.target.closest("[data-mini-reproductor]");

        if (!disparador) {
            return;
        }

        evento.preventDefault();
        abrir(disparador.dataset.miniReproductor);
    });

    document.addEventListener("keydown", (evento) => {
        if (evento.key === "Escape") {
            cerrar();
        }
    });
})();
