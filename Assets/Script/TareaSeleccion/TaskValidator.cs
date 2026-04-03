// Este script gestiona la validacion de tareas durante un examen, permitiendo al usuario
// seleccionar objetos especificos de la caldera y verificando si las selecciones son correctas.
// Mantiene un registro de aciertos y fallos, y permite revisar las respuestas al finalizar.

using System.Collections.Generic;
using System.Collections;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Reflection;

public class TaskValidator : MonoBehaviour
{
    // Referencias a otros componentes necesarios
    [SerializeField] private CalderaCollector collector; // Recolector de objetos de la caldera
    [SerializeField] private TaskManager taskManager; // Gestor de tareas
    private int currentStepIndex = 0; // Indice del paso actual
    private Camera mainCamera; // Referencia a la camara principal
    private GameObject[] objetoTareas; // Array de objetos de tareas
    [SerializeField] private TextMeshProUGUI resultadoText; // Texto para mostrar resultados
    [SerializeField] private int totalExamen = 3; // Numero total de preguntas del examen
    private int numeroSelecciones = 0; // Contador de selecciones realizadas
    
    // Referencias a objetos de la interfaz
    [SerializeField] private GameObject botonFinalizar; // Boton para finalizar el examen
    [SerializeField] private GameObject panelResultado; // Panel que muestra el resultado
    [SerializeField] private GameObject rotacionCaldera; // Objeto que controla la rotacion de la caldera
    [SerializeField] private Material materialVerde; // Material para respuestas correctas
    [SerializeField] private Material materialRojo; // Material para respuestas incorrectas
    [SerializeField] private GameObject botonTerminar; // Boton para terminar la revision
    [SerializeField] private Sprite TickVerde; // Imagen para respuestas correctas
    [SerializeField] private Sprite AspaRoja; // Imagen para respuestas incorrectas
    
    // Diccionarios y listas para el seguimiento
    private Dictionary<GameObject, Material> materialesOriginales = new Dictionary<GameObject, Material>(); // Guarda los materiales originales
    private Dictionary<int, bool> taskDictionary = new Dictionary<int, bool>(); // Almacena el estado de las tareas
    private Dictionary<int, GameObject> objetosSeleccionados = new Dictionary<int, GameObject>(); // Guarda los objetos seleccionados
    
    // Variables de control
    public bool examenFinalizado = false; // Indica si el examen ha terminado
    [SerializeField] private HideShowButton hideShowButton; // Control de visibilidad de botones
    [SerializeField] private List<Task> tareas = new List<Task>(); // Lista de tareas del examen
    private List<GameObject> objectTaskList; // Lista de objetos de tareas
    private TaskList tasklist; // Lista de tareas
    private int fallos = 0; // Contador de fallos
    private int aciertos = 0; // Contador de aciertos
    [SerializeField] private GuardarYCargar guardado; // Sistema de guardado
    private bool modoRevision = false; // Indica si esta en modo revision

    private void Start()
    {
        // Inicializacion de componentes y variables
        mainCamera = Camera.main;

        // Verificacion del collector
        if (collector == null)
        {
            Debug.Log("Collector no esta asignado en TaskValidator");
            return;
        }

        // Configuracion inicial de las tareas
        List<GameObject> objetosCaldera = collector.objetosEnCaldera;
        botonFinalizar.SetActive(false);

        // Verificacion de objetos disponibles
        if (objetosCaldera == null || objetosCaldera.Count == 0)
        {
            Debug.Log("No hay objetos en la caldera");
            return;
        }else if (objetosCaldera.Count < totalExamen){
            totalExamen = objetosCaldera.Count;
        } 

        // Mezcla aleatoria de objetos y creacion de tareas
        Shuffle(objetosCaldera);
        tareas.Clear();

        // Creacion de tareas individuales
        for (int i = 0; i < totalExamen; i++)
        {
            Task nuevaTarea = ScriptableObject.CreateInstance<Task>();
            nuevaTarea.Summary = $"Seleccionar {objetosCaldera[i].name}";
            nuevaTarea.Check = false;
            nuevaTarea.Page = i;
            nuevaTarea.Objeto = objetosCaldera[i];
            tareas.Add(nuevaTarea);
        }

        // Asignacion de tareas al gestor
        if (taskManager != null)
        {
            taskManager.task = new List<Task> (tareas);
        }
    }

    // Metodo para mezclar aleatoriamente la lista de objetos
    private void Shuffle(List<GameObject> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int randomIndex = Random.Range(i, list.Count);
            GameObject temp = list[i];
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }

    // Metodo para validar la seleccion de un objeto
    public void ValidarSeleccion(GameObject objetoClicado)
    {
        objetoTareas = hideShowButton.objetosTarea;

        if (numeroSelecciones < tareas.Count)
        {
            bool esUltimaSeleccion = (numeroSelecciones == tareas.Count - 1);

            // Manejo de la ultima seleccion
            if (esUltimaSeleccion)
            {
                // Validacion de la ultima seleccion
                if (objetoClicado == tareas[numeroSelecciones].Objeto)
                {
                    aciertos++;
                    tareas[numeroSelecciones].Check = false;
                    TaskManager.Instance.TaskSwapCheck(tareas[numeroSelecciones]);
                    taskDictionary.Add(numeroSelecciones, true);
                    objetoTareas[numeroSelecciones].transform.Find("CheckAnim").gameObject.SetActive(true);
                    objetosSeleccionados[numeroSelecciones] = objetoClicado;
                }
                else
                {
                    fallos++;
                    tareas[numeroSelecciones].Check = false;
                    TaskManager.Instance.TaskSwapCheck(tareas[numeroSelecciones]);
                    taskDictionary.Add(numeroSelecciones, false);
                    objetoTareas[numeroSelecciones].transform.Find("CheckAnim").gameObject.SetActive(true);
                    objetosSeleccionados[numeroSelecciones] = objetoClicado;
                }

                // Finalizacion del examen
                resultadoText.text = "Todas las tareas finalizadas, pulse comprobar para ver el resultado";
                botonFinalizar.SetActive(true);
                StartCoroutine(FinalizarUltimaSeleccion(objetoClicado));
                return;
            }
            else
            {
                objetoClicado.GetComponent<InteractuablesExamen>().ActivarObjeto();
            }
            
            // Validacion de selecciones normales
            if (objetoClicado == tareas[numeroSelecciones].Objeto)
            {
                aciertos++;
                tareas[numeroSelecciones].Check = false;
                TaskManager.Instance.TaskSwapCheck(tareas[numeroSelecciones]);
                objetoTareas[numeroSelecciones + 1].SetActive(true);
                taskDictionary.Add(numeroSelecciones, true);
                objetoTareas[numeroSelecciones].transform.Find("CheckAnim").gameObject.SetActive(true);
                objetosSeleccionados[numeroSelecciones] = objetoClicado;
            }
            else
            {
                fallos++;
                tareas[numeroSelecciones].Check = false;
                TaskManager.Instance.TaskSwapCheck(tareas[numeroSelecciones]);
                objetoTareas[numeroSelecciones + 1].SetActive(true);
                taskDictionary.Add(numeroSelecciones, false);
                objetoTareas[numeroSelecciones].transform.Find("CheckAnim").gameObject.SetActive(true);
                objetosSeleccionados[numeroSelecciones] = objetoClicado;
            }
            
            numeroSelecciones++;
        }
    }

    // Corrutina para manejar la finalizacion de la ultima seleccion
    private IEnumerator FinalizarUltimaSeleccion(GameObject objetoClicado)
    {
        var interactuable = objetoClicado.GetComponent<InteractuablesExamen>();
        interactuable.ActivarObjeto();
        
        yield return new WaitForEndOfFrame();
        yield return new WaitForSeconds(0.5f);
        
        examenFinalizado = true;
        rotacionCaldera.transform.GetComponent<Caldera>().RotacionOrigen();
    }

    // Metodo para finalizar el examen y mostrar resultados
    public void FinalizarExamen()
    {
        objetoTareas = hideShowButton.objetosTarea;

        // Muestra el resultado final
        resultadoText.text = "";
        resultadoText.text = $"Resultado final:\nAciertos: {aciertos} - Fallos: {fallos}";
        
        // Actualiza los iconos de las tareas
        foreach (var tarea in taskDictionary)
        {
            if (tarea.Value)
            {
                objetoTareas[tarea.Key].transform.Find("CheckAnim").GetComponent<Image>().sprite = TickVerde;
            }
            else
            {
                objetoTareas[tarea.Key].transform.Find("CheckAnim").GetComponent<Image>().sprite = AspaRoja;
            }
        }
        
        // Configura la interfaz para el modo revision
        panelResultado.SetActive(true);
        botonFinalizar.SetActive(false);
        botonTerminar.SetActive(true);
        modoRevision = true;
        GuardarResultado();
    }

    // Metodo para guardar el resultado del examen
    private void GuardarResultado()
    {
        guardado.GuardarResultado(aciertos, fallos);
    }

    // Metodo para revisar una tarea especifica
    public void RevisarTarea(int indiceTarea)
    {
        if (!modoRevision || !taskDictionary.ContainsKey(indiceTarea)) return;

        var objetoUsuario = objetosSeleccionados.ContainsKey(indiceTarea) ? objetosSeleccionados[indiceTarea] : null;
        var correcto = taskDictionary[indiceTarea];
        var objetoCorrecto = tareas[indiceTarea].Objeto;

        // Aplica los materiales de revision
        if (!correcto && objetoUsuario != null && objetoUsuario != objetoCorrecto)
        {
            if (!materialesOriginales.ContainsKey(objetoUsuario))
                materialesOriginales[objetoUsuario] = objetoUsuario.GetComponent<Renderer>().material;

            if (!materialesOriginales.ContainsKey(objetoCorrecto))
                materialesOriginales[objetoCorrecto] = objetoCorrecto.GetComponent<Renderer>().material;

            objetoUsuario.GetComponent<Renderer>().material = materialRojo;
            objetoCorrecto.GetComponent<Renderer>().material = materialVerde;
        }
        else if (objetoCorrecto != null)
        {
            if (!materialesOriginales.ContainsKey(objetoCorrecto))
                materialesOriginales[objetoCorrecto] = objetoCorrecto.GetComponent<Renderer>().material;

            objetoCorrecto.GetComponent<Renderer>().material = materialVerde;
        }
    }

    // Metodo para restaurar los materiales originales
    public void RestaurarMateriales(int indiceTarea)
    {
        var objetoUsuario = objetosSeleccionados.ContainsKey(indiceTarea) ? objetosSeleccionados[indiceTarea] : null;
        var objetoCorrecto = tareas[indiceTarea].Objeto;

        // Restaura los materiales a su estado original
        if (objetoUsuario != null && materialesOriginales.ContainsKey(objetoUsuario))
            objetoUsuario.GetComponent<Renderer>().material = materialesOriginales[objetoUsuario];

        if (objetoCorrecto != null && materialesOriginales.ContainsKey(objetoCorrecto))
            objetoCorrecto.GetComponent<Renderer>().material = materialesOriginales[objetoCorrecto];
    }
}