// Este script maneja la interaccion con objetos durante el examen, permitiendo moverlos a primer plano,
// rotarlos, hacer zoom y seleccionarlos. Solo funciona cuando la puerta esta abierta y gestiona un sistema
// de validacion de tareas para el examen.

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InteractuablesExamen : MonoBehaviour
{
    // Variables para controlar las velocidades de movimiento, rotacion y zoom
    [SerializeField] private float velocidadMovimiento = 5f;
    [SerializeField] private float velocidadRotacion = 4f;
    [SerializeField] private float velocidadZoom = 100f;
    [SerializeField] private Puerta puerta; // Referencia al script de la puerta para verificar su estado
    
    // Variable estatica para asegurar que solo un objeto este en primer plano
    private static InteractuablesExamen primerPlano = null;
    
    // Variables de control de estado y posicion
    private bool moviendo = false; // Indica si el objeto esta en movimiento
    public bool enPrimerPlano = false; // Indica si el objeto esta en primer plano
    private Vector3 posicionInicial; // Almacena la posicion inicial del objeto
    private Vector3 posicionObjetivo; // Almacena la posicion a la que se debe mover el objeto
    private Quaternion rotacionInicial; // Almacena la rotacion inicial del objeto
    private Camera camara;
    private ToolTip toolTip; // Referencia al componente que muestra informacion del objeto
    [SerializeField] private TMPro.TMP_FontAsset fuente;
    
    [SerializeField] private TaskValidator taskValidator; // Componente que valida las tareas del examen
    
    // Variables para el boton de seleccion
    private GameObject selectButton;
    private Canvas canvas;
    
    // Configuracion del boton de seleccion
    private Vector2 posicionBoton = new Vector2(0.75f, 0.7f);
    private Vector2 tamañoBoton = new Vector2(160, 30);
    private Vector3 escalaBoton = new Vector3(2.001151f, 2.621109f, 1f);
    private Color colorBoton = new Color(243f/255f,113f/255f,34f/255f);
    private Color colorTextoBoton = Color.black;

    private void Start()
    {
        // Inicializacion de variables y componentes
        posicionInicial = transform.localPosition;
        rotacionInicial = transform.localRotation;
        camara = Camera.main;
        toolTip = GetComponent<ToolTip>();
        
        // Busca la puerta si no esta asignada
        if (puerta == null)
        {
            puerta = GameObject.FindObjectOfType<Puerta>();
        }
        
        // Busca el validador de tareas si no esta asignado
        if (taskValidator == null)
        {
            taskValidator = FindObjectOfType<TaskValidator>();
        }

        // Creacion y configuracion del boton de seleccion
        Canvas canvas = GameObject.FindGameObjectWithTag("TaskCanvas").GetComponent<Canvas>();
        selectButton = new GameObject("SelectButton");
        selectButton.transform.SetParent(canvas.transform, false);
        
        // Configuracion de la imagen del boton
        Image buttonImage = selectButton.AddComponent<Image>();
        buttonImage.color = colorBoton;
        Button button = selectButton.AddComponent<Button>();
        
        // Configuracion del RectTransform del boton
        RectTransform rectTransform = selectButton.GetComponent<RectTransform>();
        rectTransform.anchorMin = posicionBoton;
        rectTransform.anchorMax = posicionBoton;
        rectTransform.pivot = new Vector2(0.5f, 0.5f);
        rectTransform.sizeDelta = tamañoBoton;
        rectTransform.localScale = escalaBoton;
        
        // Configuracion del texto del boton
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(selectButton.transform, false);
        TMPro.TextMeshProUGUI text = textObj.AddComponent<TMPro.TextMeshProUGUI>();
        text.text = "Seleccionar";
        text.color = colorTextoBoton;
        text.fontSize = 14;
        text.alignment = TMPro.TextAlignmentOptions.Center;
        text.font = fuente;

        // Configuracion del RectTransform del texto
        RectTransform textRectTransform = text.GetComponent<RectTransform>();
        textRectTransform.anchorMin = Vector2.zero;
        textRectTransform.anchorMax = Vector2.one;
        textRectTransform.sizeDelta = Vector2.zero;
        textRectTransform.localScale = Vector3.one;
        
        // Asignacion del evento de click y desactivacion inicial del boton
        button.onClick.AddListener(OnSelectButtonClick);
        selectButton.SetActive(false);
    }

    // Metodo para activar la interaccion con el objeto
    public void ActivarObjeto()
    {
        if (puerta.abierta)
        {
            if (!enPrimerPlano)
            {
                // Si ya hay un objeto en primer plano, no hace nada
                if (primerPlano != null)
                {
                    return;
                }
                // Mueve el objeto frente a la camara
                posicionObjetivo = camara.transform.position + camara.transform.forward * 50f;
                enPrimerPlano = true;
                primerPlano = this;
                toolTip.MostrarTooltipEnPrimerPlano();
            }
            else
            {
                // Devuelve el objeto a su posicion original
                posicionObjetivo = posicionInicial;
                enPrimerPlano = false;
                primerPlano = null;
                toolTip.OcultarTooltipEnPrimerPlano();
                selectButton.SetActive(false);
            }

            moviendo = true;
        }
        else
        {
            Debug.Log("No se puede activar el objeto porque la puerta esta cerrada.");
        }
    }

    private void Update()
    {
        // Maneja el movimiento suave del objeto
        if (moviendo)
        {
            transform.position = Vector3.Lerp(transform.position, posicionObjetivo, velocidadMovimiento);
            
            // Verifica si el objeto llego a su destino
            if (Vector3.Distance(transform.position, posicionObjetivo) < 0.05f)
            {
                transform.position = posicionObjetivo;
                moviendo = false;
                if (!enPrimerPlano)
                {
                    transform.localRotation = rotacionInicial;
                    transform.localPosition = posicionInicial;
                }
            }
        }

        // Si el objeto esta en primer plano, permite rotacion y zoom
        if (enPrimerPlano)
        {
            Rotar();
            Zoom();

            // Controla la visibilidad del boton de seleccion
            if (!taskValidator.examenFinalizado)
            {
                selectButton.SetActive(true);
            }
            else
            {
                selectButton.SetActive(false);
            }
        }
    }

    // Maneja la rotacion del objeto con el raton
    private void Rotar()
    {
        if(Input.GetMouseButton(1))
        {
            float movimientoY = Input.GetAxis("Mouse Y") * velocidadRotacion;
            float movimientoX = Input.GetAxis("Mouse X") * velocidadRotacion;
            transform.Rotate(Vector3.down, movimientoX, Space.World);
            transform.Rotate(camara.transform.right, movimientoY, Space.World);
        }
    }

    // Maneja el zoom del objeto con la rueda del raton
    private void Zoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.01f)
        {
            Vector3 direccion = Camera.main.transform.forward;
            Vector3 nuevaPosicion = transform.position + direccion * scroll * velocidadZoom;
            float distanciaActual = Vector3.Distance(Camera.main.transform.position, nuevaPosicion);
            if (distanciaActual > 20f && distanciaActual < 65f)
            {
                transform.position = nuevaPosicion;
            }
        }
    }

    // Metodo estatico para obtener el objeto actual en primer plano
    public static InteractuablesExamen ObtenerObjetoEnPrimerPlano()
    {
        return primerPlano;
    }

    // Maneja el evento de click en el boton de seleccion
    public void OnSelectButtonClick()
    {
        if (enPrimerPlano && taskValidator != null)
        {
            taskValidator.ValidarSeleccion(gameObject);          
        }
    }
}
