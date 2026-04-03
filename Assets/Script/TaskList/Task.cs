using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Este script define una tarea que se puede crear desde el menu de Unity. Cada tarea tiene un texto descriptivo,
// un estado de completado, una pagina asignada y un objeto asociado. Se utiliza para gestionar y mostrar las
// diferentes tareas que el usuario debe completar en el simulador.
[CreateAssetMenu(fileName = "New Task", menuName = "Task")]
public class Task : ScriptableObject
{
    // Texto descriptivo de la tarea
    [SerializeField] private string summary;
    // Estado de completado de la tarea
    [SerializeField] private bool check;
    // Numero de pagina donde se muestra la tarea
    private int page;
    // Objeto de Unity asociado a la tarea
    private GameObject objeto;

    // Propiedad para acceder y modificar el texto de la tarea
    public string Summary
    {
        get { return summary; }
        set { summary = value; }
    }
    // Propiedad para acceder y modificar el estado de completado
    public bool Check
    {
        get { return check; } 
        set { check = value; }
    }

    // Propiedad para acceder y modificar el objeto asociado
    public GameObject Objeto
    {
        get { return objeto; }
        set { objeto = value; }
    }

    // Propiedad para acceder y modificar la pagina de la tarea
    public int Page
    {
        get { return page; }
        set { page = value; }
    }
}
