mergeInto(LibraryManager.library, {
    ResizeCanvas: function (width, height) {
        var canvas = document.getElementById('unity-canvas');
        if (canvas) {
            canvas.style.width = width + "px";
            canvas.style.height = height + "px";
            canvas.width = width;
            canvas.height = height;
        }
    },

    RequestFullScreen: function () {
        var canvas = document.getElementById('unity-canvas');
        if (canvas && canvas.requestFullscreen) {
            canvas.requestFullscreen();
        } else if (canvas && canvas.webkitRequestFullScreen) {
            canvas.webkitRequestFullScreen();
        } else {
            console.warn("Fullscreen API no soportada en este navegador.");
        }
    },

    ExitFullScreen: function () {
        if (document.fullscreenElement) {
            document.exitFullscreen();
        }
    },

    GetBrowserWidth: function () {
        return window.innerWidth;
    },

    GetBrowserHeight: function () {
        return window.innerHeight;
    }
});

// Detectar cuando se sale manualmente de pantalla completa
if (typeof document !== 'undefined') {
    document.addEventListener("fullscreenchange", function () {
        if (!document.fullscreenElement) {
            if (typeof unityInstance !== 'undefined') {
                unityInstance.SendMessage('S_Controlador de Opciones', 'SalirPantallaCompletaDesdeJS');
            }
        }
    });
}
