// Importaciones necesarias
using System.Collections.Generic;  // Para el manejo de listas
using TMPro;                      // Para elementos UI de TextMeshPro
using UnityEngine;                // Core de Unity
using UnityEngine.UI;             // Para elementos de UI estándar

/// <summary>
/// Gestiona las opciones de configuración del juego, incluyendo calidad gráfica,
/// brillo, modo de pantalla completa, volumen y resolución de pantalla.
/// </summary>
public class OptionsMenu : MonoBehaviour
{
    // Referencias a elementos de la interfaz de usuario
    public TMP_Dropdown qualityDropdown;     // Selector de calidad gráfica
    public Slider brightnessSlider;          // Control deslizante para el brillo
    public Toggle fullscreenToggle;          // Interruptor para pantalla completa
    public Slider volumeSlider;              // Control deslizante para el volumen
    public TMP_Dropdown resolutionDropdown;  // Selector de resolución de pantalla

    // Array para almacenar las resoluciones disponibles del sistema
    Resolution[] resolutions;

    /// <summary>
    /// Inicializa y configura todos los elementos de la interfaz de opciones
    /// </summary>
    void Start()
    {
        // Obtener todas las resoluciones soportadas por el monitor
        resolutions = Screen.resolutions;

        // Preparar el menú desplegable de resoluciones
        resolutionDropdown.ClearOptions();  // Limpia opciones existentes
        List<string> options = new List<string>();

        // Crear lista de opciones de resolución en formato "anchoxalto"
        foreach (Resolution res in resolutions)
        {
            options.Add(res.width + "x" + res.height);
        }

        // Configurar el dropdown de resoluciones
        resolutionDropdown.AddOptions(options);
        resolutionDropdown.onValueChanged.AddListener(OnResolutionChange);

        // Configurar los listeners para todos los controles
        qualityDropdown.onValueChanged.AddListener(OnQualityChange);      // Cambios en calidad
        brightnessSlider.onValueChanged.AddListener(OnBrightnessChange); // Cambios en brillo
        fullscreenToggle.onValueChanged.AddListener(OnFullscreenToggle); // Cambios en modo pantalla
        volumeSlider.onValueChanged.AddListener(OnVolumeChange);         // Cambios en volumen
        volumeSlider.value = AudioListener.volume;                       // Establecer volumen actual

        // Cargar y establecer valores iniciales
        qualityDropdown.value = QualitySettings.GetQualityLevel();       // Nivel de calidad actual
        brightnessSlider.value = RenderSettings.ambientLight.grayscale; // Brillo actual
        fullscreenToggle.isOn = Screen.fullScreen;                      // Estado de pantalla completa

        // Establecer la resolución actual en el dropdown
        int currentResolutionIndex = GetCurrentResolutionIndex();
        resolutionDropdown.value = currentResolutionIndex;
    }

    /// <summary>
    /// Maneja los cambios en el nivel de calidad gráfica
    /// </summary>
    /// <param name="index">Índice del nivel de calidad seleccionado</param>
    void OnQualityChange(int index)
    {
        QualitySettings.SetQualityLevel(index);
    }

    /// <summary>
    /// Maneja los cambios en el nivel de brillo
    /// </summary>
    /// <param name="value">Valor del brillo (0-1)</param>
    void OnBrightnessChange(float value)
    {
        RenderSettings.ambientLight = Color.white * value;  // Ajusta la luz ambiente
    }

    /// <summary>
    /// Maneja los cambios en el modo de pantalla completa
    /// </summary>
    /// <param name="isFullScreen">True si se activa el modo pantalla completa</param>
    void OnFullscreenToggle(bool isFullScreen)
    {
        Screen.fullScreen = isFullScreen;
    }

    /// <summary>
    /// Maneja los cambios en el volumen general
    /// </summary>
    /// <param name="value">Valor del volumen (0-1)</param>
    void OnVolumeChange(float value)
    {
        AudioListener.volume = value;  // Ajusta el volumen global
    }

    /// <summary>
    /// Aplica la resolución seleccionada
    /// </summary>
    /// <param name="index">Índice de la resolución seleccionada</param>
    void OnResolutionChange(int index)
    {
        Resolution res = resolutions[index];
        Screen.SetResolution(res.width, res.height, Screen.fullScreen);
    }

    /// <summary>
    /// Obtiene el índice de la resolución actual en la lista de resoluciones disponibles
    /// </summary>
    /// <returns>Índice de la resolución actual o 0 si no se encuentra</returns>
    int GetCurrentResolutionIndex()
    {
        Resolution currentRes = Screen.currentResolution;
        for (int i = 0; i < resolutions.Length; i++)
        {
            if (resolutions[i].width == currentRes.width && 
                resolutions[i].height == currentRes.height)
            {
                return i;
            }
        }
        return 0;  // Retorna el primer índice si no encuentra coincidencia
    }
}


