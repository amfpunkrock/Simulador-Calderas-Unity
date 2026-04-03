using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Controla el volumen del audio, incluyendo la gestión del slider de volumen,
/// el guardado de preferencias y la funcionalidad de silenciar.
/// </summary>
public class VolumeControl : MonoBehaviour
{
    // Referencias a componentes de UI y audio
    [SerializeField] public Slider volumeSlider; // Control deslizante para ajustar el volumen
    [SerializeField] private AudioSource audioSource; // Fuente de audio que será controlada
    [SerializeField] private Image muteImage; // Icono que indica cuando el audio está silenciado
    [SerializeField] private Image highVolumeImage; // Icono que indica cuando el audio está activo

    // Clave para guardar/cargar el volumen en PlayerPrefs
    private const string VOLUME_PREFS_KEY = "GameVolume";
    private float lastVolume; // Almacena el último valor de volumen antes de silenciar

    /// <summary>
    /// Inicializa el control de volumen al iniciar el componente
    /// </summary>
    private void Start()
    {
        InitializeVolume();
        SetupListeners();
    }

    /// <summary>
    /// Inicializa el valor del volumen desde las preferencias guardadas
    /// o usa un valor predeterminado si no hay preferencias guardadas
    /// </summary>
    private void InitializeVolume()
    {
        if (volumeSlider != null)
        {
            float savedVolume = PlayerPrefs.GetFloat(VOLUME_PREFS_KEY, 0.5f); // Obtiene el volumen guardado o usa 0.5 como valor predeterminado
            volumeSlider.value = savedVolume;
            SetVolume(savedVolume);
        }
        else
        {
            Debug.LogError("Volume Slider no asignado en VolumeControl");
        }
    }

    /// <summary>
    /// Configura los listeners para el slider de volumen
    /// </summary>
    private void SetupListeners()
    {
        if (volumeSlider != null)
        {
            volumeSlider.onValueChanged.RemoveAllListeners(); // Limpia listeners previos
            volumeSlider.onValueChanged.AddListener(SetVolume); // Agrega el nuevo listener
        }
    }

    /// <summary>
    /// Actualiza el volumen del audio y guarda el valor en las preferencias
    /// </summary>
    /// <param name="volume">Nuevo valor de volumen entre 0 y 1</param>
    private void SetVolume(float volume)
    {
        if (audioSource != null)
        {
            audioSource.volume = volume; // Aplica el volumen a la fuente de audio
            lastVolume = volume; // Guarda el último valor de volumen
            PlayerPrefs.SetFloat(VOLUME_PREFS_KEY, volume); // Guarda el volumen en las preferencias
            PlayerPrefs.Save();
            UpdateVolumeIcons(volume); // Actualiza los iconos según el estado del volumen
        }
    }

    /// <summary>
    /// Actualiza la visibilidad de los iconos de volumen según el nivel actual
    /// </summary>
    /// <param name="volume">Valor actual del volumen</param>
    private void UpdateVolumeIcons(float volume)
    {
        if (muteImage != null && highVolumeImage != null)
        {
            bool isMuted = volume <= 0.01f; // Considera silenciado si el volumen es muy bajo
            muteImage.gameObject.SetActive(isMuted); // Muestra/oculta el icono de silencio
            highVolumeImage.gameObject.SetActive(!isMuted); // Muestra/oculta el icono de volumen alto
        }
    }

    /// <summary>
    /// Alterna entre silenciar y restaurar el último valor de volumen
    /// </summary>
    public void ToggleMute()
    {
        if (volumeSlider != null)
        {
            if (volumeSlider.value > 0) // Si hay volumen, silencia
            {
                lastVolume = volumeSlider.value; // Guarda el volumen actual
                volumeSlider.value = 0; // Silencia
            }
            else // Si está silenciado, restaura el último volumen
            {
                volumeSlider.value = lastVolume;
            }
        }
    }
}
