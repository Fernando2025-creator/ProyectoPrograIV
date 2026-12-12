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
