using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;

/// <summary>
/// Gestiona la interfaz de usuario del sistema de autenticación,
/// controlando la navegación entre pantallas y el comportamiento de los campos de entrada.
/// </summary>
public class UIManager : MonoBehaviour
{
    // Instancia singleton para acceso global
    public static UIManager instance;

    /// <summary>
    /// Inicialización del patrón Singleton
    /// </summary>
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    [Header("UI Screens")]
    public GameObject loginUI;      // Referencia al panel de inicio de sesión
    public GameObject registerUI;   // Referencia al panel de registro

    [Header("Campos del formulario de login")]
    public TMP_InputField[] loginFields;    // Array de campos de entrada para el login

    [Header("Campos del formulario de registro")]
    public TMP_InputField[] registerFields; // Array de campos de entrada para el registro

    /// <summary>
    /// Configuración inicial al iniciar el componente
    /// </summary>
    void Start()
    {
        // Establece el foco en el primer campo de la pantalla activa
        SetInitialFocus();
    }

    /// <summary>
    /// Maneja la navegación entre campos usando la tecla Tab
    /// </summary>
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            // Obtiene los campos de entrada de la pantalla actual
            TMP_InputField[] camposActivos = GetCamposActivos();

            if (camposActivos.Length == 0) return;

            // Obtiene el campo actualmente seleccionado
            GameObject current = EventSystem.current.currentSelectedGameObject;

            // Busca el campo actual y pasa al siguiente
            for (int i = 0; i < camposActivos.Length; i++)
            {
                if (current == camposActivos[i].gameObject)
                {
                    int next = (i + 1) % camposActivos.Length;
                    camposActivos[next].ActivateInputField();
                    camposActivos[next].Select();
                    break;
                }
            }
        }
    }

    /// <summary>
    /// Activa la pantalla de inicio de sesión y desactiva la de registro
    /// </summary>
    public void LoginScreen()
    {
        Debug.Log("✅ UI cambiando a pantalla de login...");
        loginUI.SetActive(true);
        registerUI.SetActive(false);
        SetInitialFocus();
    }

    /// <summary>
    /// Activa la pantalla de registro y desactiva la de inicio de sesión
    /// </summary>
    public void RegisterScreen()
    {
        Debug.Log("✅ UI cambiando a pantalla de registro...");
        loginUI.SetActive(false);
        registerUI.SetActive(true);
        SetInitialFocus();
    }

    /// <summary>
    /// Obtiene los campos de entrada de la pantalla actualmente visible
    /// </summary>
    /// <returns>Array de campos de entrada activos</returns>
    private TMP_InputField[] GetCamposActivos()
    {
        if (loginUI.activeSelf) return loginFields;
        if (registerUI.activeSelf) return registerFields;
        return new TMP_InputField[0];
    }

    /// <summary>
    /// Establece el foco en el primer campo de entrada de la pantalla activa
    /// </summary>
    private void SetInitialFocus()
    {
        TMP_InputField[] camposActivos = GetCamposActivos();
        if (camposActivos.Length > 0)
        {
            camposActivos[0].ActivateInputField();
            camposActivos[0].Select();
        }
    }
}
