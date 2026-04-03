using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Gestiona el sistema de tutorial interactivo para la aplicación de Calderas Ferroli.
/// Controla la secuencia de pasos, resaltado de elementos y la interacción del usuario.
/// </summary>
public class TutorialManager : MonoBehaviour
{
    #region Variables Serializadas

    [Header("Referencias UI")]
    [SerializeField] private GameObject panelTutorial;        // Panel principal que contiene la interfaz del tutorial
    [SerializeField] private TextMeshProUGUI textoTutorial;  // Texto que muestra las instrucciones actuales
    [SerializeField] private Button botonSiguiente;          // Botón para avanzar al siguiente paso
    [SerializeField] private Button botonTutorial;           // Botón para iniciar/reiniciar el tutorial

   

    [Header("Configuración")]
    [SerializeField] private float tiempoEspera = 0.5f;      // Tiempo de espera entre transiciones
    [SerializeField] private float velocidadTransicion = 1f; // Velocidad de las animaciones de transición

    [Header("Efectos Visuales")]
    [SerializeField] private GameObject panelOscurecimiento; // Panel para oscurecer elementos no focales
    [SerializeField] private float opacidadOscurecimiento = 0.8f; // Nivel de opacidad del oscurecimiento

    [Header("Referencias Interfaz Principal")]
    [SerializeField] private GameObject panelLeyenda;        // Panel que muestra los controles disponibles
    [SerializeField] private Button botonLeyenda;           // Botón para mostrar/ocultar la leyenda    
    [SerializeField] private GameObject modeloCalderaInteractiva; // Versión interactiva del modelo
    [SerializeField] private GameObject calderaNormal;       // Versión estática del modelo
    [SerializeField] private GameObject panelTooltip;        // Panel de información detallada de componentes

    #endregion

    #region Variables Privadas

    private int pasoActual = 0;                // Índice del paso actual en el tutorial
    private string[] pasosTutorial;            // Array que contiene todos los textos del tutorial
    private bool tutorialActivo = false;       // Estado de activación del tutorial

    #endregion

    /// <summary>
    /// Inicialización al comenzar
    /// </summary>
    private void Start()
    {
        InicializarPasosTutorial();
        ConfigurarBotones();
        ConfiguracionInicial();
        
        // Iniciar el tutorial automáticamente si estamos en la escena correcta
        if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "2.6.1 Tutorial Enciclopedia")
        {
            StartCoroutine(InicializarTutorialDespuesDeEscena());
            tutorialActivo = true;
        }
    }

    /// <summary>
    /// Configura el estado inicial de la interfaz
    /// </summary>
    private void ConfiguracionInicial()
    {
        panelTutorial.SetActive(false);         // Oculta el panel principal
        botonTutorial.interactable = true;      // Habilita el botón de inicio
        botonSiguiente.gameObject.SetActive(false); // Oculta el botón de siguiente
        textoTutorial.text = "";                // Limpia el texto
        
        // Ocultar el botón de leyenda al inicio
        if (botonLeyenda != null)
        {
            botonLeyenda.gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// Inicia la secuencia del tutorial
    /// </summary>
    public void IniciarTutorial()
    {
        if (tutorialActivo) return;            // Evita iniciar si ya está activo
        
        tutorialActivo = true;
        
        // Desactivar la interfaz antes de cambiar de escena
        if (panelTutorial != null)
            panelTutorial.SetActive(false);
        if (botonSiguiente != null)
            botonSiguiente.gameObject.SetActive(false);
        
        // Cargar la escena del tutorial e iniciar automáticamente
        UnityEngine.SceneManagement.SceneManager.LoadScene("2.6.1 Tutorial Enciclopedia");
        StartCoroutine(InicializarTutorialDespuesDeEscena());
    }

    private IEnumerator InicializarTutorialDespuesDeEscena()
    {
        // Esperar un frame para asegurar que la escena esté cargada
        yield return new WaitForEndOfFrame();
        
        pasoActual = 0;                        // Reinicia al primer paso
        panelTutorial.SetActive(true);         // Muestra el panel
        
        // Configurar el ColorBlock para mantener el mismo color cuando está deshabilitado
        if (botonTutorial != null)
        {
            ColorBlock colores = botonTutorial.colors;
            colores.disabledColor = colores.normalColor;
            botonTutorial.colors = colores;
            botonTutorial.interactable = false;    // Deshabilita el botón de inicio
        }
        
        botonSiguiente.gameObject.SetActive(true); // Muestra el botón de siguiente
        MostrarPasoActual();                   // Muestra el primer paso
    }

    private void InicializarPasosTutorial()
    {
        pasosTutorial = new string[]
        {
            // Paso 1 - Bienvenida
            "Bienvenidos al tutorial interactivo de Instalacion de Calderas Ferroli, a continuacion aprenderas a utilizar la intefraz con la que podras aprender la forma de los componentes de una Caldera Ferroli.",
            
            // Paso 1.1 - Introducción al Modo Práctica
            "Posteriormente podras practicar identificandolas a ciegas en el modo practica.",
            
            // Paso 2 - Funcionalidades Generales
            "A continuacion haremos una visita por las funcionalidades Basicas y la Interfaz del Usuario para que tu experiencia sea lo mas facil posible.",
            
            // Paso 3 - Tutorial
            "Desde aqui podras acceder de nuevo a este tutorial en un futuro (Durante el Tutorial el boton esta desactivado)",
            
            // Paso 4 - Interfaz Principal
            "Dentro de los elementos comunes de la Enciclopedia y la Practica podemos encontrar las siguientes funcionalidades;\n \n La Leyenda, donde podras consultar de un vistazo las los comandos para interactuar con la caldera, y el modelo 3D de la Caldera con la que interactuar.",
            
            // Paso 4.1 - Leyenda
            "En la leyenda encontrarás todos los comandos necesarios para interactuar con la caldera. Tómese un momento para revisarlos.",
            
            // Paso 4.2 - Modelo 3D
            "Este es el modelo 3D de la caldera con el que podrás interactuar. \n \n A continuación te explicaremos todos los controles disponibles.",
            
            // Paso 4.2.1 - Ventana Informativa
            "En esta pantalla además de las funcionalidades generales tendrás una ventana informativa que te dirá en cada momento sobre qué elemento estás inspeccionando, así como una información detallada del mismo, según el fabricante.",

            // Paso 4.3 - Control de Puerta
            "Haz Click Izquierdo sobre la puerta para abrirla.",

            // Paso 4.4 - Controles de Rotación
            "Pulsa Ctrl Izq + Click Derecho sobre la caldera para rotarla en cualquier momento.",                                
            
            // Paso 4.5 - Restablecer posición caldera 
            "Pulsa Ctrl Izq + Click izquierdo para restablecer la posición de la caldera.", 

            // Paso 4.6 - Preselección
            "Pon el cursor sobre los componentes para preseleccionarlos. Verás como se ilumina en verde.",
            
            // Paso 4.7 - Selección
            "Haz Click Izquierdo sobre uno de los componentes para seleccionarlo. Verás como se separa y ahora podrás examinarlo.",
            
            // Paso 4.8 - Rotación de Componente
            "Haz Click Derecho, mantenlo pulsado y arrastra el ratón para rotarlo. Así podrás inspeccionarlo de manera más detallada.",
            
            // Paso 4.9 - Zoom
            "Haz Scroll para acercar el componente.",
            
            // Paso 4.10 - Ocultar Componente
            "Pulsa la tecla \"O\" sobre un componente para ocultar parcialmente dicha pieza y poder inspeccionar más a fondo.",
            
            // Paso 4.11 - Mostrar Componentes
            "Pulsa la tecla \"J\" para volver a mostrar todos los componentes anteriormente ocultados."
        };
    }

    // Añadir esta variable estática para los pasos del modo práctica
    public static string[] PasosPracticaExamen = new string[]
    {
        // Paso 1 - Introducción al Modo Práctica
        "En esta pantalla podrás practicar tus conocimientos...",
        
        // Paso 2 - Tablón de Piezas
        "A la izquierda podrás ver El Tablón con la lista de Piezas que tendrás que identificar, irán apareciendo a medida que las vayas seleccionando.",
        
        // Paso 3 - Proceso de Selección
        "Cuando selecciones una pieza y se despegue de Caldera aparecerá un botón de \"Seleccionar\" a la Derecha del panel, pulsando sobre este botón confirmarás tu selección y aparecerá en la lista el siguiente objeto a identificar.",

        // Paso 4 - Botón de Comprobación
        "Cuando hayas seleccionado todos los objetos de la lista aparecerá el botón de \"Comprobar\" en el Tablón.",

        // Paso 5 - Resultados
        "Al pulsar el botón de Comprobar, se mostrará el total de Aciertos y Fallos que hayas tenido en el ejercicio.",

        // Paso 6 - Finalizar Ejercicio
        "Por ultimo cuando ya hayas comprobado tus estadisticas aparecera el botón de \"Finalizar Ejercicio\", el cual guardara tus Estadisticas que posteriormente podras consultar y te devolvera al menu principal de Ferroli donde podras seguir Practicando o aprendiendo a tu ritmo.",

        // Paso 7 - Cierre
        "Muchas gracias por prestar atencion a este pequeño tutorial y esperamos que tu experiencia con esta aplicacion ayude a la consolidacion de tus conocimientos teoricos sobre los modelos de caldera presentados."
    };

    // Mantener TextoPracticaExamen para compatibilidad, pero ahora concatena todos los pasos
    public static string TextoPracticaExamen = string.Join("\n\n", PasosPracticaExamen);

    private void FinalizarTutorial()
    {
        tutorialActivo = false;
        botonTutorial.interactable = true;
        DesactivarTodosLosResaltados();
        botonSiguiente.gameObject.SetActive(false);
        // Cargar la escena del modo práctica
        UnityEngine.SceneManagement.SceneManager.LoadScene("2.6.2 TutorialPractica");
    }

    private void ConfigurarBotones()
    {
        if (botonSiguiente != null)
            botonSiguiente.onClick.AddListener(SiguientePaso);
        
        if (botonTutorial != null)
            botonTutorial.onClick.AddListener(IniciarTutorial);
    }

    

    private void SiguientePaso()
    {
        if (!tutorialActivo) return;

        pasoActual++;
        if (pasoActual < pasosTutorial.Length)
        {
            MostrarPasoActual();
            ActualizarBotones();
        }
        else
        {
            FinalizarTutorial();
        }
    }

    private void MostrarPasoActual()
    {
        if (textoTutorial != null && pasoActual < pasosTutorial.Length)
        {
            textoTutorial.text = pasosTutorial[pasoActual];
            ResaltarElementosSegunPaso(); // Añadimos esta línea
        }
    }

    private void ActualizarBotones()
    {
        if (botonSiguiente != null)
        {
            botonSiguiente.GetComponentInChildren<TextMeshProUGUI>().text = 
                (pasoActual == pasosTutorial.Length - 1) ? "Finalizar" : "Siguiente";
        }
    }



    private void OnDestroy()
    {
        if (botonSiguiente != null)
            botonSiguiente.onClick.RemoveListener(SiguientePaso);
        
        if (botonTutorial != null)
            botonTutorial.onClick.RemoveListener(IniciarTutorial);
    }

        private void ResaltarElementoLeyenda(GameObject elemento)
        {
            if (elemento == null) return;
            
            // Detener corrutinas previas
            DetenerCorrutinasElemento(elemento);
            
            // Configurar el canvas para mantenerlo por encima
            if (!elemento.TryGetComponent<Canvas>(out var elementCanvas))
            {
                elementCanvas = elemento.AddComponent<Canvas>();
                elemento.AddComponent<GraphicRaycaster>();
            }
            elementCanvas.overrideSorting = true;
            elementCanvas.sortingOrder = 10;        
        }
   
    private bool tooltipActivado = false;

    private void ResaltarElementosSegunPaso()
    {
        // Guardamos el estado del tooltip antes de desactivar los resaltados
        bool tooltipEstaba = tooltipActivado && panelTooltip != null && panelTooltip.activeSelf;
        
        // Desactivamos todos los resaltados excepto el tooltip si está activo
        foreach (var elemento in corrutinasActivas.Keys.ToList())
        {
            if (!(tooltipEstaba && elemento == panelTooltip))
            {
                DesactivarResaltado(elemento);
            }
        }
        corrutinasActivas.Clear();
    
        // Restauramos el tooltip si estaba activo
        if (tooltipEstaba)
        {
            panelTooltip.SetActive(true);
            ResaltarElementoLeyenda(panelTooltip);
        }
    
        switch (pasoActual)
        {
            case 3: // Tutorial
                ResaltarElemento(botonTutorial.gameObject);
                break;
            case 4: // Interfaz Principal
                ResaltarElemento(panelLeyenda);
                
                break;
            case 5: // Leyenda
                if (botonLeyenda != null)
                {
                    botonLeyenda.gameObject.SetActive(true); // Mostrar el botón
                    botonLeyenda.interactable = true;
                    ResaltarElemento(botonLeyenda.gameObject);
                    botonLeyenda.onClick.Invoke();
                    ResaltarElementoLeyenda(panelLeyenda);
                }
                break;
            case 6: // Modelo 3D
                if (calderaNormal != null && modeloCalderaInteractiva != null)
                {
                    calderaNormal.SetActive(false);
                    modeloCalderaInteractiva.SetActive(true);
                }
                
                break;
            case 7: // Ventana Informativa
                if (panelTooltip != null)
                {
                    tooltipActivado = true;
                    panelTooltip.SetActive(true);
                    ResaltarElementoLeyenda(panelTooltip);
                }
                
                break;
            case 8: // Control de Puerta
            case 9: // Rotación
            case 10: // Restablecer posición
            case 11: // Preselección
            case 12: // Selección
            case 13: // Rotación Componente
            case 14: // Zoom
            case 15: // Ocultar
            case 16: // Mostrar
                
                break;
        }
    }

    /// <summary>
    /// Aplica efectos visuales de resaltado a un elemento
    /// </summary>
    private readonly Dictionary<GameObject, List<Coroutine>> corrutinasActivas = new();
    
    private void ResaltarElemento(GameObject elemento)
    {
        if (elemento == null) return;
        
        // Detener todas las corrutinas previas del elemento
        DetenerCorrutinasElemento(elemento);
        
        // Configurar el panel de oscurecimiento con opacidad fija
        if (panelOscurecimiento != null)
        {
            panelOscurecimiento.SetActive(true);
            if (panelOscurecimiento.TryGetComponent<Image>(out var imagenPanel))
            {
                imagenPanel.color = new Color(0, 0, 0, 0.7f);
            }
        }

        // Añadir efecto de brillo al botón
        if (elemento.TryGetComponent<Button>(out var boton))
        {
            var textoBoton = boton.GetComponentInChildren<TextMeshProUGUI>();
            if (textoBoton != null)
            {
                textoBoton.fontStyle = FontStyles.Bold;
                // Guardamos el color original del texto
                Color colorOriginal = textoBoton.color;
                textoBoton.color = colorOriginal;
            }

            // Guardamos el color original del botón
            if (boton.TryGetComponent<Image>(out var imagenBoton))
            {
                Color colorOriginalBoton = imagenBoton.color;
                imagenBoton.color = colorOriginalBoton;
            }

            // Añadir o actualizar el componente Outline para un resaltado más visible
            var outline = elemento.GetComponent<Outline>() ?? elemento.AddComponent<Outline>();
            outline.effectColor = new Color(1f, 0.5f, 0f, 1f); // Naranja
            outline.effectDistance = new Vector2(3, 3);
            outline.useGraphicAlpha = true;
        }
    }

    private void DesactivarTodosLosResaltados()
    {
        // Desactivar el panel de oscurecimiento
        if (panelOscurecimiento != null)
        {
            panelOscurecimiento.SetActive(false);
        }
        
        // Desactivar todos los resaltados
        foreach (var elemento in corrutinasActivas.Keys.ToList())
        {
            DesactivarResaltado(elemento);
        }
        corrutinasActivas.Clear();
    }

    private void DesactivarResaltado(GameObject elemento)
    {
        if (elemento == null) return;
        
        // Detener todas las corrutinas del elemento
        DetenerCorrutinasElemento(elemento);
        
        // Restaurar el texto del botón si existe
        if (elemento.TryGetComponent<Button>(out var boton))
        {
            var textoBoton = boton.GetComponentInChildren<TextMeshProUGUI>();
            if (textoBoton != null)
            {
                textoBoton.color = Color.white;
                textoBoton.fontStyle = FontStyles.Normal;
            }
        }
        
        // Eliminar componentes temporales
        if (elemento.TryGetComponent<Canvas>(out var elementCanvas))
        {
            if (elemento.TryGetComponent<GraphicRaycaster>(out var raycaster))
                Destroy(raycaster);
            Destroy(elementCanvas);
        }
    
        // Eliminar outline
        if (elemento.TryGetComponent<Outline>(out var outline))
            Destroy(outline);
    }

    private void DetenerCorrutinasElemento(GameObject elemento)
    {
        if (corrutinasActivas.TryGetValue(elemento, out var corrutinas))
        {
            foreach (var corrutina in corrutinas)
            {
                if (corrutina != null)
                {
                    StopCoroutine(corrutina);
                }
            }
            corrutinas.Clear();
        }
    }
}