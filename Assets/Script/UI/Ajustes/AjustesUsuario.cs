using UnityEngine;

// Esta clase gestiona los ajustes del usuario (volumen y calidad gráfica) y garantiza
// que exista sólo una instancia que persista entre escenas.
public class AjustesUsuario : MonoBehaviour
{
    // Campo estático que guardará la única instancia de AjustesUsuario.
    private static AjustesUsuario instance; // Asegura una única instancia

    // Awake se ejecuta antes de Start, y aquí controlamos el comportamiento tipo "singleton"
    // y cargamos los valores guardados en PlayerPrefs tan pronto como se crea el objeto.
    void Awake()
    {
        // Si no existe ninguna instancia previa registrada, esta será la primera.
        if (instance == null)
        {
            instance = this;                                   // Asignamos la instancia
            DontDestroyOnLoad(gameObject);                      // No destruir este objeto al cambiar de escena

            // --- Cargar ajustes guardados en PlayerPrefs ---

            // 1) Cargar y aplicar el volumen de audio, si existe una clave en PlayerPrefs
            if (PlayerPrefs.HasKey("volumenAudio"))
            {
                // Recupera el valor de "volumenAudio" (float entre 0 y 1) y lo aplica al listener global
                AudioListener.volume = PlayerPrefs.GetFloat("volumenAudio");
            }

            // 2) Cargar y aplicar la calidad de gráficos, si está guardada la clave correspondiente
            if (PlayerPrefs.HasKey("numeroCalidad"))
            {
                // Recupera el índice de calidad (int) y lo asigna a QualitySettings
                QualitySettings.SetQualityLevel(PlayerPrefs.GetInt("numeroCalidad"));
            }
        }
        else
        {
            // Si ya hay una instancia registrada (por ejemplo, en otra escena),
            // destruimos este objeto para evitar duplicados.
            Destroy(gameObject); // Elimina duplicados en escenas nuevas
        }
    }
}
