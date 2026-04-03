// Este script maneja la funcionalidad de desmarcar tareas en la interfaz
// Permite al usuario desmarcar una tarea previamente completada al hacer clic en ella

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

// Clase que gestiona el desmarcado de tareas, implementa la interfaz para detectar clics
public class UncheckTestScript : MonoBehaviour, IPointerDownHandler
{
    // Referencia a la tarea que se puede desmarcar
    [SerializeField] private Task task;

    // Metodo que se ejecuta cuando el usuario hace clic en el elemento
    public void OnPointerDown(PointerEventData eventData)
    {
        // Llama al TaskManager para desmarcar la tarea seleccionada
        TaskManager.Instance.TaskUnchecker(task);
    }
}
