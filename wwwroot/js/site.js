// Café Aurora - comportamientos visuales
document.addEventListener("DOMContentLoaded", function () {
    // Si una imagen no carga, mostramos el placeholder local.
    document.querySelectorAll("img.js-product-img").forEach(function (img) {
        img.addEventListener("error", function () {
            if (img.dataset.fallbackApplied === "true") {
                return;
            }

            img.dataset.fallbackApplied = "true";
            img.src = "/images/productos/placeholder.svg";
        });
    });

    // Cierre automático de mensajes flash.
    document.querySelectorAll(".alert-auto").forEach(function (alertElement) {
        window.setTimeout(function () {
            if (window.bootstrap && window.bootstrap.Alert) {
                window.bootstrap.Alert.getOrCreateInstance(alertElement).close();
            }
        }, 6500);
    });
});

(function () {
    "use strict";

    const FORMULARIO_AGREGAR = 'form.js-carrito-form[data-carrito="agregar"]';
    let temporizadorToast;

    function actualizarBadge(cantidad) {
        document.querySelectorAll("[data-carrito-badge]").forEach(function (badge) {
            badge.textContent = String(cantidad);
            badge.classList.toggle("d-none", cantidad === 0);
            badge.classList.remove("carrito-badge--pop");
            void badge.offsetWidth;
            badge.classList.add("carrito-badge--pop");
        });

        document.querySelectorAll(".carrito-link").forEach(function (enlace) {
            enlace.classList.remove("bump");
            void enlace.offsetWidth;
            enlace.classList.add("bump");
        });
    }

    function mostrarToast(mensaje, correcto) {
        const toast = document.getElementById("carrito-toast");
        if (!toast) {
            return;
        }

        toast.innerHTML = "";
        const icono = document.createElement("i");
        icono.className = correcto ? "bi bi-check-circle-fill" : "bi bi-exclamation-triangle-fill";
        const texto = document.createElement("span");
        texto.textContent = mensaje;
        toast.appendChild(icono);
        toast.appendChild(texto);

        toast.classList.toggle("toast-ok", correcto);
        toast.classList.toggle("toast-error", !correcto);
        toast.classList.remove("is-visible");
        void toast.offsetWidth;
        toast.classList.add("is-visible");

        window.clearTimeout(temporizadorToast);
        temporizadorToast = window.setTimeout(function () {
            toast.classList.remove("is-visible");
        }, 3400);
    }

    function animarVuelo(origen) {
        const destino = document.querySelector("[data-carrito-badge]") ||
            document.querySelector(".carrito-link");
        if (!origen || !destino || typeof origen.animate !== "function") {
            return;
        }

        const inicio = origen.getBoundingClientRect();
        const fin = destino.getBoundingClientRect();
        const volador = document.createElement("div");
        volador.className = "carrito-fly";
        volador.innerHTML = '<i class="bi bi-bag-plus-fill"></i>';
        document.body.appendChild(volador);

        const centroInicioX = inicio.left + inicio.width / 2;
        const centroInicioY = inicio.top + inicio.height / 2;
        const desplazamientoX = fin.left + fin.width / 2 - centroInicioX;
        const desplazamientoY = fin.top + fin.height / 2 - centroInicioY;

        volador.style.left = centroInicioX - 15 + "px";
        volador.style.top = centroInicioY - 15 + "px";

        const animacion = volador.animate([
            { transform: "translate(0, 0) scale(1)", opacity: 1 },
            {
                transform: "translate(" + desplazamientoX * 0.5 + "px," +
                    (desplazamientoY * 0.5 - 60) + "px) scale(1.25)",
                opacity: 1,
                offset: 0.5
            },
            {
                transform: "translate(" + desplazamientoX + "px," +
                    desplazamientoY + "px) scale(0.35)",
                opacity: 0
            }
        ], { duration: 750, easing: "cubic-bezier(.2,.8,.3,1)" });

        animacion.onfinish = function () {
            volador.remove();
        };
    }

    document.addEventListener("submit", async function (evento) {
        const formulario = evento.target.closest(FORMULARIO_AGREGAR);
        if (!formulario) {
            return;
        }

        evento.preventDefault();
        const boton = formulario.querySelector('button[type="submit"]');
        if (boton) {
            boton.disabled = true;
        }

        try {
            const respuesta = await fetch(formulario.action, {
                method: "POST",
                body: new FormData(formulario),
                headers: { "X-Requested-With": "XMLHttpRequest" }
            });

            if (!respuesta.ok) {
                throw new Error("HTTP " + respuesta.status);
            }

            const datos = await respuesta.json();
            if (datos.ok) {
                animarVuelo(boton || formulario);
                actualizarBadge(datos.cantidad);
                mostrarToast(datos.mensaje || "Producto agregado al carrito.", true);
            } else {
                mostrarToast(datos.mensaje || "No se pudo agregar el producto.", false);
            }
        } catch (error) {
            mostrarToast("No se pudo conectar. Intenta nuevamente.", false);
        } finally {
            if (boton) {
                boton.disabled = false;
            }
        }
    });

    document.addEventListener("DOMContentLoaded", function () {
        const confirmacion = document.querySelector(".confirm-card");
        if (confirmacion) {
            confirmacion.classList.add("confirm-card--enter");
        }

        const enviar = document.querySelector(".checkout-submit");
        if (enviar) {
            enviar.addEventListener("click", function () {
                enviar.classList.add("is-loading");
            });
        }
    });
})();
