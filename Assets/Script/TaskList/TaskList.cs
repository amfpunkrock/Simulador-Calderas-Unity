// Este script gestiona la visualización y el control de la lista de tareas en la interfaz. 
// Instancia las tareas en la página actual, gestiona los eventos de interacción del usuario sobre cada tarea, 
// actualiza el estado de las casillas de verificación y controla la activación de los colliders según la página mostrada.
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine;
using UnityEngine.UI;

public class TaskList : MonoBehaviour
{
    // Prefab de la tarea que se va a instanciar
    public GameObject taskPrefab;
    // Referencia al gestor de páginas
    public PageManager pageManager;
    // Lista de tareas
    private List<Task> taskList = new List<Task>();
    // Texturas para las casillas de verificación
    public Texture2D uncheckedCB;
    public Texture2D checkedCB;

    void Start()
    {
        // Obtiene la instancia del gestor de tareas
        TaskManager taskListManager = TaskManager.Instance;
        taskList = taskListManager.task;

        // Asigna la página correspondiente a cada tarea (4 tareas por página)
        for (int i = 0; i < taskList.Count; i++)
        {
            taskList[i].Page = i / 4;
        }

        // Recorre la lista de tareas y las muestra en la página actual
        for (int i = 0; i < taskList.Count; i++)
        {
            if (pageManager.ActualPage == taskList[i].Page) 
            {
                // Calcula el desplazamiento vertical de la tarea
                Vector2 taskDisplacement = new Vector2(0, i % 4 * -90);
                // Instancia el prefab de la tarea
                GameObject newTask = Instantiate(taskPrefab, transform);
                newTask.name = "Task" + i;
                newTask.tag = "Tarea";
                newTask.GetComponent<RectTransform>().anchoredPosition += taskDisplacement;

                // Escribe el texto de la tarea
                TextMeshProUGUI summaryText = newTask.GetComponentInChildren<TextMeshProUGUI>();
                summaryText.text = taskList[i].Summary;

                int index = i; // Captura el índice correcto

                // Añade los eventos de entrada y salida del ratón
                EventTrigger trigger = newTask.GetComponent<EventTrigger>();
                if (trigger == null)
                    trigger = newTask.AddComponent<EventTrigger>();

                // Evento: el ratón entra en la tarea
                EventTrigger.Entry entryEnter = new EventTrigger.Entry();
                entryEnter.eventID = EventTriggerType.PointerEnter;
                entryEnter.callback.AddListener((data) => {
                    TaskManager.Instance.validator.RevisarTarea(index);
                });
                trigger.triggers.Add(entryEnter);

                // Evento: el ratón sale de la tarea
                EventTrigger.Entry entryExit = new EventTrigger.Entry();
                entryExit.eventID = EventTriggerType.PointerExit;
                entryExit.callback.AddListener((data) => {
                    TaskManager.Instance.validator.RestaurarMateriales(index);
                });
                trigger.triggers.Add(entryExit);
                // Añade la tarea instanciada a la lista de objetos de tareas
                taskListManager.ObjectTaskList.Add(newTask);
            }
        }

        // Actualiza el estado de las casillas de verificación según si la tarea está completada
        for (int i = 0; i < TaskManager.Instance.ObjectTaskList.Count; i++)
        {
            RawImage checkBox = TaskManager.Instance.ObjectTaskList[i].GetComponentInChildren<RawImage>();
            if (taskList[i].Check == true)
            {
                checkBox.texture = checkedCB;
                // Activa la animación de check si la tarea está completada
                Transform[] allTaskObjects = TaskManager.Instance.ObjectTaskList[i].GetComponentsInChildren<Transform>(true);
                foreach (Transform child in allTaskObjects)
                {
                    if (child.name == "CheckAnim")
                    {
                        child.gameObject.SetActive(true);
                        Animator anim = child.GetComponent<Animator>();
                        anim.Play("Check", 0, 1f);                        
                    }
                }
            }
            else
            {
                checkBox.texture = uncheckedCB;
            }
        }

        // Activa los colliders solo de las primeras 4 tareas
        for (int i = 0; i < taskListManager.ObjectTaskList.Count; i++)
        {
            if (i < 4)
            {
                taskListManager.ObjectTaskList[i].GetComponent<BoxCollider2D>().enabled = true;
            }
            else
            {
                taskListManager.ObjectTaskList[i].GetComponent<BoxCollider2D>().enabled = false;
            }
        }

        // Actualiza el contador de página para que coincida con la instanciación de tareas y luego lo reinicia a 0 si es necesario
        if (pageManager.ActualPage < pageManager.PageCount - 1)
        {
            pageManager.ActualPage ++;
        }
        else 
        {
            pageManager.ActualPage = 0;
        }
    }
}
