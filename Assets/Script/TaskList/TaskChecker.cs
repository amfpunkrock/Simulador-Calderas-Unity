using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

// Este script maneja la interaccion con las tareas en la interfaz. Se encarga de detectar cuando el usuario
// hace clic en una tarea y actualiza su estado (completada o no completada) a traves del gestor de tareas.
// Implementa la interfaz IPointerDownHandler para detectar los clics del usuario.
public class TaskChecker : MonoBehaviour, IPointerDownHandler
{
    // Al iniciar, obtiene el indice del objeto actual en la lista de objetos de tareas
    void Start()
    {
        int index = TaskManager.Instance.ObjectTaskList.IndexOf(gameObject);
    }

    // Cuando se hace clic en la tarea, cambia su estado entre completada y no completada
    public void OnPointerDown(PointerEventData eventData)
    {
        // Obtiene el indice del objeto actual en la lista de objetos
        int index = TaskManager.Instance.ObjectTaskList.IndexOf(gameObject);
        // Obtiene la tarea correspondiente usando el indice
        Task task = TaskManager.Instance.task[index];

        // Cambia el estado de la tarea usando el gestor de tareas
        TaskManager.Instance.TaskSwapCheck(task);
    }
    
}
