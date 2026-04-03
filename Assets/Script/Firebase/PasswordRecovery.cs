// Importaciones necesarias
using UnityEngine;                // Core de Unity
using UnityEngine.UI;             // Para elementos de UI estándar
using TMPro;                      // Para elementos UI de TextMeshPro
using UnityEngine.Networking;     // Para realizar peticiones web
using System.Collections;         // Para uso de IEnumerator
using System.Text.RegularExpressions; // Para validación de email con regex

/// <summary>
/// Gestiona el proceso de recuperación de contraseña mediante Firebase Auth.
/// Esta clase maneja la interfaz de usuario y la comunicación con la API de Firebase
/// para enviar correos de restablecimiento de contraseña.
/// </summary>
public class PasswordRecovery : MonoBehaviour
{
    /// <summary>
    /// Configuración de la API de Firebase
    /// </summary>
    private readonly string firebaseApiKey = "AIzaSyCMY35Xa14VrqoqurcBrZVy6EkQDQDbOmU"; // Clave API de Firebase
    private readonly string firebasePasswordResetUrl = "https://identitytoolkit.googleapis.com/v1/accounts:sendOobCode?key=";

    /// <summary>
    /// Referencias a elementos de la interfaz de usuario
    /// </summary>
    public TMP_InputField emailField;    // Campo para ingresar el email
    public TMP_Text feedbackText;        // Texto para mostrar mensajes al usuario

    /// <summary>
    /// Referencias a paneles de la interfaz de usuario
    /// </summary>
    public GameObject Email_UI;           // Panel del formulario de email
    public GameObject MensajeEmergenteUI; // Panel de mensaje de confirmación

    /// <summary>
    /// Método que se ejecuta cuando el usuario presiona el botón de recuperar contraseña.
    /// Valida el email ingresado y inicia el proceso de recuperación.
    /// </summary>
    public void OnPasswordResetButtonClicked()
    {
        string email = emailField.text;

        // Validaciones del correo electrónico
        if (string.IsNullOrEmpty(email))
        {
            feedbackText.text = "Por favor ingresa un correo electrónico.";
            return;
        }

        if (!IsValidEmail(email))
        {
            feedbackText.text = "El correo electrónico no es válido.";
            return;
        }

        // Inicia el proceso de envío del correo de recuperación
        StartCoroutine(SendPasswordResetEmail(email));
    }

    /// <summary>
    /// Envía la solicitud de restablecimiento de contraseña a Firebase.
    /// Realiza una petición POST a la API de Firebase Auth y maneja la respuesta.
    /// </summary>
    /// <param name="email">Dirección de correo electrónico del usuario</param>
    private IEnumerator SendPasswordResetEmail(string email)
    {
        // Construye la URL completa con la API key
        string url = firebasePasswordResetUrl + firebaseApiKey;

        // Prepara el cuerpo de la solicitud en formato JSON
        string jsonData = "{\"email\":\"" + email + "\", \"requestType\":\"PASSWORD_RESET\"}";

        // Configura la petición HTTP
        UnityWebRequest request = new(url, "POST");
        byte[] bodyRaw = new System.Text.UTF8Encoding().GetBytes(jsonData);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        // Envía la petición y espera la respuesta
        yield return request.SendWebRequest();

        // Procesa la respuesta
        if (request.result == UnityWebRequest.Result.Success)
        {
            // Éxito: muestra mensaje de confirmación y actualiza la UI
            feedbackText.text = "¡Correo de restablecimiento enviado! Revisa tu bandeja de entrada.";
            Email_UI.SetActive(false);
            MensajeEmergenteUI.SetActive(true);
        }
        else
        {
            // Error: analiza la respuesta para mostrar mensaje específico
            string responseText = request.downloadHandler.text;

            if (responseText.Contains("EMAIL_NOT_FOUND"))
            {
                feedbackText.text = "El correo electrónico no está registrado.";
            }
            else if (responseText.Contains("INVALID_EMAIL"))
            {
                feedbackText.text = "El correo electrónico no es válido.";
            }
            else
            {
                feedbackText.text = "Error al enviar el correo: " + request.error;
            }

            Debug.LogError("Error: " + request.error);
        }
    }

    /// <summary>
    /// Valida el formato del correo electrónico usando una expresión regular.
    /// Verifica que el email tenga un formato básico válido (usuario@dominio.com)
    /// </summary>
    /// <param name="email">Email a validar</param>
    /// <returns>True si el formato es válido, False en caso contrario</returns>
    private bool IsValidEmail(string email)
    {
        string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        return Regex.IsMatch(email, emailPattern);
    }
}

