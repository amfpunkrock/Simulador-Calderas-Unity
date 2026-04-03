using UnityEngine;
using UnityEngine.UI;

public class Ajustes_Volumen : MonoBehaviour
{
    [Header("UI")]
    // Referencia al slider de volumen (debe estar asignado desde el Inspector)
    public Slider slider;

    // Referencia al icono que se muestra solo cuando el volumen está al máximo
    public Image iconoVolumenAlto; // Objeto: I__VolumenAlto

    void Start()
    {
        // Cargar el volumen guardado desde PlayerPrefs, o usar 0.5 como valor por defecto
        float volumenGuardado = PlayerPrefs.GetFloat("volumenAudio", 0.5f);

        // Asignar el volumen guardado al slider y al sistema de audio
        slider.value = volumenGuardado;
        AudioListener.volume = volumenGuardado;

        // Mostrar en consola el valor inicial del volumen para depuración
        Debug.Log($"[Start] Volumen inicial: {volumenGuardado}");

        // Actualizar el icono de volumen alto en función del valor inicial
        ActualizarIconoVolumenAlto(volumenGuardado);
    }

    /// <summary>
    /// Método que se llama automáticamente cuando el usuario mueve el slider.
    /// Este debe estar vinculado al evento OnValueChanged (Single) del slider.
    /// </summary>
    /// <param name="value">Nuevo valor del slider (entre 0 y 1)</param>
    public void ChangeSlider(float value)
    {
        // Aplicar el nuevo volumen al sistema de audio
        AudioListener.volume = value;

        // Guardar el nuevo valor en las preferencias del usuario
        PlayerPrefs.SetFloat("volumenAudio", value);
        PlayerPrefs.Save();

        // Actualizar el estado visual del icono de volumen alto
        ActualizarIconoVolumenAlto(value);
    }

    /// <summary>
    /// Muestra u oculta el icono de volumen alto si el slider está al máximo.
    /// </summary>
    /// <param name="valor">Valor actual del slider</param>
    private void ActualizarIconoVolumenAlto(float valor)
    {
        const float epsilon = 0.001f; // Tolerancia para comparar con 1.0
        Debug.Log($"[Slider] Valor actual: {valor}");

        // Mostrar el icono solo si el valor es mayor que 0.
        iconoVolumenAlto.enabled = valor > 0;
    }

    /// <summary>
    /// Método opcional que puede llamarse desde un botón de "mute"
    /// para poner el volumen a 0 instantáneamente.
    /// </summary>
    public void Mutear()
    {
        // Cambiar el valor del slider (esto mueve el pomo visualmente)
        slider.value = 0f;

        // Ejecutar toda la lógica de actualización de volumen e icono
        ChangeSlider(0f);
    }
}
