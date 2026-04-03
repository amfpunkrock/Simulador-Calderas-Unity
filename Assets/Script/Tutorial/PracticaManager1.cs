using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

/// <summary>
/// Gestiona el sistema de tutorial práctico, controlando la presentación de instrucciones
/// y la interacción del usuario con los elementos de la interfaz.
/// </summary>
public class PracticaManager : MonoBehaviour
{
    [Header("Referencias UI")]
    [SerializeField] private GameObject panelTutorial;        // Panel que muestra las instrucciones del tutorial
    [SerializeField] private TextMeshProUGUI textoTutorial;  // Componente de texto para las instrucciones
    [SerializeField] private Button botonSiguiente;          // Botón para avanzar al siguiente paso
    [SerializeField] private GameObject taskList;            // Lista de tareas que se resaltará
    [SerializeField] private GameObject panelOscurecimiento;  // Panel para oscurecer el fondo y resaltar elementos

    private int pasoActual = 0;                // Controla el paso actual del tutorial
    private bool tutorialActivo = false;       // Indica si el tutorial está en curso
    private Canvas panelOscurecimientoCanvas;  // Referencia al componente Canvas del panel de oscurecimiento
    private Canvas taskListCanvas;             // Referencia al componente Canvas de la lista de tareas

    /// <summary>
    /// Inicializa el tutorial y configura los componentes necesarios
    /// </summary>
    private void Start()
    {
        ConfiguracionInicial();    // Configura los componentes y referencias
        ConfigurarBotones();       // Configura los eventos de los botones
        IniciarTutorial();         // Inicia automáticamente el tutorial
    }

    /// <summary>
    /// Realiza la configuración inicial de todos los componentes UI
    /// </summary>
    private void ConfiguracionInicial()
    {
        // Verifica que todas las referencias necesarias estén asignadas
        if (panelTutorial == null || textoTutorial == null || botonSiguiente == null || taskList == null || panelOscurecimiento == null)
        {
            Debug.LogError("[PracticaManager] Faltan referencias necesarias en el Inspector.");
            enabled = false;
            return;
        }

        // Configurar el Canvas del panel de oscurecimiento
        panelOscurecimientoCanvas = panelOscurecimiento.GetComponent<Canvas>();
        if (panelOscurecimientoCanvas == null)
        {
            panelOscurecimientoCanvas = panelOscurecimiento.AddComponent<Canvas>();
        }
        panelOscurecimientoCanvas.overrideSorting = true;
        panelOscurecimientoCanvas.sortingOrder = 1;

        // Configurar el RectTransform del panel de oscurecimiento
        if (panelOscurecimiento.TryGetComponent<RectTransform>(out var rectTransform))
        {
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;
        }

        // Configurar el Canvas del taskList
        /*taskListCanvas = taskList.GetComponent<Canvas>();
        if (taskListCanvas == null)
        {
            taskListCanvas = taskList.AddComponent<Canvas>();
        }
        taskListCanvas.overrideSorting = true;
        taskListCanvas.sortingOrder = 2;
*/
        panelTutorial.SetActive(false);
        botonSiguiente.gameObject.SetActive(false);
        textoTutorial.text = "";
        DesactivarResaltadoTaskList();
    }

    /// <summary>
    /// Actualiza el texto del botón según el paso actual
    /// </summary>
    private void ActualizarBotones()
    {
        if (botonSiguiente != null)
        {
            var textoBoton = botonSiguiente.GetComponentInChildren<TextMeshProUGUI>();
            if (textoBoton != null)
            {
                // Cambia el texto a "Finalizar" en el último paso
                textoBoton.text = (pasoActual == TutorialManager.PasosPracticaExamen.Length - 1) ? "Finalizar" : "Siguiente";
            }
        }
    }

    /// <summary>
    /// Finaliza el tutorial y regresa al menú principal
    /// </summary>
    private void FinalizarTutorial()
    {
        tutorialActivo = false;
        DesactivarResaltadoTaskList();
        panelTutorial.SetActive(false);
        botonSiguiente.gameObject.SetActive(false);
        
        // Carga la escena del menú principal
        SceneManager.LoadScene("2. Menu Principal Modulo(Ferroli)");
    }

    /// <summary>
    /// Activa el resaltado visual de la lista de tareas
    /// </summary>
    private void ResaltarTaskList()
    {
        if (taskList != null && panelOscurecimiento != null)
        {
            // Activar y configurar el panel de oscurecimiento
            panelOscurecimiento.SetActive(true);
            if (panelOscurecimiento.TryGetComponent<Image>(out var imagenPanel))
            {
                imagenPanel.color = new Color(0, 0, 0, 0.8f);
            }

            // Asegurar que el taskList esté por encima del oscurecimiento
            taskListCanvas.sortingOrder = panelOscurecimientoCanvas.sortingOrder + 1;

            // Añadir outline al taskList
            if (!taskList.TryGetComponent<Outline>(out var outline))
            {
                outline = taskList.AddComponent<Outline>();
            }
            outline.effectColor = new Color(0.2f, 0.6f, 1f, 1f);
            outline.effectDistance = new Vector2(2f, 2f);

            // Mantener el taskList visible y brillante
            if (taskList.TryGetComponent<Image>(out var imagen))
            {
                imagen.color = Color.white;
            }

            // Asegurar que los textos sean legibles
            var textos = taskList.GetComponentsInChildren<TextMeshProUGUI>();
            foreach (var texto in textos)
            {
                texto.color = Color.black;
                texto.fontStyle = FontStyles.Bold;
            }

            // Mantener el botón siguiente resaltado y asegurar que esté por encima de todo
            if (botonSiguiente != null)
            {
                // Configurar el Canvas del botón para que esté por encima de todo
                Canvas botonCanvas = botonSiguiente.gameObject.GetComponent<Canvas>();
                if (botonCanvas == null)
                {
                    botonCanvas = botonSiguiente.gameObject.AddComponent<Canvas>();
                }
                botonCanvas.overrideSorting = true;
                botonCanvas.sortingOrder = 10; // Asegurar que esté por encima de todo

                // Añadir un GraphicRaycaster si no lo tiene
                if (!botonSiguiente.gameObject.TryGetComponent<GraphicRaycaster>(out var raycaster))
                {
                    botonSiguiente.gameObject.AddComponent<GraphicRaycaster>();
                }

                // Añadir outline al botón
                if (!botonSiguiente.gameObject.TryGetComponent<Outline>(out var outlineBoton))
                {
                    outlineBoton = botonSiguiente.gameObject.AddComponent<Outline>();
                }
                outlineBoton.effectColor = new Color(1f, 0.5f, 0f, 1f); // Naranja
                outlineBoton.effectDistance = new Vector2(2f, 2f);

                // Hacer el texto más visible
                var textoBoton = botonSiguiente.GetComponentInChildren<TextMeshProUGUI>();
                if (textoBoton != null)
                {
                    textoBoton.fontStyle = FontStyles.Bold;
                }
            }
        }
    }

/// <summary>
/// Desactiva el resaltado visual de la lista de tareas
/// </summary>
    private void DesactivarResaltadoTaskList()
    {
        if (taskList != null)
        {
            if (panelOscurecimiento != null)
            {
                panelOscurecimiento.SetActive(false);
            }

            if (taskList.TryGetComponent<Outline>(out var outline))
            {
                Destroy(outline);
            }

            if (taskList.TryGetComponent<Image>(out var imagen))
            {
                imagen.color = Color.white;
            }

            var textos = taskList.GetComponentsInChildren<TextMeshProUGUI>();
            foreach (var texto in textos)
            {
                texto.color = Color.black;
                texto.fontStyle = FontStyles.Normal;
            }
        }
    }


private void ConfigurarBotones()
{
    if (botonSiguiente != null)
    {
        botonSiguiente.onClick.RemoveAllListeners(); // Limpiamos listeners previos
        botonSiguiente.onClick.AddListener(SiguientePaso);
    }
}

/// <summary>
/// Inicia el tutorial desde el primer paso
///
public void IniciarTutorial()
{
    if (tutorialActivo || !enabled) return;

    if (TutorialManager.PasosPracticaExamen == null || TutorialManager.PasosPracticaExamen.Length == 0)
    {
        Debug.LogError("[PracticaManager] No hay pasos de práctica definidos.");
        return;
    }

    tutorialActivo = true;
    pasoActual = 0;
    panelTutorial.SetActive(true);
    botonSiguiente.gameObject.SetActive(true);
    MostrarPasoActual();
    ActualizarBotones();
}

/// <summary>
/// Avanza al siguiente paso del tutorial o finaliza el tutorial si es el último paso
/// </summary>
private void SiguientePaso()
{
    
    Debug.Log("SiguientePaso llamado"); // Añadir este log
    
    if (!tutorialActivo || !enabled) return; 

    DesactivarResaltadoTaskList();
    pasoActual++;
    if (pasoActual < TutorialManager.PasosPracticaExamen.Length)
    {
        MostrarPasoActual();
        ActualizarBotones();
    }
    else
    {
        FinalizarTutorial();
    }
}

/// <summary>
/// Muestra el paso actual del tutorial en el texto y resalta el tasklist si corresponde
/// </summary>
private void MostrarPasoActual()
{
    if (textoTutorial != null && TutorialManager.PasosPracticaExamen != null && 
        pasoActual >= 0 && pasoActual < TutorialManager.PasosPracticaExamen.Length)
    {
        textoTutorial.text = TutorialManager.PasosPracticaExamen[pasoActual];
        
        // Resaltamos el tasklist en el paso 2
        if (pasoActual == 1) // Índice 1 corresponde al paso 2
        {
            ResaltarTaskList();
        }
        else
        {
            DesactivarResaltadoTaskList();
        }

        // Resaltar siempre el botón siguiente
        if (botonSiguiente != null)
        {
            // Añadir outline al botón
            if (!botonSiguiente.gameObject.TryGetComponent<Outline>(out var outline))
            {
                outline = botonSiguiente.gameObject.AddComponent<Outline>();
            }
            outline.effectColor = new Color(1f, 0.5f, 0f, 1f); // Naranja
            outline.effectDistance = new Vector2(2f, 2f);

            // Hacer el texto más visible
            var textoBoton = botonSiguiente.GetComponentInChildren<TextMeshProUGUI>();
            if (textoBoton != null)
            {
                textoBoton.fontStyle = FontStyles.Bold;
            }
        }
    }
}
}