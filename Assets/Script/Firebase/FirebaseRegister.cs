using UnityEngine;
using UnityEngine.UI;
using TMPro;                    // Para usar los componentes de TextMeshPro
using UnityEngine.Networking;    // Para realizar peticiones HTTP
using System.Collections;        // Para usar Coroutines
using System.Text.RegularExpressions;  // Para validaciones con expresiones regulares
using UnityEngine.SceneManagement;     // Para la gestión de escenas
using System;

/// <summary>
/// Clase que maneja el registro de usuarios en Firebase
/// </summary>
public class FirebaseRegister : MonoBehaviour
{
    // URL base para la API de registro de Firebase
    private readonly string firebaseAuthUrl = "https://identitytoolkit.googleapis.com/v1/accounts:signUp?key=";
    private readonly string firebaseApiKey = "AIzaSyCMY35Xa14VrqoqurcBrZVy6EkQDQDbOmU";

    // Referencias a los componentes de la interfaz de usuario
    public TMP_InputField usernameField;        // Campo para el nombre de usuario
    public TMP_InputField emailField;           // Campo para el correo electrónico
    public TMP_InputField passwordField;        // Campo para la contraseña
    public TMP_InputField confirmPasswordField; // Campo para confirmar contraseña
    public TMP_Text feedbackText;              // Texto para mostrar mensajes al usuario

    // Referencias a los paneles de UI
    public GameObject H__Login_UI;    // Panel de inicio de sesión
    public GameObject H__Register_UI;  // Panel de registro

    /// <summary>
    /// Clase para serializar los datos de registro que se enviarán a Firebase
    /// </summary>
    [Serializable]
    public class RegisterSerializable
    {
        public string email;             // Correo del usuario
        public string password;          // Contraseña del usuario
        public bool returnSecureToken;    // Token de seguridad requerido por Firebase
    }

    /// <summary>
    /// Se ejecuta cuando el usuario presiona el botón de registro
    /// Realiza todas las validaciones necesarias antes de intentar el registro
    /// </summary>
    public void OnRegisterButtonClicked()
    {
        // Obtener los valores de los campos
        string username = usernameField.text;
        string email = emailField.text;
        string password = passwordField.text;
        string confirmPassword = confirmPasswordField.text;

        // Verificar que ningún campo esté vacío
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) || 
            string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirmPassword))
        {
            feedbackText.text = "Todos los campos son obligatorios.";
            return;
        }

        // Verificar que las contraseñas coincidan
        if (password != confirmPassword)
        {
            feedbackText.text = "Las contraseñas no coinciden.";
            return;
        }

        // Verificar formato del correo electrónico
        if (!IsValidEmail(email))
        {
            feedbackText.text = "El email no es válido.";
            return;
        }

        // Verificar que la contraseña cumpla con los requisitos de seguridad
        if (!IsValidPassword(password))
        {
            return; // El mensaje de error se establece en IsValidPassword
        }

        // Si todas las validaciones pasan, iniciar el proceso de registro
        StartCoroutine(RegisterUser(email, password, username));
    }

    /// <summary>
    /// Valida que la contraseña cumpla con los requisitos mínimos de seguridad
    /// </summary>
    private bool IsValidPassword(string password)
    {
        // Verificar longitud mínima
        if (password.Length < 6)
        {
            feedbackText.text = "La contraseña debe tener al menos 6 caracteres.";
            return false;
        }

        // Verificar que contenga al menos una mayúscula
        if (!Regex.IsMatch(password, @"[A-Z]"))
        {
            feedbackText.text = "La contraseña debe contener al menos una letra mayúscula.";
            return false;
        }

        // Verificar que contenga al menos una minúscula
        if (!Regex.IsMatch(password, @"[a-z]"))
        {
            feedbackText.text = "La contraseña debe contener al menos una letra minúscula.";
            return false;
        }

        // Verificar que contenga al menos un número
        if (!Regex.IsMatch(password, @"[0-9]"))
        {
            feedbackText.text = "La contraseña debe contener al menos un número.";
            return false;
        }

        // Verificar que contenga al menos un carácter especial
        if (!Regex.IsMatch(password, @"[!@#$%^&*(),.?:{}|<>]"))
        {
            feedbackText.text = "La contraseña debe contener al menos un carácter especial (!@#$%^&*(),.?:{}|<>).";
            return false;
        }

        return true;
    }

    /// <summary>
    /// Realiza el proceso de registro en Firebase mediante una petición HTTP
    /// </summary>
    private IEnumerator RegisterUser(string email, string password, string username)
    {
        // Preparar los datos para el registro
        RegisterSerializable registerData = new()
        {
            email = email,
            password = password,
            returnSecureToken = true
        };

        // Convertir los datos a formato JSON
        string jsonData = JsonUtility.ToJson(registerData);

        // Configurar la petición HTTP
        UnityWebRequest request = new(firebaseAuthUrl + firebaseApiKey, "POST");
        byte[] bodyRaw = new System.Text.UTF8Encoding().GetBytes(jsonData);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        // Enviar la petición y esperar respuesta
        yield return request.SendWebRequest();

        // Procesar la respuesta
        if (request.result == UnityWebRequest.Result.Success)
        {
            feedbackText.text = "¡Registro exitoso!";

            // Extraer el ID del usuario de la respuesta
            string userId = GetUserIdFromResponse(request.downloadHandler.text);
            
            // Guardar los datos adicionales del usuario en la base de datos
            StartCoroutine(SaveUserToDatabase(userId, username, email));
        }
        else
        {
            // Manejar los diferentes tipos de errores que puede devolver Firebase
            string responseText = request.downloadHandler.text;
            if (responseText.Contains("EMAIL_EXISTS"))
            {
                feedbackText.text = "Este correo electrónico ya está registrado.";
            }
            else if (responseText.Contains("WEAK_PASSWORD"))
            {
                feedbackText.text = "La contraseña es demasiado débil. Por favor, sigue los requisitos de contraseña.";
            }
            else if (responseText.Contains("INVALID_EMAIL"))
            {
                feedbackText.text = "El formato del correo electrónico no es válido.";
            }
            else if (responseText.Contains("OPERATION_NOT_ALLOWED"))
            {
                feedbackText.text = "El registro con correo electrónico y contraseña no está habilitado.";
            }
            else
            {
                feedbackText.text = "Error de registro: " + request.error;
            }
            Debug.LogError("Error: " + request.error);
        }
    }

    /// <summary>
    /// Extrae el ID del usuario de la respuesta de Firebase
    /// </summary>
    private string GetUserIdFromResponse(string response)
    {
        string userId = "";
        int startIndex = response.IndexOf("\"localId\":\"") + 11;
        int endIndex = response.IndexOf("\"", startIndex);
        if (startIndex > 0 && endIndex > startIndex)
        {
            userId = response.Substring(startIndex, endIndex - startIndex);
            Debug.Log("User ID extraído correctamente: " + userId);
        }
        else
        {
            Debug.LogError("No se pudo extraer el ID del usuario de la respuesta.");
        }
        return userId;
    }

    /// <summary>
    /// Extrae el token de autenticación de la respuesta de Firebase
    /// </summary>
    private string GetIdTokenFromResponse(string response)
    {
        string token = "";
        int startIndex = response.IndexOf("\"idToken\":\"") + 11;
        int endIndex = response.IndexOf("\"", startIndex);
        if (startIndex > 0 && endIndex > startIndex)
        {
            token = response.Substring(startIndex, endIndex - startIndex);
            Debug.Log("ID Token extraído correctamente: " + token);
        }
        return token;
    }

    /// <summary>
    /// Guarda la información adicional del usuario en Firebase Realtime Database
    /// </summary>
    private IEnumerator SaveUserToDatabase(string userId, string username, string email)
    {
        // Construir la URL para la base de datos
        string databaseUrl = "https://simuladorcaldera-default-rtdb.firebaseio.com/users/" + userId + ".json";
        Debug.Log("Intentando guardar datos en: " + databaseUrl);

        // Preparar los datos del usuario en formato JSON
        string jsonData = "{\"username\":\"" + username + "\", \"email\":\"" + email + "\"}";

        // Configurar la petición HTTP
        UnityWebRequest request = new(databaseUrl, "PUT");
        byte[] bodyRaw = new System.Text.UTF8Encoding().GetBytes(jsonData);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        // Enviar la petición y esperar respuesta
        yield return request.SendWebRequest();

        // Procesar la respuesta
        if (request.result == UnityWebRequest.Result.Success)
        {
            feedbackText.text = "¡Datos guardados correctamente!";
            Debug.Log("Respuesta: " + request.downloadHandler.text);
            
            // Cambiar a la pantalla de login
            H__Login_UI.SetActive(true);
            H__Register_UI.SetActive(false);
        }
        else
        {
            feedbackText.text = "Error en el registro: " + request.error;
            Debug.LogError("Error: " + request.error);
        }
    }

    /// <summary>
    /// Valida el formato del correo electrónico usando una expresión regular
    /// </summary>
    bool IsValidEmail(string email)
    {
        string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        return Regex.IsMatch(email, emailPattern);
    }
}
