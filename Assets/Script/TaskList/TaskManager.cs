// Este script gestiona el sistema de tareas del simulador, controlando la creación, 
// validación y estado de las tareas. Maneja la navegación entre páginas de tareas, 
// la interacción con las casillas de verificación y la sincronización con otros componentes 
// como el validador de tareas y el colector de la caldera. 
// Implementa un patrón Singleton para asegurar una única instancia del gestor de tareas.
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using System.Linq;
using UnityEngine.UI;
using TMPro;
using System.Runtime.InteropServices;

public class TaskManager : MonoBehaviour
{
    // Referencia al colector de objetos de la caldera
    [SerializeField] private CalderaCollector calderaCollector;
    private int objetosEnCaldera;

    // Lista de tareas serializadas para el inspector de Unity
    [SerializeField] private List<Task> tareas = new List<Task>();

    // Referencias a componentes de la interfaz
    public HideShowButton hideShowButton;
    public static TaskManager Instance;
    public List<Task> task = new List<Task>();
    public bool manual = false;
    private List<GameObject> objectTaskList = new List<GameObject>();
    public List<GameObject> ObjectTaskList
    {
        get { return objectTaskList; }
        set { objectTaskList = value; }
    }

    // Texturas para las casillas de verificación
    public Texture2D uncheckedCB;
    public Texture2D checkedCB;
    public Task[] taskTest;

    // Variables para la gestión del examen y la navegación
    public int totalExamen;
    [SerializeField] private GameObject arrowNext;
    [SerializeField] private GameObject arrowPrev;
    public PaperInstantiator paperInstantiator;
    public PageManager pageManager;
    [SerializeField] private AnimationCurve curve;
    public GameObject pageCount;

    public TaskValidator validator;

    // Al despertar, crea el singleton y verifica si las tareas se gestionan automática o manualmente
    private void Awake()
    {
        validator = FindObjectOfType<TaskValidator>();

        Instance = this;
        task.Clear();
        tareas.Clear();

        objetosEnCaldera = calderaCollector.objetosEnCalderaCount;

        Debug.Log("Objetos en taskvalidator: " + totalExamen);

        // Ajusta el total de examen si excede los objetos disponibles
        if (totalExamen > objetosEnCaldera){
            totalExamen = objetosEnCaldera;
        } 

        // Crea tareas automáticamente si no está en modo manual
        if (manual == false){
            for (int i = 0; i < totalExamen; i++)
            {
                Task nuevaTarea = ScriptableObject.CreateInstance<Task>();
                nuevaTarea.Summary = $"Tarea {i+1}";
                nuevaTarea.Check = false;
                tareas.Add(nuevaTarea);
            }

            task = new List<Task>(tareas);
        }
    }

    // Método para alternar entre marcado y desmarcado de una tarea
    public void TaskSwapCheck(Task tk)
    {
        int index = task.IndexOf(tk);
        RawImage checkBox = ObjectTaskList[index].GetComponentInChildren<RawImage>();

        task[index].Check = !task[index].Check;
        if (task[index].Check == true)
        {
            checkBox.texture = checkedCB;
        }
        else
        {
            checkBox.texture = uncheckedCB;
        }
    }
    
    // Método para marcar una tarea como completada
    public void TaskChecker(Task tk)
    {
        int index = task.IndexOf(tk);

        if (task[index].Check == false)
        {
            // Si la tarea está en una página posterior, avanza
            if (task[index].Page > pageManager.ActualPage)
            {
                Debug.Log("Moviendo pagina");
                StartCoroutine(MovePaperNext(paperInstantiator.PaperList[pageManager.ActualPage].transform.position, paperInstantiator.PaperList[pageManager.ActualPage].transform.position + new Vector3(-400, -400, 0), 0.2f, tk));
            }
            // Si la tarea está en la página actual, la marca
            else if (task[index].Page == pageManager.ActualPage)
            {
                RawImage checkBox = ObjectTaskList[index].GetComponentInChildren<RawImage>();
                task[index].Check = !task[index].Check;
                checkBox.texture = checkedCB;
            }
            // Si la tarea está en una página anterior, retrocede
            else
            {
                Debug.Log("Moviendo pagina");
                StartCoroutine(MovePaperPrev(paperInstantiator.PaperList[pageManager.ActualPage-1].transform.position, paperInstantiator.PaperList[pageManager.ActualPage-1].transform.position + new Vector3(400, 400, 0), 0.2f, tk));
            }
        }
    }

    // Método para desmarcar una tarea
    public void TaskUnchecker(Task tk)
    {
        int index = task.IndexOf(tk);
        if (task[index].Check == true)
        {
            RawImage checkBox = ObjectTaskList[index].GetComponentInChildren<RawImage>();
            task[index].Check = !task[index].Check;
            checkBox.texture = uncheckedCB;
        }
    }

    // Corrutina para animar el movimiento de página hacia adelante
    IEnumerator MovePaperNext(Vector3 start, Vector3 target, float lerpDutarion, Task tk)
    {
        int index = task.IndexOf(tk);
        pageManager.ActualPage ++;
        pageCount.GetComponent<TextMeshProUGUI>().text = $"Página {pageManager.ActualPage + 1} de {pageManager.PageCount}";

        // Activa los colliders de las tareas en la nueva página
        for (int i = 0; i < TaskManager.Instance.task.Count; i++)
        {
            if (TaskManager.Instance.task[i].Page == pageManager.ActualPage)
            {
                TaskManager.Instance.ObjectTaskList[i].GetComponent<BoxCollider2D>().enabled = true;
                Debug.Log("Activada tarea " + TaskManager.Instance.task[i].Summary);
            }
        }

        // Desactiva temporalmente los raycast de las flechas
        arrowNext.GetComponent<RawImage>().raycastTarget = false;
        arrowPrev.GetComponent<RawImage>().raycastTarget = false;

        // Anima el movimiento de la página
        float timeElapsed = 0f;
        while(timeElapsed < lerpDutarion)
        {
            paperInstantiator.PaperList[pageManager.ActualPage-1].transform.position = Vector3.Lerp(start, target, curve.Evaluate(timeElapsed / lerpDutarion));
            timeElapsed += Time.deltaTime;
            yield return null;
        }
        paperInstantiator.PaperList[pageManager.ActualPage-1].transform.position = target;
        
        // Actualiza la visibilidad de las flechas según la página actual
        if (pageManager.ActualPage + 1 != pageManager.PageCount)
        {
            arrowNext.GetComponent<RawImage>().raycastTarget = true;            
        }
        else
        {
            Color color = arrowNext.GetComponent<RawImage>().color;
            color.a = 0;
            arrowNext.GetComponent<RawImage>().color = color;
        }

        // Reactiva la flecha anterior
        arrowPrev.GetComponent<RawImage>().raycastTarget = true;        
        Color colorPrev = arrowPrev.GetComponent<RawImage>().color;
        colorPrev.a = 1;
        arrowPrev.GetComponent<RawImage>().color = colorPrev;

        // Continúa moviendo páginas si es necesario
        if (task[index].Page > pageManager.ActualPage)
        {
            Debug.Log("Moviendo pagina");
            StartCoroutine(MovePaperNext(paperInstantiator.PaperList[pageManager.ActualPage].transform.position, paperInstantiator.PaperList[pageManager.ActualPage].transform.position + new Vector3(-400, -400, 0), 0.2f, tk));
        }
        else if (task[index].Page == pageManager.ActualPage)
        {
            // Marca la tarea si no está marcada
            if (task[index].Check != true)
            {
                RawImage checkBox = ObjectTaskList[index].GetComponentInChildren<RawImage>();
                task[index].Check = !task[index].Check;
                checkBox.texture = checkedCB;
            }
        }
    }

    // Corrutina para animar el movimiento de página hacia atrás
    IEnumerator MovePaperPrev(Vector3 start, Vector3 target, float lerpDutarion, Task tk)
    {
        Debug.Log("paginas premover: " + pageManager.ActualPage);
        int index = task.IndexOf(tk);
        pageManager.ActualPage --;
        Debug.Log("paginas posmover: " + pageManager.ActualPage);
        pageCount.GetComponent<TextMeshProUGUI>().text = $"Página {pageManager.ActualPage + 1} de {pageManager.PageCount}";

        // Activa los colliders de las tareas en la nueva página
        for (int i = 0; i < TaskManager.Instance.task.Count; i++)
        {
            if (TaskManager.Instance.task[i].Page == pageManager.ActualPage)
            {
                TaskManager.Instance.ObjectTaskList[i].GetComponent<BoxCollider2D>().enabled = true;
                Debug.Log("Activada tarea " + TaskManager.Instance.task[i].Summary);
            }
        }

        // Desactiva temporalmente los raycast de las flechas
        arrowNext.GetComponent<RawImage>().raycastTarget = false;
        arrowPrev.GetComponent<RawImage>().raycastTarget = false;

        // Anima el movimiento de la página
        float timeElapsed = 0f;
        while(timeElapsed < lerpDutarion)
        {
            paperInstantiator.PaperList[pageManager.ActualPage].transform.position = Vector3.Lerp(start, target, curve.Evaluate(timeElapsed / lerpDutarion));
            timeElapsed += Time.deltaTime;
            yield return null;
        }
        paperInstantiator.PaperList[pageManager.ActualPage].transform.position = target;
        
        // Actualiza la visibilidad de las flechas según la página actual
        if (pageManager.ActualPage + 1 != 1)
        {
            arrowPrev.GetComponent<RawImage>().raycastTarget = true;            
        }
        else
        {
            Color color = arrowPrev.GetComponent<RawImage>().color;
            color.a = 0;
            arrowPrev.GetComponent<RawImage>().color = color;
        }

        // Reactiva la flecha siguiente
        arrowNext.GetComponent<RawImage>().raycastTarget = true;        
        Color colorNext = arrowNext.GetComponent<RawImage>().color;
        colorNext.a = 1;
        arrowNext.GetComponent<RawImage>().color = colorNext;

        // Continúa moviendo páginas si es necesario
        if (task[index].Page < pageManager.ActualPage)
        {
            Debug.Log("Moviendo pagina");
            StartCoroutine(MovePaperPrev(paperInstantiator.PaperList[pageManager.ActualPage-1].transform.position, paperInstantiator.PaperList[pageManager.ActualPage-1].transform.position + new Vector3(400, 400, 0), 0.2f, tk));
        }
        else if (task[index].Page == pageManager.ActualPage)
        {
            // Marca la tarea si no está marcada
            if (task[index].Check != true)
            {
                RawImage checkBox = ObjectTaskList[index].GetComponentInChildren<RawImage>();
                task[index].Check = !task[index].Check;
                checkBox.texture = checkedCB;
            }
        }
    }
}
