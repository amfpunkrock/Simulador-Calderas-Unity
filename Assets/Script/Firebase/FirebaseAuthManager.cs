using UnityEngine;
using TMPro;  // Librería para Text Mesh Pro (UI mejorada)
using System;
using System.Collections;  // Necesario para Coroutines
using UnityEngine.Networking;  // Para realizar peticiones HTTP
using UnityEngine.SceneManagement;  // Para la gestión de escenas

/// <summary>
/// Gestiona la autenticación con Firebase para el sistema de login
/// </summary>
public class FirebaseAuthManager : MonoBehaviour
{
    // URL base para la autenticación de Firebase - Endpoint para el inicio de sesión con email/password
    private const string FIREBASE_AUTH_URL = "https://identitytoolkit.googleapis.com/v1/accounts:signInWithPassword?key=";
    
    // API Key de Firebase que se configura desde el Inspector de Unity
    [SerializeField, Tooltip("API Key de Firebase para autenticación")]
    private string firebaseApiKey = "AIzaSyCMY35Xa14VrqoqurcBrZVy6EkQDQDbOmU";

    // Referencias a los componentes de la interfaz de usuario
    [Header("UI Elements")]
    public TMP_InputField emailInputField;     // Campo de entrada para el email
    public TMP_InputField passwordInputField;  // Campo de entrada para la contraseña
    public TMP_Text statusText;               // Texto para mostrar mensajes de estado

    // Token de autenticación que se obtiene después de un login exitoso
    private string idToken;
    public string IdToken  // Propiedad para acceder al token desde otros scripts
    { 
        get => idToken;
        set => idToken = value;
    }

    #region Clases Serializables

    /// <summary>
    /// Clase para serializar los datos que se enviarán a Firebase durante el login
    /// </summary>
    [Serializable]
    private class LoginSerializable
    {
        public string email;              // Email del usuario
        public string password;           // Contraseña del usuario
        public bool returnSecureToken = true;  // Indica a Firebase que devuelva un token de seguridad
    }

    /// <summary>
    /// Clase para deserializar la respuesta que envía Firebase después del login
    /// </summary>
    [Serializable]
    private class FirebaseAuthResponse
    {
        public string idToken;       // Token de autenticación
        public string email;         // Email del usuario autenticado
        public string localId;       // ID único del usuario en Firebase
        public string refreshToken;   // Token para renovar la sesión
        public string expiresIn;      // Tiempo de expiración del token
    }

    #endregion

    #region Unity Lifecycle

    // Se ejecuta al iniciar el script
    private void Start()
    {
        CargarTokenGuardado();  // Intenta cargar un token guardado previamente
    }

    #endregion

    #region Métodos Públicos

    /// <summary>
    /// Se ejecuta cuando el usuario presiona el botón de login
    /// </summary>
    public void OnLoginButtonPressed()
    {
        if (!ValidateInputFields())  // Verifica que los campos no estén vacíos
            return;

        SetUIState(false);  // Deshabilita la UI durante el proceso de login
        StartCoroutine(SignInWithEmailPassword(emailInputField.text, passwordInputField.text));
    }

    #endregion

    #region Métodos Privados

    /// <summary>
    /// Intenta cargar un token previamente guardado en las preferencias del jugador
    /// </summary>
    private void CargarTokenGuardado()
    {
        idToken = PlayerPrefs.GetString("firebase_idToken", "");  // Obtiene el token guardado o cadena vacía si no existe
        if (!string.IsNullOrEmpty(idToken))
        {
            ValidateToken();  // Valida si el token aún es válido
        }
    }

    /// <summary>
    /// Verifica que los campos de email y contraseña no estén vacíos
    /// </summary>
    private bool ValidateInputFields()
    {
        if (string.IsNullOrEmpty(emailInputField.text))
        {
            UpdateStatusText("Por favor ingresa un correo electrónico.", true);
            return false;
        }

        if (string.IsNullOrEmpty(passwordInputField.text))
        {
            UpdateStatusText("Por favor ingresa una contraseña.", true);
            return false;
        }

        return true;
    }

    /// <summary>
    /// Realiza la petición de autenticación a Firebase usando una Coroutine
    /// </summary>
    private IEnumerator SignInWithEmailPassword(string email, string password)
    {
        UnityWebRequest request = null;
        try
        {
            // Verifica que la API Key esté configurada
            if (string.IsNullOrEmpty(firebaseApiKey))
            {
                throw new Exception("API Key no configurada. Por favor, configure la API Key en el Inspector.");
            }

            // Prepara los datos para enviar a Firebase
            var loginData = new LoginSerializable { email = email, password = password };
            string jsonData = JsonUtility.ToJson(loginData);

            // Configura la petición HTTP POST a Firebase
            request = new UnityWebRequest(FIREBASE_AUTH_URL + firebaseApiKey, "POST");
            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonData);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            Debug.Log("Iniciando proceso de autenticación...");
        }
        catch (Exception ex)
        {
            Debug.LogError($"Error en la preparación de la solicitud: {ex.Message}");
            HandleLoginError(ex.Message);
            yield break;
        }

        // Espera la respuesta de Firebase
        yield return request.SendWebRequest();

        try
        {
            if (request.result == UnityWebRequest.Result.Success)
            {
                ProcessSuccessfulLogin(request.downloadHandler.text);  // Procesa la respuesta exitosa
            }
            else
            {
                // Procesa el error de la respuesta
                HandleLoginError(request.downloadHandler.text);
            }
        }
        catch (Exception ex)
        {
            HandleLoginError($"Error procesando respuesta: {ex.Message}");
        }
        finally
        {
            request?.Dispose();  // Libera los recursos de la petición
            SetUIState(true);    // Rehabilita la UI
        }
    }

    /// <summary>
    /// Procesa la respuesta exitosa del servidor de Firebase
    /// </summary>
    private void ProcessSuccessfulLogin(string responseText)
    {
        // Convierte la respuesta JSON a objeto
        var response = JsonUtility.FromJson<FirebaseAuthResponse>(responseText);
        idToken = response.idToken;
        
        // Guarda el token en las preferencias del jugador
        PlayerPrefs.SetString("firebase_idToken", idToken);
        PlayerPrefs.Save();

        // Muestra mensaje de éxito
        UpdateStatusText("¡Inicio de sesión exitoso!", false);
        
        // Actualiza los datos del usuario en la interfaz
        var mostrarDatos = FindObjectOfType<MostrarDatosUsuario>();
        mostrarDatos?.SetIdToken(idToken);

        // Navega a la escena del menú principal
        SceneManager.LoadScene("1.2 Menu Principal");
    } 

    /// <summary>
    /// Maneja y muestra los errores de autenticación
    /// </summary>
    private void HandleLoginError(string error)
    {
        string errorMessage;
        
        if (error.Contains("INVALID_LOGIN_CREDENTIALS") || error.Contains("INVALID_PASSWORD"))
        {
            errorMessage = "La contraseña no es correcta";
        }
        else
        {
            errorMessage = $"Error de autenticación: {error}";
        }
        
        UpdateStatusText(errorMessage, true);
        Debug.LogError($"Error de login: {error}");
    }

    /// <summary>
    /// Actualiza el texto de estado en la UI
    /// </summary>
    private void UpdateStatusText(string message, bool isError)
    {
        if (statusText != null)
        {
            statusText.text = message;
            statusText.color = isError ? Color.red : Color.green;
        }
    }

    /// <summary>
    /// Controla el estado de interactividad de los campos de entrada
    /// </summary>
    private void SetUIState(bool enabled)
    {
        if (emailInputField != null) emailInputField.interactable = enabled;
        if (passwordInputField != null) passwordInputField.interactable = enabled;
    }

    /// <summary>
    /// Valida la vigencia del token actual
    /// </summary>
    private void ValidateToken()
    {
        // TODO: Implementar validación del token
        // Por ejemplo:
        // - Verificar fecha de expiración
        // - Realizar una llamada de prueba a Firebase
        // - Implementar refresh token si es necesario
    }

    #endregion
}

 



