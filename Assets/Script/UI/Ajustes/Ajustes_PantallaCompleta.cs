using UnityEngine;
using UnityEngine.UI;
using System.Runtime.InteropServices;

/// <summary>
/// Gestiona la activación y desactivación de pantalla completa en WebGL.
/// Utiliza PlayerPrefs para guardar el estado de pantalla completa entre sesiones.
/// </summary>
public class Ajustes_PantallaCompleta : MonoBehaviour
{
    // Referencia al botón que activa o desactiva la pantalla completa.
    public Button botonPantallaCompleta;

    // Variable que almacena si el usuario está actualmente en pantalla completa.
    private bool enPantallaCompleta = false;

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern void ExitFullScreen();
#endif

    /// <summary>
    /// Método que se ejecuta al iniciar el objeto en la escena.
    /// Carga el estado previo de pantalla completa y configura eventos.
    /// </summary>
    void Start()
    {
        // Cargar el estado guardado de pantalla completa (1 = true, 0 = false).
        enPantallaCompleta = PlayerPrefs.GetInt("pantallaCompleta", 0) == 1;

        // Configurar el botón.
        botonPantallaCompleta.onClick.RemoveAllListeners();
        botonPantallaCompleta.onClick.AddListener(TogglePantallaCompleta);

        // Si estaba en pantalla completa previamente, se activa al iniciar.
        if (enPantallaCompleta)
        {
            FindObjectOfType<CanvasResizer>()?.ActivarPantallaCompleta();
        }
    }

    /// <summary>
    /// Activa o desactiva la pantalla completa cuando el usuario pulsa el botón.
    /// </summary>
    public void TogglePantallaCompleta()
    {
        enPantallaCompleta = !enPantallaCompleta;

        // Guarda el nuevo estado.
        PlayerPrefs.SetInt("pantallaCompleta", enPantallaCompleta ? 1 : 0);
        PlayerPrefs.Save();

        if (enPantallaCompleta)
        {
            FindObjectOfType<CanvasResizer>()?.ActivarPantallaCompleta();
        }
        else
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            ExitFullScreen();
#else
            Debug.Log("Salida de pantalla completa solo disponible en WebGL.");
#endif
        }
    }

    /// <summary>
    /// Método llamado automáticamente cuando el usuario sale de pantalla completa (por ejemplo, con ESC).
    /// Actualiza el estado interno y los PlayerPrefs.
    /// </summary>
    public void SalirPantallaCompletaDesdeJS()
    {
        Debug.Log("Se ha salido de pantalla completa desde el navegador (ESC).");

        enPantallaCompleta = false;
        PlayerPrefs.SetInt("pantallaCompleta", 0);
        PlayerPrefs.Save();
    }
}
