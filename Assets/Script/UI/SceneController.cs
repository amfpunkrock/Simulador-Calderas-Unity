using UnityEngine;
using UnityEngine.SceneManagement;


/// Controlador para la gestión de escenas y configuraciones del juego

public class SceneController : MonoBehaviour
{
    #region Constantes

    // Nombres de escenas
    private const string LOGIN_SCENE = "1.1 Menu Login";
    private const string SETTINGS_SCENE = "0.Menu Opciones";
    
    // Claves para PlayerPrefs
    private const string PREVIOUS_SCENE_KEY = "PreviousScene";
    private const string LAST_SCENE_KEY = "LastSceneBeforeSettings";
    private const string VOLUME_KEY = "volumenAudio";
    
    // Valores por defecto
    private const float DEFAULT_VOLUME = 0.5f;

    #endregion

    #region Unity Lifecycle

    
    /// Se ejecuta al iniciar la escena
    
    private void Awake()
    {
        try
        {
            string currentScene = SceneManager.GetActiveScene().name;
            
            // Guardar escena actual si no es configuración ni login
            if (!IsSystemScene(currentScene))
            {
                PlayerPrefs.SetString(LAST_SCENE_KEY, currentScene);
                PlayerPrefs.Save();
                Debug.Log($"Escena actual guardada: {currentScene}");
            }

            // Cargar opciones si estamos en la escena de configuración
            if (currentScene == SETTINGS_SCENE)
            {
                CargarOpcionesGuardadas();
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Error en Awake: {e.Message}");
        }
    }

    #endregion

    #region Métodos Privados

   
    /// Verifica si una escena es del sistema (login o configuración)
    
    private bool IsSystemScene(string sceneName)
    {
        return sceneName == SETTINGS_SCENE || sceneName == LOGIN_SCENE;
    }

    
    /// Carga las opciones guardadas del juego
    
    private void CargarOpcionesGuardadas()
    {
        try
        {
            float volumen = PlayerPrefs.GetFloat(VOLUME_KEY, DEFAULT_VOLUME);
            AplicarOpciones(volumen);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Error al cargar opciones: {e.Message}");
        }
    }

    
    /// Aplica las opciones de volumen al control de audio
    
    private void AplicarOpciones(float volumen)
    {
        try
        {
            var volumeControl = GameObject.FindObjectOfType<VolumeControl>();
            if (volumeControl?.volumeSlider != null)
            {
                volumeControl.volumeSlider.value = volumen;
                volumeControl.volumeSlider.onValueChanged.Invoke(volumen);
                Debug.Log($"Volumen aplicado: {volumen}");
            }
            else
            {
                Debug.LogWarning("VolumeControl no encontrado en la escena");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Error al aplicar opciones: {e.Message}");
        }
    }

    #endregion

    #region Métodos Públicos

    
    /// Abre el menú de configuración
    
    public void OpenSettings()
    {
        try
        {
            string currentScene = SceneManager.GetActiveScene().name;
            
            if (!IsSystemScene(currentScene))
            {
                Debug.Log($"Guardando escena actual antes de configuración: {currentScene}");
                PlayerPrefs.SetString(PREVIOUS_SCENE_KEY, currentScene);
                PlayerPrefs.SetString(LAST_SCENE_KEY, currentScene);
                PlayerPrefs.Save();
            }
            
            SceneManager.LoadScene(SETTINGS_SCENE);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Error al abrir ajustes: {e.Message}");
        }
    }

    
    /// Guarda las opciones de configuración actuales
   
    public void GuardarOpciones()
    {
        try
        {
            var volumeControl = FindObjectOfType<VolumeControl>();
            if (volumeControl?.volumeSlider != null)
            {
                float volumen = volumeControl.volumeSlider.value;
                PlayerPrefs.SetFloat(VOLUME_KEY, volumen);
                PlayerPrefs.Save();
                Debug.Log($"Opciones guardadas. Volumen: {volumen}");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Error al guardar opciones: {e.Message}");
        }
    }

    
    /// Vuelve a la escena anterior
    
    public void GoBack()
    {
        try
        {
            GuardarOpciones();
            
            string currentScene = SceneManager.GetActiveScene().name;
            string targetScene;

            // Determinar la escena objetivo
            if (currentScene == SETTINGS_SCENE)
            {
                targetScene = PlayerPrefs.GetString(LAST_SCENE_KEY, LOGIN_SCENE);
            }
            else
            {
                targetScene = PlayerPrefs.GetString(PREVIOUS_SCENE_KEY, LOGIN_SCENE);
            }

            // Validar y cargar la escena objetivo
            targetScene = string.IsNullOrEmpty(targetScene) ? LOGIN_SCENE : targetScene;
            Debug.Log($"Volviendo a la escena: {targetScene}");
            SceneManager.LoadScene(targetScene);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Error al volver: {e.Message}");
        }
    }

    
    /// Limpia las escenas guardadas en PlayerPrefs
    
    public void ClearSavedScene()
    {
        try
        {
            PlayerPrefs.DeleteKey(PREVIOUS_SCENE_KEY);
            PlayerPrefs.DeleteKey(LAST_SCENE_KEY);
            PlayerPrefs.Save();
            Debug.Log("Historial de escenas limpiado correctamente");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Error al limpiar escenas guardadas: {e.Message}");
        }
    }

    #endregion
}

