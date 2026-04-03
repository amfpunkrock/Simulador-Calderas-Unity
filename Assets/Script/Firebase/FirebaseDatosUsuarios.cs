// Importaciones necesarias para el funcionamiento del script
using UnityEngine;           // Core de Unity
using TMPro;                 // TextMeshPro para UI avanzada
using Newtonsoft.Json;       // Manejo de JSON
using Newtonsoft.Json.Linq;  // Manipulación avanzada de JSON

/// <summary>
/// Gestiona la visualización y procesamiento de datos del usuario autenticado en Firebase.
/// Esta clase se encarga de extraer información del token JWT y mostrarla en la interfaz.
/// </summary>
public class MostrarDatosUsuario : MonoBehaviour
{
    // Referencias a elementos de la interfaz de usuario
    [SerializeField, Tooltip("Texto que muestra la información del usuario")]
    private TMP_Text usuarioConectadoText;  // Componente TextMeshPro para mostrar info del usuario

    // Variables para almacenar la información del usuario
    private string idToken;        // Token JWT de autenticación de Firebase
    private string nombreUsuario;  // Nombre del usuario extraído del token
    private string emailUsuario;   // Email del usuario extraído del token

    #region Unity Lifecycle

    /// <summary>
    /// Se ejecuta al iniciar el script. Carga el token guardado y procesa la información del usuario.
    /// </summary>
    private void Start()
    {
        CargarYProcesarToken();
    }

    #endregion

    #region Métodos Públicos

    /// <summary>
    /// Establece un nuevo token JWT y actualiza la información del usuario en la interfaz.
    /// Este método se llama cuando se recibe un nuevo token de autenticación.
    /// </summary>
    /// <param name="token">Token JWT de Firebase que contiene la información del usuario</param>
    public void SetIdToken(string token)
    {
        if (!string.IsNullOrEmpty(token))
        {
            idToken = token;
            ExtraerDatosDelToken();    // Procesa el token para obtener la información
            ActualizarTextoUsuario();  // Actualiza la UI con la nueva información
        }
    }

    #endregion

    #region Métodos Privados

    /// <summary>
    /// Recupera el token almacenado en PlayerPrefs y procesa la información del usuario.
    /// Este método se usa para mantener la sesión del usuario entre reinicios de la aplicación.
    /// </summary>
    private void CargarYProcesarToken()
    {
        idToken = PlayerPrefs.GetString("firebase_idToken", "");
        if (!string.IsNullOrEmpty(idToken))
        {
            ExtraerDatosDelToken();    // Extrae la información del token
            ActualizarTextoUsuario();  // Actualiza la UI
        }
    }

    /// <summary>
    /// Actualiza el texto en la interfaz de usuario con la información del usuario actual.
    /// Si no hay nombre de usuario disponible, muestra el email.
    /// </summary>
    private void ActualizarTextoUsuario()
    {
        if (usuarioConectadoText != null)
        {
            string textoUsuario = string.IsNullOrEmpty(nombreUsuario)
                ? $"Usuario: {emailUsuario}"      // Si no hay nombre, muestra el email
                : $"Usuario: {nombreUsuario}";    // Si hay nombre, lo muestra
            usuarioConectadoText.text = textoUsuario;
        }
    }

    /// <summary>
    /// Procesa el token JWT para extraer la información del usuario.
    /// Decodifica el payload del token y extrae el nombre y email del usuario.
    /// </summary>
    private void ExtraerDatosDelToken()
    {
        try
        {
            // Validación inicial del token
            if (string.IsNullOrEmpty(idToken))
            {
                throw new System.Exception("Token vacío o nulo");
            }

            Debug.Log($"Procesando token: {idToken.Substring(0, System.Math.Min(20, idToken.Length))}...");
            
            // Divide el token en sus componentes (header.payload.signature)
            string[] tokenParts = idToken.Split('.');
            if (tokenParts.Length <= 1)
            {
                throw new System.Exception("Token inválido: formato JWT incorrecto");
            }

            // Prepara el payload para decodificación Base64
            string base64 = tokenParts[1];
            int padding = (4 - (base64.Length % 4)) % 4;  // Calcula el padding necesario
            base64 = base64.Replace('-', '+')            // Reemplaza caracteres URL-safe
                          .Replace('_', '/') + 
                          new string('=', padding);      // Añade el padding

            // Decodifica el payload de Base64 a string
            byte[] data = System.Convert.FromBase64String(base64);
            string json = System.Text.Encoding.UTF8.GetString(data);

            Debug.Log("JSON decodificado exitosamente");

            // Convierte el JSON a objeto para fácil acceso
            JObject payload = JsonConvert.DeserializeObject<JObject>(json);
            
            // Extrae el email del usuario (intenta diferentes campos comunes)
            emailUsuario = payload["email"]?.ToString() ?? 
                          payload["sub"]?.ToString() ?? 
                          "Usuario Desconocido";
            
            // Extrae el nombre del usuario (intenta varios campos comunes en tokens JWT)
            nombreUsuario = payload["name"]?.ToString() ?? 
                          payload["given_name"]?.ToString() ?? 
                          payload["preferred_username"]?.ToString() ?? 
                          emailUsuario.Split('@')[0];  // Si no hay nombre, usa la parte local del email

            Debug.Log($"Datos extraídos - Nombre: '{nombreUsuario}', Email: '{emailUsuario}'");
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"Error procesando token: {ex.Message}");
            LimpiarDatosUsuario();  // Limpia los datos en caso de error
        }

        ActualizarTextoUsuario();  // Actualiza la UI con los datos procesados
    }

    /// <summary>
    /// Limpia los datos del usuario en caso de error en el procesamiento del token.
    /// Establece tanto el nombre como el email a cadenas vacías.
    /// </summary>
    private void LimpiarDatosUsuario()
    {
        nombreUsuario = string.Empty;
        emailUsuario = string.Empty;
    }

    #endregion
}
