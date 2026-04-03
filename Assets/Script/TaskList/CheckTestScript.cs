// Este script maneja la validacion de tareas en el examen. Cuando el usuario hace clic en un elemento,
// el script verifica la tarea seleccionada utilizando el TaskManager para determinar si la respuesta es correcta.

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class CheckTestScript : MonoBehaviour, IPointerDownHandler
{
    // Referencia a la tarea que este script debe validar
    [SerializeField] private Task task;

    // Se ejecuta cuando el usuario hace clic en el elemento
    public void OnPointerDown(PointerEventData eventData)
    {    
        TaskManager.Instance.TaskChecker(task);
    }
}
