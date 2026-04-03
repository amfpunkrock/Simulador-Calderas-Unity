using UnityEngine;
using System.Runtime.InteropServices;

/// <summary>
/// Gestiona exclusivamente la activación de pantalla completa en WebGL.
/// Utiliza funciones JavaScript definidas en CanvasResize.jslib.
/// </summary>
public class CanvasResizer : MonoBehaviour
{
    // Función externa que solicita modo pantalla completa usando la Fullscreen API del navegador.
    [DllImport("__Internal")]
    private static extern void RequestFullScreen();

    /// <summary>
    /// Activa la pantalla completa en el navegador mediante JavaScript.
    /// Solo se puede ejecutar como respuesta a una acción directa del usuario.
    /// </summary>
    public void ActivarPantallaCompleta()
    {
        RequestFullScreen();
    }
}
