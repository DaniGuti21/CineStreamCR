(() => {
    "use strict";

    const contenedor = document.getElementById("contenedorToasts");

    if (!contenedor) {
        return;
    }

    const iconos = {
        exito: "✓",
        error: "✕",
        advertencia: "⚠",
        informacion: "i"
    };

    const duraciones = {
        exito: 4000,
        error: 6000,
        advertencia: 5000,
        informacion: 4000
    };

    function cerrarToast(toast) {
        if (toast.classList.contains("toast-saliendo")) {
            return;
        }

        toast.classList.add("toast-saliendo");

        toast.addEventListener("animationend", () => toast.remove(), { once: true });
    }

    function mostrarToast(mensaje, tipo) {
        if (!mensaje) {
            return;
        }

        const clave = String(tipo || "informacion").toLowerCase();
        const tipoFinal = Object.prototype.hasOwnProperty.call(iconos, clave) ? clave : "informacion";

        const toast = document.createElement("div");
        toast.className = `toast-cine toast-${tipoFinal}`;
        toast.setAttribute("role", tipoFinal === "error" ? "alert" : "status");

        const icono = document.createElement("span");
        icono.className = "toast-icono";
        icono.textContent = iconos[tipoFinal];

        const texto = document.createElement("p");
        texto.className = "toast-mensaje";
        texto.textContent = mensaje;

        const botonCerrar = document.createElement("button");
        botonCerrar.type = "button";
        botonCerrar.className = "toast-cerrar";
        botonCerrar.setAttribute("aria-label", "Cerrar notificación");
        botonCerrar.textContent = "✕";

        const barra = document.createElement("span");
        barra.className = "toast-barra";
        barra.style.animationDuration = `${duraciones[tipoFinal]}ms`;

        toast.append(icono, texto, botonCerrar, barra);
        contenedor.appendChild(toast);

        barra.addEventListener("animationend", () => cerrarToast(toast));

        botonCerrar.addEventListener("click", () => cerrarToast(toast));

        toast.addEventListener("mouseenter", () => {
            barra.style.animationPlayState = "paused";
        });

        toast.addEventListener("mouseleave", () => {
            barra.style.animationPlayState = "running";
        });

        return toast;
    }

    function leerToastsIniciales() {
        const datos = contenedor.dataset.toasts;

        if (!datos) {
            return;
        }

        try {
            const lista = JSON.parse(datos);

            if (Array.isArray(lista)) {
                lista.forEach(item => mostrarToast(item.mensaje, item.tipo));
            }
        }
        catch (error) {
            console.error("No se pudieron leer las notificaciones:", error);
        }
        finally {
            contenedor.removeAttribute("data-toasts");
        }
    }

    window.mostrarToast = mostrarToast;

    window.toast = {
        exito: mensaje => mostrarToast(mensaje, "exito"),
        error: mensaje => mostrarToast(mensaje, "error"),
        advertencia: mensaje => mostrarToast(mensaje, "advertencia"),
        informacion: mensaje => mostrarToast(mensaje, "informacion")
    };

    leerToastsIniciales();
})();
