// Importaciones necesarias
using UnityEngine;                // Core de Unity
using UnityEngine.SceneManagement; // Gestión de escenas
using TMPro;                      // TextMeshPro para UI

/// <summary>
/// Gestiona el proceso de cierre de sesión en Firebase y limpieza de datos locales.
/// Esta clase se encarga de eliminar las credenciales almacenadas y redirigir al usuario
/// a la pantalla de inicio de sesión.
/// </summary>
public class FirebaseLogOut : MonoBehaviour
{
    /// <summary>
    /// Referencia al texto que muestra el estado del proceso de cierre de sesión
    /// </summary>
    public TMP_Text statusText;

    /// <summary>
    /// Lista de claves que se deben eliminar de PlayerPrefs durante el cierre de sesión.
    /// Incluye tokens de autenticación, datos de usuario y referencias de navegación.
    /// </summary>
    private readonly string[] keysToDelete = new string[] 
    {
        "firebase_idToken",    // Token de autenticación de Firebase
        "firebase_email",     // Email del usuario
        "user_data",         // Datos adicionales del usuario
        "PreviousScene"      // Referencia a la escena anterior para navegación
    };

    /// <summary>
    /// Método que se ejecuta cuando el usuario presiona el botón de cerrar sesión.
    /// Realiza la limpieza de datos y redirige al usuario a la pantalla de login.
    /// </summary>
    public void OnLogoutButtonPressed()
    {
        try
        {
            // Elimina todas las claves relacionadas con la autenticación de PlayerPrefs
            foreach (string key in keysToDelete)
            {
                PlayerPrefs.DeleteKey(key);
            }
            PlayerPrefs.Save();  // Guarda los cambios en PlayerPrefs

            // Limpia el token de autenticación en el AuthManager si existe
            var authManager = FindObjectOfType<FirebaseAuthManager>();
            if (authManager != null)
            {
                authManager.IdToken = null;  // Invalida el token actual
            }

            Debug.Log("Cierre de sesión exitoso");

            // Actualiza la interfaz de usuario con el estado del proceso
            if (statusText != null)
            {
                statusText.text = "Sesión cerrada exitosamente";
            }

            // Redirige al usuario a la pantalla de inicio de sesión
            SceneManager.LoadScene("1.Menu Loging");
        }
        catch (System.Exception ex)
        {
            // Manejo de errores durante el proceso de cierre de sesión
            Debug.LogError($"Error durante el cierre de sesión: {ex.Message}");
            if (statusText != null)
            {
                statusText.text = "Error al cerrar sesión";
            }
        }
    }
}